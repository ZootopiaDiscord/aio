using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZootopiaAio.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261211231041_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "web");

        migrationBuilder.CreateTable(
            name: "bots",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                position = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                original_name = table.Column<string>(type: "text", nullable: false),
                image_key = table.Column<string>(type: "text", nullable: true),
                purposes = table.Column<List<string>>(type: "text[]", nullable: false),
                description = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_bots", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "channel_categories",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                position = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                audience = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_channel_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "content_changes",
            schema: "web",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                section = table.Column<string>(type: "text", nullable: false),
                changed_by_sub = table.Column<string>(type: "text", nullable: false),
                changed_by_name = table.Column<string>(type: "text", nullable: false),
                changed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                content = table.Column<string>(type: "jsonb", nullable: false),
                schema_version = table.Column<int>(type: "integer", nullable: false),
                restored_from_id = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_content_changes", x => x.id);
                table.ForeignKey(
                    name: "fk_content_changes_content_changes_restored_from_id",
                    column: x => x.restored_from_id,
                    principalSchema: "web",
                    principalTable: "content_changes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "minor_bots",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                position = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                image_key = table.Column<string>(type: "text", nullable: true),
                description = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_minor_bots", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "moderators",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                position = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                discord_id = table.Column<string>(type: "text", nullable: false),
                avatar_key = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_moderators", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "roles",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                position = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "rules",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                kind = table.Column<string>(type: "text", nullable: false),
                position = table.Column<int>(type: "integer", nullable: false),
                text = table.Column<string>(type: "text", nullable: false),
                sub_items = table.Column<List<string>>(type: "text[]", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_rules", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "section_versions",
            schema: "web",
            columns: table => new
            {
                section = table.Column<string>(type: "text", nullable: false),
                version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_section_versions", x => x.section);
            });

        migrationBuilder.CreateTable(
            name: "channels",
            schema: "web",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                category_id = table.Column<int>(type: "integer", nullable: false),
                position = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                discord_id = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: false),
                audience = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_channels", x => x.id);
                table.ForeignKey(
                    name: "fk_channels_channel_categories_category_id",
                    column: x => x.category_id,
                    principalSchema: "web",
                    principalTable: "channel_categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            schema: "web",
            table: "section_versions",
            columns: new[] { "section", "version" },
            values: new object[,]
            {
                { "Bots", 0 },
                { "Channels", 0 },
                { "MinorBots", 0 },
                { "Moderators", 0 },
                { "OtherRules", 0 },
                { "Roles", 0 },
                { "Rules", 0 },
                { "ZpdRules", 0 }
            });

        migrationBuilder.CreateIndex(
            name: "ix_channels_category_id",
            schema: "web",
            table: "channels",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_content_changes_restored_from_id",
            schema: "web",
            table: "content_changes",
            column: "restored_from_id");

        migrationBuilder.CreateIndex(
            name: "ix_content_changes_section_id",
            schema: "web",
            table: "content_changes",
            columns: new[] { "section", "id" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "bots",
            schema: "web");

        migrationBuilder.DropTable(
            name: "channels",
            schema: "web");

        migrationBuilder.DropTable(
            name: "content_changes",
            schema: "web");

        migrationBuilder.DropTable(
            name: "minor_bots",
            schema: "web");

        migrationBuilder.DropTable(
            name: "moderators",
            schema: "web");

        migrationBuilder.DropTable(
            name: "roles",
            schema: "web");

        migrationBuilder.DropTable(
            name: "rules",
            schema: "web");

        migrationBuilder.DropTable(
            name: "section_versions",
            schema: "web");

        migrationBuilder.DropTable(
            name: "channel_categories",
            schema: "web");
    }
}
