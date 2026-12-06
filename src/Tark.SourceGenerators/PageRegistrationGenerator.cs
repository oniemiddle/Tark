using System.Collections.Immutable;
using System.Globalization;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Tark.SourceGenerators;

/// <summary>
/// Generates keyed dependency injection registrations for pages implementing
/// <c>Tark.Navigation.IPageFor&lt;TViewModel&gt;</c>.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class PageRegistrationGenerator : IIncrementalGenerator
{
    private const string PageForMetadataName = "IPageFor`1";
    private const string PageForNamespace = "Tark.Navigation";

    private const string PageKeyPropertyName = "PageKey";

    private const string ViewModelBaseMetadataName =
        "Tark.ViewModels.ViewModelBase";

    private const string DependencyInjectionNamespace = "Tark";
    private const string DependencyInjectionClassName = "DependencyInjection";

    private const string GeneratorName = "Tark.SourceGenerators";
    private const string GeneratorVersion = "1.0.0";

    private const string DiagnosticCategory = "Tark.SourceGenerators";
    private const string GeneratedFileName = "DependencyInjection.Pages.g.cs";

    private static readonly SymbolDisplayFormat FullyQualifiedFormat =
        SymbolDisplayFormat.FullyQualifiedFormat;

    private static readonly DiagnosticDescriptor MultiplePageInterfaces = new(
        id: "TARKGEN001",
        title: "Page implements IPageFor<TViewModel> more than once",
        messageFormat:
            "Page type '{0}' implements IPageFor<TViewModel> for multiple view models. A page can only be bound to a single view model.",
        category: DiagnosticCategory,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor MissingPageKey = new(
        id: "TARKGEN002",
        title: "Page does not expose a static PageKey property",
        messageFormat:
            "Page type '{0}' must expose an accessible static property named 'PageKey' so it can be registered in dependency injection",
        category: DiagnosticCategory,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor DuplicatePageKey = new(
        id: "TARKGEN003",
        title: "Pages declare the same PageKey",
        messageFormat:
            "Page '{0}' declares the same PageKey value as {1}. Every page must have a unique key.",
        category: DiagnosticCategory,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor InvalidViewModel = new(
        id: "TARKGEN004",
        title: "Page view model cannot be constructed",
        messageFormat:
            "Page type '{0}' is bound to view model '{1}', which must be a non-abstract class deriving from ViewModelBase",
            category: DiagnosticCategory,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor InvalidPageKey = new(
        id: "TARKGEN005",
        title: "PageKey property has an invalid type",
        messageFormat:
            "Page type '{0}' must expose a static PageKey property of type string so it can be registered as a keyed service",
        category: DiagnosticCategory,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var viewModelBaseProvider = context.CompilationProvider
            .Select(static (compilation, _) =>
                compilation.GetTypeByMetadataName(ViewModelBaseMetadataName));

        var pages = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) =>
                    node is ClassDeclarationSyntax
                    {
                        BaseList: not null
                    },
                transform: static (context, cancellationToken) =>
                    CreatePageModel(context, cancellationToken))
            .Where(static page => page is not null)
            .Combine(viewModelBaseProvider)
            .Select(static (pair, _) =>
            {
                var (page, viewModelBase) = pair;

                return ValidateViewModel(page!, viewModelBase);
            })
            .Collect();

        context.RegisterSourceOutput(
            pages,
            static (context, models) => Emit(context, models));
    }

    private static PageModel? CreatePageModel(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
    {
        var declaration = (ClassDeclarationSyntax)context.Node;

        if (context.SemanticModel.GetDeclaredSymbol(
                declaration,
                cancellationToken) is not INamedTypeSymbol pageType)
        {
            return null;
        }

        // Ignore non-page types.
        if (pageType.IsAbstract ||
            pageType.IsStatic ||
            pageType.IsGenericType ||
            pageType.ContainingType is { IsGenericType: true })
        {
            return null;
        }

        // Process each partial type only once.
        var declarations = pageType.DeclaringSyntaxReferences;

        if (declarations.Length == 0 ||
            declarations[0].SyntaxTree != declaration.SyntaxTree ||
            declarations[0].Span != declaration.Span)
        {
            return null;
        }

        var pageInterfaces = pageType.AllInterfaces
            .Where(static type => IsPageForInterface(type))
            .ToArray();

        if (pageInterfaces.Length == 0)
            return null;

        var pageTypeName = pageType.ToDisplayString(FullyQualifiedFormat);
        var classLocation = declaration.Identifier.GetLocation();

        if (pageInterfaces.Length > 1)
        {
            return PageModel.FromError(
                pageTypeName,
                classLocation,
                PageModelError.MultiplePageInterfaces);
        }

        var viewModelType = pageInterfaces[0].TypeArguments[0];

        var viewModelTypeName =
            viewModelType.ToDisplayString(FullyQualifiedFormat);

        var pageKeyProperty = FindPageKeyProperty(pageType);

        if (pageKeyProperty is null)
        {
            return PageModel.FromError(
                pageTypeName,
                classLocation,
                PageModelError.MissingPageKey);
        }

        if (!IsValidPageKeyType(pageKeyProperty.Type))
        {
            return PageModel.FromError(
                pageTypeName,
                classLocation,
                PageModelError.InvalidPageKey);
        }

        var (identity, keyLocation) = GetPageKeyIdentity(
            pageKeyProperty,
            context.SemanticModel.Compilation,
            cancellationToken);

        return new PageModel(
            pageTypeName,
            viewModelTypeName,
            $"{pageTypeName}.{PageKeyPropertyName}",
            identity,
            classLocation,
            keyLocation,
            viewModelType,
            PageModelError.None);
    }

    private static PageModel ValidateViewModel(
    PageModel page,
    INamedTypeSymbol? viewModelBase)
    {
        if (page.Error != PageModelError.None)
            return page;

        if (viewModelBase is null ||
            page.ViewModelSymbol is not { } viewModelType ||
            !IsValidViewModel(viewModelType, viewModelBase))
        {
            return page with
            {
                Error = PageModelError.InvalidViewModel
            };
        }

        return page;
    }

    private static bool IsPageForInterface(INamedTypeSymbol type)
    {
        var definition = type.OriginalDefinition;

        return definition.MetadataName == PageForMetadataName &&
               definition.ContainingNamespace.ToDisplayString() ==
               PageForNamespace;
    }

    private static bool IsValidViewModel(
        ITypeSymbol type,
        INamedTypeSymbol viewModelBase)
    {
        if (type is not INamedTypeSymbol
            {
                TypeKind: TypeKind.Class,
                IsAbstract: false
            } namedType)
        {
            return false;
        }

        for (var current = namedType;
             current is not null;
             current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(
                    current,
                    viewModelBase))
            {
                return true;
            }
        }

        return false;
    }

    private static IPropertySymbol? FindPageKeyProperty(
        INamedTypeSymbol pageType)
    {
        for (var type = pageType;
             type is not null;
             type = type.BaseType)
        {
            foreach (var member in type.GetMembers(PageKeyPropertyName))
            {
                if (member is not IPropertySymbol property)
                    continue;

                if (!property.IsStatic ||
                    property.IsIndexer ||
                    property.GetMethod is null)
                {
                    continue;
                }

                if (!IsAccessibleFromGeneratedCode(property) ||
                    !IsAccessibleFromGeneratedCode(property.GetMethod))
                {
                    continue;
                }

                return property;
            }
        }

        return null;
    }

    private static bool IsAccessibleFromGeneratedCode(ISymbol symbol)
    {
        return symbol.DeclaredAccessibility is
            Accessibility.Public or
            Accessibility.Internal or
            Accessibility.ProtectedOrInternal;
    }

    private static bool IsValidPageKeyType(ITypeSymbol type)
    {
        return type.SpecialType == SpecialType.System_String;
    }

    private static (
        string? Identity,
        Location? Location) GetPageKeyIdentity(
        IPropertySymbol property,
        Compilation compilation,
        CancellationToken cancellationToken)
    {
        foreach (var reference in property.DeclaringSyntaxReferences)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (reference.GetSyntax(cancellationToken)
                is not PropertyDeclarationSyntax declaration)
            {
                continue;
            }

            var expression = GetValueExpression(declaration);

            if (expression is null)
                continue;

            var semanticModel = compilation.GetSemanticModel(
                declaration.SyntaxTree);

            var constant = semanticModel.GetConstantValue(
                expression,
                cancellationToken);

            if (!constant.HasValue || constant.Value is null)
                return (null, null);

            var typeName = property.Type.ToDisplayString(
                FullyQualifiedFormat);

            var value = Convert.ToString(
                constant.Value,
                CultureInfo.InvariantCulture);

            return (
                $"{typeName}:{value}",
                declaration.Identifier.GetLocation());
        }

        return (null, null);
    }

    private static ExpressionSyntax? GetValueExpression(
        PropertyDeclarationSyntax declaration)
    {
        if (declaration.ExpressionBody is not null)
            return declaration.ExpressionBody.Expression;

        if (declaration.Initializer is not null)
            return declaration.Initializer.Value;

        if (declaration.AccessorList is null)
            return null;

        foreach (var accessor in declaration.AccessorList.Accessors)
        {
            if (!accessor.Keyword.IsKind(SyntaxKind.GetKeyword))
                continue;

            if (accessor.ExpressionBody is not null)
                return accessor.ExpressionBody.Expression;

            if (accessor.Body is null)
                continue;

            foreach (var statement in accessor.Body.Statements)
            {
                if (statement is ReturnStatementSyntax
                    {
                        Expression: not null
                    } returnStatement)
                {
                    return returnStatement.Expression;
                }
            }
        }

        return null;
    }

    private static void Emit(
        SourceProductionContext context,
        ImmutableArray<PageModel> models)
    {
        var pages = new List<PageModel>(models.Length);

        foreach (var model in models)
        {
            switch (model.Error)
            {
                case PageModelError.MultiplePageInterfaces:
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            MultiplePageInterfaces,
                            model.ClassLocation,
                            model.PageType));
                    break;

                case PageModelError.MissingPageKey:
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            MissingPageKey,
                            model.ClassLocation,
                            model.PageType));
                    break;

                case PageModelError.InvalidViewModel:
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            InvalidViewModel,
                            model.ClassLocation,
                            model.PageType,
                            model.ViewModelType));
                    break;

                case PageModelError.InvalidPageKey:
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            InvalidPageKey,
                            model.ClassLocation,
                            model.PageType));
                    break;

                default:
                    pages.Add(model);
                    break;
            }
        }

        ReportDuplicateKeys(context, pages);

        context.AddSource(
            GeneratedFileName,
            SourceText.From(
                GenerateSource(pages),
                Encoding.UTF8));
    }

    private static void ReportDuplicateKeys(
        SourceProductionContext context,
        List<PageModel> pages)
    {
        var duplicates = pages
            .Where(static page => page.PageKeyIdentity is not null)
            .GroupBy(
                static page => page.PageKeyIdentity,
                StringComparer.Ordinal)
            .Where(static group => group.Skip(1).Any());

        foreach (var group in duplicates)
        {
            var items = group.ToArray();

            var names = items
                .Select(static item => $"'{item.PageType}'")
                .ToArray();

            foreach (var item in items)
            {
                var others = string.Join(
                    ", ",
                    names.Where(name =>
                        name != $"'{item.PageType}'"));

                context.ReportDiagnostic(
                    Diagnostic.Create(
                        DuplicatePageKey,
                        item.PageKeyLocation ?? item.ClassLocation,
                        item.PageType,
                        others));
            }
        }
    }

    private static string GenerateSource(
        IEnumerable<PageModel> pages)
    {
        var orderedPages = pages
            .OrderBy(
                static page => page.PageType,
                StringComparer.Ordinal)
            .ToArray();

        var builder = new StringBuilder();

        builder.AppendLine("// <auto-generated />");
        builder.AppendLine("#nullable enable");
        builder.AppendLine("#pragma warning disable CS1591");
        builder.AppendLine();

        builder.AppendLine(
            "using Microsoft.Extensions.DependencyInjection;");

        builder.AppendLine();

        builder.Append("namespace ")
            .Append(DependencyInjectionNamespace)
            .AppendLine(";");

        builder.AppendLine();

        builder.Append("public static partial class ")
            .AppendLine(DependencyInjectionClassName);

        builder.AppendLine("{");

        builder.Append("    [global::System.CodeDom.Compiler.GeneratedCodeAttribute(\"")
            .Append(GeneratorName)
            .Append("\", \"")
            .Append(GeneratorVersion)
            .AppendLine("\")]");

        builder.AppendLine(
            "    public static global::Microsoft.Extensions.DependencyInjection.IServiceCollection AddPages(this global::Microsoft.Extensions.DependencyInjection.IServiceCollection services)");

        builder.AppendLine("    {");

        foreach (var page in orderedPages)
        {
            builder.Append("        services.AddKeyedTransient<")
                .Append("global::Tark.ViewModels.ViewModelBase")
                .Append(", ")
                .Append(page.ViewModelType)
                .Append(">(")
                .Append(page.PageKeyExpression)
                .AppendLine(");");
        }

        builder.AppendLine();
        builder.AppendLine("        return services;");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        return builder.ToString();
    }

    private enum PageModelError
    {
        None = 0,
        MultiplePageInterfaces,
        MissingPageKey,
        InvalidViewModel,
        InvalidPageKey
    }

    private sealed record PageModel(
        string PageType,
        string ViewModelType,
        string PageKeyExpression,
        string? PageKeyIdentity,
        Location ClassLocation,
        Location? PageKeyLocation,
        ITypeSymbol? ViewModelSymbol,
        PageModelError Error)
    {
        public static PageModel FromError(
            string pageType,
            Location classLocation,
            PageModelError error,
            string viewModelType = "")
        {
            return new PageModel(
                pageType,
                viewModelType,
                string.Empty,
                null,
                classLocation,
                null,
                null,
                error);
        }
    }
}
