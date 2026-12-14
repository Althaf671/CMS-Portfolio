using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Althaf.Web.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddPropsForSeoToTablePortfolioCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TagLine",
                table: "portfolio_category",
                newName: "tag_line");

            migrationBuilder.RenameColumn(
                name: "ShortCode",
                table: "portfolio_category",
                newName: "short_code");

            migrationBuilder.RenameColumn(
                name: "RelatedOfferingCategoryId",
                table: "portfolio_category",
                newName: "related_offering_category_id");

            migrationBuilder.RenameColumn(
                name: "MetaTitle",
                table: "portfolio_category",
                newName: "meta_title");

            migrationBuilder.RenameColumn(
                name: "MetaDescription",
                table: "portfolio_category",
                newName: "meta_description");

            migrationBuilder.RenameColumn(
                name: "IsFeatured",
                table: "portfolio_category",
                newName: "is_featured");

            migrationBuilder.RenameColumn(
                name: "IconName",
                table: "portfolio_category",
                newName: "icon_name");

            migrationBuilder.RenameColumn(
                name: "DisplayOrder",
                table: "portfolio_category",
                newName: "display_order");

            migrationBuilder.RenameColumn(
                name: "BadgeText",
                table: "portfolio_category",
                newName: "badge_text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "portfolio_category",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "tag_line",
                table: "portfolio_category",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "short_code",
                table: "portfolio_category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "related_offering_category_id",
                table: "portfolio_category",
                type: "character varying(26)",
                maxLength: 26,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "meta_title",
                table: "portfolio_category",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "meta_description",
                table: "portfolio_category",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "is_featured",
                table: "portfolio_category",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "icon_name",
                table: "portfolio_category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "badge_text",
                table: "portfolio_category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "tag_line",
                table: "portfolio_category",
                newName: "TagLine");

            migrationBuilder.RenameColumn(
                name: "short_code",
                table: "portfolio_category",
                newName: "ShortCode");

            migrationBuilder.RenameColumn(
                name: "related_offering_category_id",
                table: "portfolio_category",
                newName: "RelatedOfferingCategoryId");

            migrationBuilder.RenameColumn(
                name: "meta_title",
                table: "portfolio_category",
                newName: "MetaTitle");

            migrationBuilder.RenameColumn(
                name: "meta_description",
                table: "portfolio_category",
                newName: "MetaDescription");

            migrationBuilder.RenameColumn(
                name: "is_featured",
                table: "portfolio_category",
                newName: "IsFeatured");

            migrationBuilder.RenameColumn(
                name: "icon_name",
                table: "portfolio_category",
                newName: "IconName");

            migrationBuilder.RenameColumn(
                name: "display_order",
                table: "portfolio_category",
                newName: "DisplayOrder");

            migrationBuilder.RenameColumn(
                name: "badge_text",
                table: "portfolio_category",
                newName: "BadgeText");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "portfolio_category",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "TagLine",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "RelatedOfferingCategoryId",
                table: "portfolio_category",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(26)",
                oldMaxLength: 26,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MetaTitle",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MetaDescription",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<bool>(
                name: "IsFeatured",
                table: "portfolio_category",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "IconName",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BadgeText",
                table: "portfolio_category",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
