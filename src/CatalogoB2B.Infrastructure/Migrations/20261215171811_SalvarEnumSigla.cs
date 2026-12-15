using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogoB2B.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215171811_SalvarEnumSigla : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "UnidadeMedida",
            table: "Produtos",
            type: "nvarchar(2)",
            maxLength: 2,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<string>(
            name: "Estado",
            table: "Enderecos",
            type: "nvarchar(2)",
            maxLength: 2,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "UnidadeMedida",
            table: "Produtos",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(2)",
            oldMaxLength: 2);

        migrationBuilder.AlterColumn<int>(
            name: "Estado",
            table: "Enderecos",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(2)",
            oldMaxLength: 2);
    }
}
