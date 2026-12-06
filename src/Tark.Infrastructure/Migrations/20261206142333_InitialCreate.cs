using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tark.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261206142333_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ApplicationSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                IsSetupCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                DataDirectory = table.Column<string>(type: "TEXT", nullable: false),
                Theme = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApplicationSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Workspaces",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Slug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Logo = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Timezone = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Workspaces", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CycleIssues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                CycleId = table.Column<Guid>(type: "TEXT", nullable: false),
                IssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CycleIssues", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cycles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                StartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                EndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                SortOrder = table.Column<double>(type: "REAL", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cycles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EstimatePoints",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                EstimateId = table.Column<Guid>(type: "TEXT", nullable: false),
                Key = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Value = table.Column<double>(type: "REAL", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EstimatePoints", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Estimates",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                Type = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                LastUsedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Estimates", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "IssueBlockers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                BlockId = table.Column<Guid>(type: "TEXT", nullable: false),
                BlockedById = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssueBlockers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "IssueLabels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                IssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                LabelId = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssueLabels", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "IssueLinks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                IssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                Url = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssueLinks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "IssueRelations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                IssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                RelatedIssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                RelationType = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssueRelations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Issues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                ParentId = table.Column<Guid>(type: "TEXT", nullable: true),
                StateId = table.Column<Guid>(type: "TEXT", nullable: true),
                TypeId = table.Column<Guid>(type: "TEXT", nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                DescriptionJson = table.Column<string>(type: "TEXT", nullable: true),
                DescriptionHtml = table.Column<string>(type: "TEXT", nullable: true),
                DescriptionStripped = table.Column<string>(type: "TEXT", nullable: true),
                Priority = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                StartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                TargetDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                SequenceId = table.Column<int>(type: "INTEGER", nullable: false),
                Point = table.Column<double>(type: "REAL", nullable: true),
                EstimatePointId = table.Column<Guid>(type: "TEXT", nullable: true),
                SortOrder = table.Column<double>(type: "REAL", nullable: false),
                CompletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                ArchivedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                IsDraft = table.Column<bool>(type: "INTEGER", nullable: false),
                ExternalSource = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                ExternalId = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Issues", x => x.Id);
                table.ForeignKey(
                    name: "FK_Issues_EstimatePoints_EstimatePointId",
                    column: x => x.EstimatePointId,
                    principalTable: "EstimatePoints",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Issues_Issues_ParentId",
                    column: x => x.ParentId,
                    principalTable: "Issues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "IssueSequences",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                IssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                Sequence = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssueSequences", x => x.Id);
                table.ForeignKey(
                    name: "FK_IssueSequences_Issues_IssueId",
                    column: x => x.IssueId,
                    principalTable: "Issues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "IssueTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                LogoPropsJson = table.Column<string>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IssueTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Labels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                WorkspaceId = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: true),
                ParentId = table.Column<Guid>(type: "TEXT", nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                SortOrder = table.Column<double>(type: "REAL", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Labels", x => x.Id);
                table.ForeignKey(
                    name: "FK_Labels_Labels_ParentId",
                    column: x => x.ParentId,
                    principalTable: "Labels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Labels_Workspaces_WorkspaceId",
                    column: x => x.WorkspaceId,
                    principalTable: "Workspaces",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ModuleIssues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ModuleId = table.Column<Guid>(type: "TEXT", nullable: false),
                IssueId = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ModuleIssues", x => x.Id);
                table.ForeignKey(
                    name: "FK_ModuleIssues_Issues_IssueId",
                    column: x => x.IssueId,
                    principalTable: "Issues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ModuleLinks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ModuleId = table.Column<Guid>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Url = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ModuleLinks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Modules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                StartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                TargetDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                SortOrder = table.Column<double>(type: "REAL", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Modules", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                WorkspaceId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Identifier = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                Emoji = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                CoverImage = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                EstimateId = table.Column<Guid>(type: "TEXT", nullable: true),
                DefaultStateId = table.Column<Guid>(type: "TEXT", nullable: true),
                Timezone = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                ArchivedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                IsTimeTrackingEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                IsIssueTypeEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
                table.ForeignKey(
                    name: "FK_Projects_Estimates_EstimateId",
                    column: x => x.EstimateId,
                    principalTable: "Estimates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Projects_Workspaces_WorkspaceId",
                    column: x => x.WorkspaceId,
                    principalTable: "Workspaces",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "States",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                Color = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Slug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Sequence = table.Column<double>(type: "REAL", nullable: false),
                Group = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                IsTriage = table.Column<bool>(type: "INTEGER", nullable: false),
                IsDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_States", x => x.Id);
                table.ForeignKey(
                    name: "FK_States_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CycleIssues_CycleId_IssueId",
            table: "CycleIssues",
            columns: new[] { "CycleId", "IssueId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_CycleIssues_IssueId",
            table: "CycleIssues",
            column: "IssueId");

        migrationBuilder.CreateIndex(
            name: "IX_Cycles_ProjectId_Name",
            table: "Cycles",
            columns: new[] { "ProjectId", "Name" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_EstimatePoints_EstimateId_Key",
            table: "EstimatePoints",
            columns: new[] { "EstimateId", "Key" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Estimates_ProjectId_Name",
            table: "Estimates",
            columns: new[] { "ProjectId", "Name" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_IssueBlockers_BlockedById",
            table: "IssueBlockers",
            column: "BlockedById");

        migrationBuilder.CreateIndex(
            name: "IX_IssueBlockers_BlockId_BlockedById",
            table: "IssueBlockers",
            columns: new[] { "BlockId", "BlockedById" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_IssueLabels_IssueId_LabelId",
            table: "IssueLabels",
            columns: new[] { "IssueId", "LabelId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_IssueLabels_LabelId",
            table: "IssueLabels",
            column: "LabelId");

        migrationBuilder.CreateIndex(
            name: "IX_IssueLinks_IssueId",
            table: "IssueLinks",
            column: "IssueId");

        migrationBuilder.CreateIndex(
            name: "IX_IssueRelations_IssueId_RelatedIssueId_RelationType",
            table: "IssueRelations",
            columns: new[] { "IssueId", "RelatedIssueId", "RelationType" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_IssueRelations_RelatedIssueId",
            table: "IssueRelations",
            column: "RelatedIssueId");

        migrationBuilder.CreateIndex(
            name: "IX_Issues_EstimatePointId",
            table: "Issues",
            column: "EstimatePointId");

        migrationBuilder.CreateIndex(
            name: "IX_Issues_ParentId",
            table: "Issues",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_Issues_ProjectId_SequenceId",
            table: "Issues",
            columns: new[] { "ProjectId", "SequenceId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Issues_StateId",
            table: "Issues",
            column: "StateId");

        migrationBuilder.CreateIndex(
            name: "IX_Issues_TypeId",
            table: "Issues",
            column: "TypeId");

        migrationBuilder.CreateIndex(
            name: "IX_IssueSequences_IssueId",
            table: "IssueSequences",
            column: "IssueId",
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_IssueSequences_ProjectId_Sequence",
            table: "IssueSequences",
            columns: new[] { "ProjectId", "Sequence" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_IssueTypes_ProjectId_Name",
            table: "IssueTypes",
            columns: new[] { "ProjectId", "Name" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Labels_ParentId",
            table: "Labels",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_Labels_Project_Name",
            table: "Labels",
            columns: new[] { "ProjectId", "Name" },
            unique: true,
            filter: "\"ProjectId\" IS NOT NULL AND \"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Labels_Workspace_Name",
            table: "Labels",
            columns: new[] { "WorkspaceId", "Name" },
            unique: true,
            filter: "\"ProjectId\" IS NULL AND \"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_ModuleIssues_IssueId",
            table: "ModuleIssues",
            column: "IssueId");

        migrationBuilder.CreateIndex(
            name: "IX_ModuleIssues_ModuleId_IssueId",
            table: "ModuleIssues",
            columns: new[] { "ModuleId", "IssueId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_ModuleLinks_ModuleId",
            table: "ModuleLinks",
            column: "ModuleId");

        migrationBuilder.CreateIndex(
            name: "IX_Modules_ProjectId_Name",
            table: "Modules",
            columns: new[] { "ProjectId", "Name" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_DefaultStateId",
            table: "Projects",
            column: "DefaultStateId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_EstimateId",
            table: "Projects",
            column: "EstimateId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_WorkspaceId",
            table: "Projects",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_WorkspaceId_Identifier",
            table: "Projects",
            columns: new[] { "WorkspaceId", "Identifier" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_States_ProjectId_Default",
            table: "States",
            column: "ProjectId",
            unique: true,
            filter: "\"IsDefault\" = 1 AND \"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_States_ProjectId_Slug",
            table: "States",
            columns: new[] { "ProjectId", "Slug" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Workspaces_Slug",
            table: "Workspaces",
            column: "Slug",
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.AddForeignKey(
            name: "FK_CycleIssues_Cycles_CycleId",
            table: "CycleIssues",
            column: "CycleId",
            principalTable: "Cycles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_CycleIssues_Issues_IssueId",
            table: "CycleIssues",
            column: "IssueId",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Cycles_Projects_ProjectId",
            table: "Cycles",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_EstimatePoints_Estimates_EstimateId",
            table: "EstimatePoints",
            column: "EstimateId",
            principalTable: "Estimates",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Estimates_Projects_ProjectId",
            table: "Estimates",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueBlockers_Issues_BlockId",
            table: "IssueBlockers",
            column: "BlockId",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueBlockers_Issues_BlockedById",
            table: "IssueBlockers",
            column: "BlockedById",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueLabels_Issues_IssueId",
            table: "IssueLabels",
            column: "IssueId",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueLabels_Labels_LabelId",
            table: "IssueLabels",
            column: "LabelId",
            principalTable: "Labels",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueLinks_Issues_IssueId",
            table: "IssueLinks",
            column: "IssueId",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueRelations_Issues_IssueId",
            table: "IssueRelations",
            column: "IssueId",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueRelations_Issues_RelatedIssueId",
            table: "IssueRelations",
            column: "RelatedIssueId",
            principalTable: "Issues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Issues_IssueTypes_TypeId",
            table: "Issues",
            column: "TypeId",
            principalTable: "IssueTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "FK_Issues_Projects_ProjectId",
            table: "Issues",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Issues_States_StateId",
            table: "Issues",
            column: "StateId",
            principalTable: "States",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueSequences_Projects_ProjectId",
            table: "IssueSequences",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_IssueTypes_Projects_ProjectId",
            table: "IssueTypes",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Labels_Projects_ProjectId",
            table: "Labels",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ModuleIssues_Modules_ModuleId",
            table: "ModuleIssues",
            column: "ModuleId",
            principalTable: "Modules",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ModuleLinks_Modules_ModuleId",
            table: "ModuleLinks",
            column: "ModuleId",
            principalTable: "Modules",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Modules_Projects_ProjectId",
            table: "Modules",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Projects_States_DefaultStateId",
            table: "Projects",
            column: "DefaultStateId",
            principalTable: "States",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Estimates_Projects_ProjectId",
            table: "Estimates");

        migrationBuilder.DropForeignKey(
            name: "FK_States_Projects_ProjectId",
            table: "States");

        migrationBuilder.DropTable(
            name: "ApplicationSettings");

        migrationBuilder.DropTable(
            name: "CycleIssues");

        migrationBuilder.DropTable(
            name: "IssueBlockers");

        migrationBuilder.DropTable(
            name: "IssueLabels");

        migrationBuilder.DropTable(
            name: "IssueLinks");

        migrationBuilder.DropTable(
            name: "IssueRelations");

        migrationBuilder.DropTable(
            name: "IssueSequences");

        migrationBuilder.DropTable(
            name: "ModuleIssues");

        migrationBuilder.DropTable(
            name: "ModuleLinks");

        migrationBuilder.DropTable(
            name: "Cycles");

        migrationBuilder.DropTable(
            name: "Labels");

        migrationBuilder.DropTable(
            name: "Issues");

        migrationBuilder.DropTable(
            name: "Modules");

        migrationBuilder.DropTable(
            name: "EstimatePoints");

        migrationBuilder.DropTable(
            name: "IssueTypes");

        migrationBuilder.DropTable(
            name: "Projects");

        migrationBuilder.DropTable(
            name: "Estimates");

        migrationBuilder.DropTable(
            name: "States");

        migrationBuilder.DropTable(
            name: "Workspaces");
    }
}
