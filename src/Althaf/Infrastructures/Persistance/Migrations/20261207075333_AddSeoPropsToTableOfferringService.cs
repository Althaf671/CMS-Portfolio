using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Althaf.Web.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddSeoPropsToTableOfferringService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "offering_service",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AddColumn<string>(
                name: "badge_text",
                table: "offering_service",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contact_email",
                table: "offering_service",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contact_phone_number",
                table: "offering_service",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "deliverables",
                table: "offering_service",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_estimate",
                table: "offering_service",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_featured",
                table: "offering_service",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_popular",
                table: "offering_service",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "meta_description",
                table: "offering_service",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "meta_title",
                table: "offering_service",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "revision_limit",
                table: "offering_service",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "short_code",
                table: "offering_service",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "support_duration_days",
                table: "offering_service",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tagline",
                table: "offering_service",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<List<string>>(
                name: "tech_stack",
                table: "offering_service",
                type: "text[]",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "terms_and_conditions",
                table: "offering_service",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "offering_category",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "badge_text",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "contact_email",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "contact_phone_number",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "deliverables",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "delivery_estimate",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "is_featured",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "is_popular",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "meta_description",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "meta_title",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "revision_limit",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "short_code",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "support_duration_days",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "tagline",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "tech_stack",
                table: "offering_service");

            migrationBuilder.DropColumn(
                name: "terms_and_conditions",
                table: "offering_service");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "offering_service",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "offering_category",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
