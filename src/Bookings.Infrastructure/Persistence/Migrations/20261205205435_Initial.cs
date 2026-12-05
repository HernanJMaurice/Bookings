using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookings.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder) {
            migrationBuilder.CreateTable(
                name: "bookings",
                columns: table => new {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    start_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    end_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    customer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    customer_email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    cancellation_reason = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancelled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                    // Sin columna xmin: es una columna de sistema de PostgreSQL, ya existe en todas las tablas.
                    // EF la tiene en el modelo como token de concurrencia (decisión 64), pero no hay que crearla.
                },
                constraints: table => {
                    table.PrimaryKey("pk_bookings", x => x.id);
                });

            // Garantía en la base (decisión 63): no puede haber dos reservas Confirmed solapadas del mismo recurso.
            // EF no genera restricciones de exclusión: se escriben a mano.
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
            migrationBuilder.Sql(@"
                ALTER TABLE bookings
                ADD CONSTRAINT ex_bookings_confirmed_no_overlap
                EXCLUDE USING gist (resource_id WITH =, tstzrange(start_utc, end_utc, '[)') WITH &&)
                WHERE (status = 'Confirmed');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) {
            migrationBuilder.Sql("ALTER TABLE bookings DROP CONSTRAINT IF EXISTS ex_bookings_confirmed_no_overlap;");

            migrationBuilder.DropTable(
                name: "bookings");
        }
    }
}
