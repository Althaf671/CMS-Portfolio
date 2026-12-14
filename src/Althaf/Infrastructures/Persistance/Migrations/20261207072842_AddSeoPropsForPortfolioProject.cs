using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Althaf.Web.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddSeoPropsForPortfolioProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "portfolio_project",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AddColumn<string>(
                name: "RelatedOfferingServiceId",
                table: "portfolio_project",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "case_study",
                table: "portfolio_project",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "client_name",
                table: "portfolio_project",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "completed_at",
                table: "portfolio_project",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_featured",
                table: "portfolio_project",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "key_features",
                table: "portfolio_project",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "live_or_repo_url",
                table: "portfolio_project",
                type: "character varying(2056)",
                maxLength: 2056,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "meta_description",
                table: "portfolio_project",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "meta_title",
                table: "portfolio_project",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "portfolio_project",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "started_at",
                table: "portfolio_project",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "portfolio_project",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "tagline",
                table: "portfolio_project",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<List<string>>(
                name: "tech_stack",
                table: "portfolio_project",
                type: "text[]",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "video_demo_url",
                table: "portfolio_project",
                type: "character varying(2056)",
                maxLength: 2056,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RelatedOfferingServiceId",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "case_study",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "client_name",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "completed_at",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "is_featured",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "key_features",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "live_or_repo_url",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "meta_description",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "meta_title",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "role",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "started_at",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "status",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "tagline",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "tech_stack",
                table: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "video_demo_url",
                table: "portfolio_project");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "portfolio_project",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
