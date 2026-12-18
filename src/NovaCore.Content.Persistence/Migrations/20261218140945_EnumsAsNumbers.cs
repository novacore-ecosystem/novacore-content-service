using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Content.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumsAsNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rewrite stored names as numbers, then cast; the provider cannot cast text to integer on its own
            migrationBuilder.Sql(@"
                UPDATE content_contributors SET
                    role = CASE role WHEN 'Author' THEN '1' WHEN 'Editor' THEN '2' WHEN 'Publisher' THEN '4' WHEN 'Reviewer' THEN '3' ELSE role END;
                UPDATE content_field_definitions SET
                    field_type = CASE field_type WHEN 'Asset' THEN '12' WHEN 'Boolean' THEN '6' WHEN 'Date' THEN '7' WHEN 'DateTime' THEN '8' WHEN 'Decimal' THEN '5' WHEN 'Json' THEN '14' WHEN 'LongText' THEN '2' WHEN 'MultiAsset' THEN '13' WHEN 'MultiReference' THEN '11' WHEN 'Number' THEN '4' WHEN 'Reference' THEN '10' WHEN 'RichText' THEN '3' WHEN 'Text' THEN '1' WHEN 'Url' THEN '9' ELSE field_type END;
                UPDATE content_items SET
                    visibility = CASE visibility WHEN 'Authenticated' THEN '2' WHEN 'Internal' THEN '3' WHEN 'Public' THEN '1' ELSE visibility END,
                    status = CASE status WHEN 'Archived' THEN '4' WHEN 'Draft' THEN '1' WHEN 'Published' THEN '2' WHEN 'Unpublished' THEN '3' ELSE status END;
                UPDATE content_publications SET
                    status = CASE status WHEN 'Cancelled' THEN '5' WHEN 'Expired' THEN '4' WHEN 'Published' THEN '2' WHEN 'Scheduled' THEN '1' WHEN 'Unpublished' THEN '3' ELSE status END;
                UPDATE content_relationships SET
                    type = CASE type WHEN 'Reference' THEN '4' WHEN 'RelatedAsset' THEN '3' WHEN 'RelatedContent' THEN '1' WHEN 'RelatedProduct' THEN '2' ELSE type END;
                UPDATE content_types SET
                    status = CASE status WHEN 'Active' THEN '1' WHEN 'Inactive' THEN '2' ELSE status END;
                UPDATE content_versions SET
                    status = CASE status WHEN 'Approved' THEN '3' WHEN 'Draft' THEN '1' WHEN 'InReview' THEN '2' WHEN 'Published' THEN '5' WHEN 'Rejected' THEN '4' ELSE status END;
                UPDATE taxonomies SET
                    kind = CASE kind WHEN 'Category' THEN '1' WHEN 'Tag' THEN '2' ELSE kind END;
                ALTER TABLE content_contributors
                    ALTER COLUMN role TYPE smallint USING role::smallint;
                ALTER TABLE content_field_definitions
                    ALTER COLUMN field_type TYPE smallint USING field_type::smallint;
                ALTER TABLE content_items
                    ALTER COLUMN visibility TYPE smallint USING visibility::smallint,
                    ALTER COLUMN status TYPE smallint USING status::smallint;
                ALTER TABLE content_publications
                    ALTER COLUMN status TYPE smallint USING status::smallint;
                ALTER TABLE content_relationships
                    ALTER COLUMN type TYPE smallint USING type::smallint;
                ALTER TABLE content_types
                    ALTER COLUMN status TYPE smallint USING status::smallint;
                ALTER TABLE content_versions
                    ALTER COLUMN status TYPE smallint USING status::smallint;
                ALTER TABLE taxonomies
                    ALTER COLUMN kind TYPE smallint USING kind::smallint;
            ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "kind",
                table: "taxonomies",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "content_versions",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "content_types",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "content_relationships",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "content_publications",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "visibility",
                table: "content_items",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "content_items",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "field_type",
                table: "content_field_definitions",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "content_contributors",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");
        }
    }
}
