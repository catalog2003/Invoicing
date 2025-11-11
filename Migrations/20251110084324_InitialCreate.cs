using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invoicing.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBL_Company",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Project = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_Company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TBL_Format",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormatName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_Format", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TBL_Menu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Url = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Sequence = table.Column<int>(type: "int", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Actions = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    Icon = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Menu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TBL_Role",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TBL_Template",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_Template", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TBL_Labour",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    PAN = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    MobileNo = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Bank = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    AccountNumber = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IFSC = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Branch = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FormatId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Table1", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TBL_Labour_TBL_Format",
                        column: x => x.FormatId,
                        principalTable: "TBL_Format",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TBL_User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role_Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Password = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    ContactNo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_User_Tbl_Role",
                        column: x => x.Role_Id,
                        principalTable: "TBL_Role",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TBL_Invoice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    LabourId = table.Column<int>(type: "int", nullable: false),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_Invoice1", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TBL_Invoice_TBL_Company",
                        column: x => x.CompanyId,
                        principalTable: "TBL_Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TBL_Invoice_TBL_Labour",
                        column: x => x.LabourId,
                        principalTable: "TBL_Labour",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TBL_Invoice_TBL_Template",
                        column: x => x.TemplateId,
                        principalTable: "TBL_Template",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TBL_Permission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Menu_Id = table.Column<int>(type: "int", nullable: false),
                    Role_Id = table.Column<int>(type: "int", nullable: false),
                    User_Id = table.Column<int>(type: "int", nullable: false),
                    Actions = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_Permission_Tbl_Menu",
                        column: x => x.Menu_Id,
                        principalTable: "TBL_Menu",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tbl_Permission_Tbl_Role",
                        column: x => x.Role_Id,
                        principalTable: "TBL_Role",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tbl_Permission_Tbl_User",
                        column: x => x.User_Id,
                        principalTable: "TBL_User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TBL_Item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Measurement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PricePerSqFt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_Item", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TBL_Item_TBL_Invoice",
                        column: x => x.InvoiceId,
                        principalTable: "TBL_Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TblInvoiceLineItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    Measurment = table.Column<double>(type: "float", nullable: true),
                    PricePerSq = table.Column<double>(type: "float", nullable: true),
                    RountOff = table.Column<double>(type: "float", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblInvoiceLineItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TblInvoiceLineItems_TBL_Invoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "TBL_Invoice",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TblInvoiceLineItems_TBL_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "TBL_Item",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Invoice_CompanyId",
                table: "TBL_Invoice",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Invoice_LabourId",
                table: "TBL_Invoice",
                column: "LabourId");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Invoice_TemplateId",
                table: "TBL_Invoice",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Item_InvoiceId",
                table: "TBL_Item",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Labour_FormatId",
                table: "TBL_Labour",
                column: "FormatId");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Permission_Menu_Id",
                table: "TBL_Permission",
                column: "Menu_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Permission_Role_Id",
                table: "TBL_Permission",
                column: "Role_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_Permission_User_Id",
                table: "TBL_Permission",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TBL_User_Role_Id",
                table: "TBL_User",
                column: "Role_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TblInvoiceLineItems_InvoiceId",
                table: "TblInvoiceLineItems",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TblInvoiceLineItems_ItemId",
                table: "TblInvoiceLineItems",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBL_Permission");

            migrationBuilder.DropTable(
                name: "TblInvoiceLineItems");

            migrationBuilder.DropTable(
                name: "TBL_Menu");

            migrationBuilder.DropTable(
                name: "TBL_User");

            migrationBuilder.DropTable(
                name: "TBL_Item");

            migrationBuilder.DropTable(
                name: "TBL_Role");

            migrationBuilder.DropTable(
                name: "TBL_Invoice");

            migrationBuilder.DropTable(
                name: "TBL_Company");

            migrationBuilder.DropTable(
                name: "TBL_Labour");

            migrationBuilder.DropTable(
                name: "TBL_Template");

            migrationBuilder.DropTable(
                name: "TBL_Format");
        }
    }
}
