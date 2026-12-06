; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
TARKGEN001 | Tark.SourceGenerators | Error | PageRegistrationGenerator: page implements IPageFor<TViewModel> more than once
TARKGEN002 | Tark.SourceGenerators | Error | PageRegistrationGenerator: page does not expose a static PageKey property
TARKGEN003 | Tark.SourceGenerators | Error | PageRegistrationGenerator: pages declare the same PageKey
TARKGEN004 | Tark.SourceGenerators | Error | PageRegistrationGenerator: page view model cannot be constructed
TARKGEN005 | Tark.SourceGenerators | Error | PageRegistrationGenerator: PageKey property must be a string
