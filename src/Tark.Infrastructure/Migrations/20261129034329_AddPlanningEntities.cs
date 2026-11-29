using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tark.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129034329_AddPlanningEntities : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Issues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Issues", x => x.Id);
                table.ForeignKey(
                    name: "FK_Issues_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Milestones",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Deadline = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                IsSystemGenerated = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Milestones", x => x.Id);
                table.ForeignKey(
                    name: "FK_Milestones_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Risks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Risks", x => x.Id);
                table.ForeignKey(
                    name: "FK_Risks_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Phases",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                MilestoneId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                PlannedEffort = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                IsSystemGenerated = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Phases", x => x.Id);
                table.ForeignKey(
                    name: "FK_Phases_Milestones_MilestoneId",
                    column: x => x.MilestoneId,
                    principalTable: "Milestones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TaskItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                PhaseId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                PlannedStart = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                PlannedEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                ActualStart = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                ActualCompletion = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaskItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_TaskItems_Phases_PhaseId",
                    column: x => x.PhaseId,
                    principalTable: "Phases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TaskItemPredecessors",
            columns: table => new
            {
                TaskItemId = table.Column<Guid>(type: "TEXT", nullable: false),
                PredecessorId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaskItemPredecessors", x => new { x.TaskItemId, x.PredecessorId });
                table.ForeignKey(
                    name: "FK_TaskItemPredecessors_TaskItems_PredecessorId",
                    column: x => x.PredecessorId,
                    principalTable: "TaskItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TaskItemPredecessors_TaskItems_TaskItemId",
                    column: x => x.TaskItemId,
                    principalTable: "TaskItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TaskSubTasks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TaskItemId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TaskSubTasks", x => new { x.TaskItemId, x.Id });
                table.ForeignKey(
                    name: "FK_TaskSubTasks_TaskItems_TaskItemId",
                    column: x => x.TaskItemId,
                    principalTable: "TaskItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Issues_ProjectId",
            table: "Issues",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_Milestones_ProjectId_SystemGenerated",
            table: "Milestones",
            column: "ProjectId",
            unique: true,
            filter: "\"IsSystemGenerated\" = 1");

        migrationBuilder.CreateIndex(
            name: "IX_Phases_MilestoneId_SystemGenerated",
            table: "Phases",
            column: "MilestoneId",
            unique: true,
            filter: "\"IsSystemGenerated\" = 1");

        migrationBuilder.CreateIndex(
            name: "IX_Risks_ProjectId",
            table: "Risks",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_TaskItemPredecessors_PredecessorId",
            table: "TaskItemPredecessors",
            column: "PredecessorId");

        migrationBuilder.CreateIndex(
            name: "IX_TaskItems_PhaseId",
            table: "TaskItems",
            column: "PhaseId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Issues");

        migrationBuilder.DropTable(
            name: "Risks");

        migrationBuilder.DropTable(
            name: "TaskItemPredecessors");

        migrationBuilder.DropTable(
            name: "TaskSubTasks");

        migrationBuilder.DropTable(
            name: "TaskItems");

        migrationBuilder.DropTable(
            name: "Phases");

        migrationBuilder.DropTable(
            name: "Milestones");
    }
}
