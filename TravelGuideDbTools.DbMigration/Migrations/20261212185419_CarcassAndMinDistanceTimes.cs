using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelGuideDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class CarcassAndMinDistanceTimes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AppClaims",
            columns: table => new
            {
                AclId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AclKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                AclName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppClaims", x => x.AclId);
            });

        migrationBuilder.CreateTable(
            name: "CrudRightTypes",
            columns: table => new
            {
                CrtId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CrtKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CrtName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CrudRightTypes", x => x.CrtId);
            });

        migrationBuilder.CreateTable(
            name: "DataTypes",
            columns: table => new
            {
                DtId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DtName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DtNameNominative = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DtNameGenitive = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DtTable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DtIdFieldName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                DtKeyFieldName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                DtNameFieldName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                DtParentDataTypeId = table.Column<int>(type: "int", nullable: true),
                DtManyToManyJoinParentDataTypeId = table.Column<int>(type: "int", nullable: true),
                DtManyToManyJoinChildDataTypeId = table.Column<int>(type: "int", nullable: true),
                DtGridRulesJson = table.Column<string>(type: "ntext", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataTypes", x => x.DtId);
                table.ForeignKey(
                    name: "FK_DataTypes_DataTypes_DtManyToManyJoinChildDataTypeId",
                    column: x => x.DtManyToManyJoinChildDataTypeId,
                    principalTable: "DataTypes",
                    principalColumn: "DtId");
                table.ForeignKey(
                    name: "FK_DataTypes_DataTypes_DtManyToManyJoinParentDataTypeId",
                    column: x => x.DtManyToManyJoinParentDataTypeId,
                    principalTable: "DataTypes",
                    principalColumn: "DtId");
                table.ForeignKey(
                    name: "FK_DataTypes_DataTypes_DtParentDataTypeId",
                    column: x => x.DtParentDataTypeId,
                    principalTable: "DataTypes",
                    principalColumn: "DtId");
            });

        migrationBuilder.CreateTable(
            name: "MenuGroups",
            columns: table => new
            {
                MengId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MengKey = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                MengName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SortId = table.Column<short>(type: "smallint", nullable: false),
                MengIconName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Hidden = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MenuGroups", x => x.MengId);
            });

        migrationBuilder.CreateTable(
            name: "MinDistanceTimes",
            columns: table => new
            {
                MinDistanceTimeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MinDistanceTime = table.Column<TimeSpan>(type: "time", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MinDistanceTimes", x => x.MinDistanceTimeId);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                RolId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RolKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                RolName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                RolLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 1000),
                RolNormalizedKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.RolId);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UsrId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SsoSubject = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UsrId);
            });

        migrationBuilder.CreateTable(
            name: "ManyToManyJoins",
            columns: table => new
            {
                MmjId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PtId = table.Column<int>(type: "int", nullable: false),
                PKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CtId = table.Column<int>(type: "int", nullable: false),
                CKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ManyToManyJoins", x => x.MmjId);
                table.ForeignKey(
                    name: "FK_ManyToManyJoins_DataTypes_Child",
                    column: x => x.CtId,
                    principalTable: "DataTypes",
                    principalColumn: "DtId");
                table.ForeignKey(
                    name: "FK_ManyToManyJoins_DataTypes_Parent",
                    column: x => x.PtId,
                    principalTable: "DataTypes",
                    principalColumn: "DtId");
            });

        migrationBuilder.CreateTable(
            name: "Menu",
            columns: table => new
            {
                MenId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MenKey = table.Column<string>(type: "nvarchar(72)", maxLength: 72, nullable: false),
                MenName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                MenValue = table.Column<string>(type: "nvarchar(72)", maxLength: 72, nullable: true),
                MenLinkKey = table.Column<string>(type: "nvarchar(72)", maxLength: 72, nullable: false),
                MenGroupId = table.Column<int>(type: "int", nullable: false),
                SortId = table.Column<int>(type: "int", nullable: false),
                MenIconName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Menu", x => x.MenId);
                table.ForeignKey(
                    name: "FK_Menu_MenuGroups_MenGroupId",
                    column: x => x.MenGroupId,
                    principalTable: "MenuGroups",
                    principalColumn: "MengId");
            });

        migrationBuilder.CreateTable(
            name: "EmailVerifications",
            columns: table => new
            {
                EvfId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<int>(type: "int", nullable: false),
                Purpose = table.Column<int>(type: "int", nullable: false),
                CodeHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                LinkTokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime", nullable: false),
                Attempts = table.Column<int>(type: "int", nullable: false),
                UsedAt = table.Column<DateTime>(type: "datetime", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmailVerifications", x => x.EvfId);
                table.ForeignKey(
                    name: "FK_EmailVerifications_Users",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UsrId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RefreshTokens",
            columns: table => new
            {
                RftId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<int>(type: "int", nullable: false),
                TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime", nullable: false),
                RevokedAt = table.Column<DateTime>(type: "datetime", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RefreshTokens", x => x.RftId);
                table.ForeignKey(
                    name: "FK_RefreshTokens_Users",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UsrId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AppClaims_AclKey",
            table: "AppClaims",
            column: "AclKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CrudRightTypes_CrtKey",
            table: "CrudRightTypes",
            column: "CrtKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DataTypes_DtManyToManyJoinChildDataTypeId",
            table: "DataTypes",
            column: "DtManyToManyJoinChildDataTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_DataTypes_DtManyToManyJoinParentDataTypeId",
            table: "DataTypes",
            column: "DtManyToManyJoinParentDataTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_DataTypes_DtParentDataTypeId",
            table: "DataTypes",
            column: "DtParentDataTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_DataTypes_DtTable",
            table: "DataTypes",
            column: "DtTable",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EmailVerifications_UserId_Purpose",
            table: "EmailVerifications",
            columns: new[] { "UserId", "Purpose" });

        migrationBuilder.CreateIndex(
            name: "IX_ManyToManyJoins_CtId",
            table: "ManyToManyJoins",
            column: "CtId");

        migrationBuilder.CreateIndex(
            name: "IX_ManyToManyJoins_PtId_PKey_CtId_CKey",
            table: "ManyToManyJoins",
            columns: new[] { "PtId", "PKey", "CtId", "CKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Menu_MenGroupId",
            table: "Menu",
            column: "MenGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_Menu_MenKey",
            table: "Menu",
            column: "MenKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MenuGroups_MengKey",
            table: "MenuGroups",
            column: "MengKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MinDistanceTimes_MinDistanceTime",
            table: "MinDistanceTimes",
            column: "MinDistanceTime",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_TokenHash",
            table: "RefreshTokens",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_UserId",
            table: "RefreshTokens",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Roles_RolKey",
            table: "Roles",
            column: "RolKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_NormalizedEmail",
            table: "Users",
            column: "NormalizedEmail",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_NormalizedUserName",
            table: "Users",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_SsoSubject",
            table: "Users",
            column: "SsoSubject",
            unique: true,
            filter: "[SsoSubject] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AppClaims");

        migrationBuilder.DropTable(
            name: "CrudRightTypes");

        migrationBuilder.DropTable(
            name: "EmailVerifications");

        migrationBuilder.DropTable(
            name: "ManyToManyJoins");

        migrationBuilder.DropTable(
            name: "Menu");

        migrationBuilder.DropTable(
            name: "MinDistanceTimes");

        migrationBuilder.DropTable(
            name: "RefreshTokens");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "DataTypes");

        migrationBuilder.DropTable(
            name: "MenuGroups");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
