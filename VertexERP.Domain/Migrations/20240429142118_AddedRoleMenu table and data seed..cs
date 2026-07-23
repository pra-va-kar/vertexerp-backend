using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexERP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AddedRoleMenutableanddataseed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoleMenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Menu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Actions = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleMenus", x => x.Id);
                });

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[RoleMenus] ON;

                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (1, N'SuperAdmin', N'ASSET', N'ASSET_C,ASSET_U,ASSET_R,ASSET_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (2, N'SuperAdmin', N'ASSET_REQUEST', N'ASSET_REQUEST_C,ASSET_REQUEST_U,ASSET_REQUEST_R,ASSET_REQUEST_D, ASSET_REQUEST_FOR, ASSET_REQUEST_APP, ASSET_REQUEST_REJ');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (3, N'SuperAdmin', N'USER', N'USER_C,USER_R,USER_U,USER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (4, N'SuperAdmin', N'PURCHASE_REQUEST', N'PURCHASE_REQUEST_C,PURCHASE_REQUEST_U,PURCHASE_REQUEST_R,PURCHASE_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (5, N'SuperAdmin', N'PURCHASE_ORDER', N'PURCHASE_ORDER_C,PURCHASE_ORDER_U,PURCHASE_ORDER_R,PURCHASE_ORDER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (6, N'SuperAdmin', N'VENDER', N'VENDER_C,VENDER_U,VENDER_R,VENDER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (7, N'SuperAdmin', N'ACCOUNT', N'ACCOUNT_C,ACCOUNT_R,ACCOUNT_U,ACCOUNT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (8, N'SuperAdmin', N'ANNOUNCEMENT', N'ANNOUNCEMENT_C,AANNOUNCEMENT_U,ANNOUNCEMENT_R,ANNOUNCEMENT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (9, N'SuperAdmin', N'ATTENDANCE', N'ATTENDANCE_C,ATTENDANCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (10, N'SuperAdmin', N'COUNTRY', N'COUNTRY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (11, N'SuperAdmin', N'DASHBOARD', N'DASHBOARD_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (12, N'SuperAdmin', N'DEPARTMENT', N'DEPARTMENT_C,DEPARTMENT_U,DEPARTMENT_R,DEPARTMENT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (13, N'SuperAdmin', N'DESIGNATION', N'DESIGNATION_C,DESIGNATION_U,DESIGNATION_R,DESIGNATION_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (14, N'SuperAdmin', N'DISTRICT', N'DISTRICT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (15, N'SuperAdmin', N'EMPLOYEE_LEAVE_REQUEST', N'EMPLOYEE_LEAVE_REQUEST_C, EMPLOYEE_LEAVE_REQUEST_R, EMPLOYEE_LEAVE_REQUEST_U, EMPLOYEE_LEAVE_REQUEST_FOR,EMPLOYEE_LEAVE_REQUEST_APP,EMPLOYEE_LEAVE_REQUEST_REJ');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (16, N'SuperAdmin', N'EXPERIENCE', N'EXPERIENCE_C,EXPERIENCE_U,EXPERIENCE_R,EXPERIENCE_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (17, N'SuperAdmin', N'FISCAL_YEAR', N'FISCAL_YEAR_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (18, N'SuperAdmin', N'HOLIDAY_ALLOCATION', N'HOLIDAY_ALLOCATION_C,HOLIDAY_ALLOCATION_U,HOLIDAY_ALLOCATION_R,HOLIDAY_ALLOCATION_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (19, N'SuperAdmin', N'LEAVE', N'LEAVE_C,LEAVE_U,LEAVE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (20, N'SuperAdmin', N'LUNCH_ORDER', N'LUNCH_ORDER_C,LUNCH_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (21, N'SuperAdmin', N'POLICY', N'POLICY_C,POLICY_R,POLICY_U,POLICY_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (22, N'SuperAdmin', N'PROVINCE', N'PROVINCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (23, N'SuperAdmin', N'TAG', N'TAG_C, TAG_U,TAG_R,TAG_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (24, N'SuperAdmin', N'VACANCY_REFERRAL', N'VACANCY_REFERRAL_C,VACANCY_REFERRAL_U,VACANCY_REFERRAL_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (25, N'SuperAdmin', N'VACANCY', N'VACANCY_C,VACANCY_U,VACANCY_R,VACANCY_D');

                
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (26, N'Admin', N'ASSET', N'ASSET_C,ASSET_U,ASSET_R,ASSET_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (27, N'Admin', N'ASSET_REQUEST', N'ASSET_REQUEST_C,ASSET_REQUEST_U,ASSET_REQUEST_R,ASSET_REQUEST_D, ASSET_REQUEST_FOR, ASSET_REQUEST_APP, ASSET_REQUEST_REJ');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (28, N'Admin', N'USER', N'USER_C,USER_R,USER_U,USER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (29, N'Admin', N'PURCHASE_REQUEST', N'PURCHASE_REQUEST_C,PURCHASE_REQUEST_U,PURCHASE_REQUEST_R,PURCHASE_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (30, N'Admin', N'PURCHASE_ORDER', N'PURCHASE_ORDER_C,PURCHASE_ORDER_U,PURCHASE_ORDER_R,PURCHASE_ORDER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (31, N'Admin', N'VENDER', N'VENDER_C,VENDER_U,VENDER_R,VENDER_D');   
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (32, N'Admin', N'ACCOUNT', N'ACCOUNT_C,ACCOUNT_R,ACCOUNT_U,ACCOUNT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (33, N'Admin', N'ANNOUNCEMENT', N'ANNOUNCEMENT_C,AANNOUNCEMENT_U,ANNOUNCEMENT_R,ANNOUNCEMENT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (34, N'Admin', N'ATTENDANCE', N'ATTENDANCE_C,ATTENDANCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (35, N'Admin', N'COUNTRY', N'COUNTRY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (36, N'Admin', N'DASHBOARD', N'DASHBOARD_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (37, N'Admin', N'DEPARTMENT', N'DEPARTMENT_C,DEPARTMENT_U,DEPARTMENT_R,DEPARTMENT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (38, N'Admin', N'DESIGNATION', N'DESIGNATION_C,DESIGNATION_U,DESIGNATION_R,DESIGNATION_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (39, N'Admin', N'DISTRICT', N'DISTRICT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (40, N'Admin', N'EMPLOYEE_LEAVE_REQUEST', N'EMPLOYEE_LEAVE_REQUEST_C, EMPLOYEE_LEAVE_REQUEST_R, EMPLOYEE_LEAVE_REQUEST_U,EMPLOYEE_LEAVE_REQUEST_FOR,EMPLOYEE_LEAVE_REQUEST_APP,EMPLOYEE_LEAVE_REQUEST_REJ');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (41, N'Admin', N'EXPERIENCE', N'EXPERIENCE_C,EXPERIENCE_U,EXPERIENCE_R,EXPERIENCE_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (42, N'Admin', N'FISCAL_YEAR', N'FISCAL_YEAR_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (43, N'Admin', N'HOLIDAY_ALLOCATION', N'HOLIDAY_ALLOCATION_C,HOLIDAY_ALLOCATION_U,HOLIDAY_ALLOCATION_R,HOLIDAY_ALLOCATION_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (44, N'Admin', N'LEAVE', N'LEAVE_C,LEAVE_U,LEAVE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (45, N'Admin', N'LUNCH_ORDER', N'LUNCH_ORDER_C,LUNCH_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (46, N'Admin', N'POLICY', N'POLICY_C,POLICY_R,POLICY_U,POLICY_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (47, N'Admin', N'PROVINCE', N'PROVINCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (48, N'Admin', N'TAG', N'TAG_C, TAG_U,TAG_R,TAG_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (49, N'Admin', N'VACANCY_REFERRAL', N'VACANCY_REFERRAL_C,VACANCY_REFERRAL_U,VACANCY_REFERRAL_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (50, N'Admin', N'VACANCY', N'VACANCY_C,VACANCY_U,VACANCY_R,VACANCY_D');
                
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (51, N'Manager', N'ASSET', N'ASSET_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (52, N'Manager', N'ASSET_REQUEST', N'ASSET_REQUEST_C,ASSET_REQUEST_FOR, ASSET_REQUEST_REJ,ASSET_REQUEST_R,ASSET_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (53, N'Manager', N'USER', N'USER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (54, N'Manager', N'PURCHASE_REQUEST', N'PURCHASE_REQUEST_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (55, N'Manager', N'PURCHASE_ORDER', N'PURCHASE_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (56, N'Manager', N'VENDER', N'VENDER_R,VENDER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (57, N'Manager', N'ACCOUNT', N'');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (58, N'Manager', N'ANNOUNCEMENT', N'ANNOUNCEMENT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (59, N'Manager', N'ATTENDANCE', N'ATTENDANCE_C,ATTENDANCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (60, N'Manager', N'COUNTRY', N'COUNTRY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (61, N'Manager', N'DASHBOARD', N'DASHBOARD_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (62, N'Manager', N'DEPARTMENT', N'DEPARTMENT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (63, N'Manager', N'DESIGNATION', N'DESIGNATION_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (64, N'Manager', N'DISTRICT', N'DISTRICT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (65, N'Manager', N'EMPLOYEE_LEAVE_REQUEST', N'EMPLOYEE_LEAVE_REQUEST_C, EMPLOYEE_LEAVE_REQUEST_R, EMPLOYEE_LEAVE_REQUEST_U,EMPLOYEE_LEAVE_REQUEST_FOR,EMPLOYEE_LEAVE_REQUEST_APP,EMPLOYEE_LEAVE_REQUEST_REJ');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (66, N'Manager', N'EXPERIENCE', N'EXPERIENCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (67, N'Manager', N'FISCAL_YEAR', N'FISCAL_YEAR_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (68, N'Manager', N'HOLIDAY_ALLOCATION', N'HOLIDAY_ALLOCATION_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (69, N'Manager', N'LEAVE', N'LEAVE_C,LEAVE_U,LEAVE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (70, N'Manager', N'LUNCH_ORDER', N'LUNCH_ORDER_C,LUNCH_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (71, N'Manager', N'POLICY', N'POLICY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (72, N'Manager', N'PROVINCE', N'PROVINCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (73, N'Manager', N'TAG', N'TAG_C, TAG_U,TAG_R,TAG_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (74, N'Manager', N'VACANCY_REFERRAL', N'VACANCY_REFERRAL_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (75, N'Manager', N'VACANCY', N'VACANCY_R');

                
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (76, N'HR', N'ASSET', N'ASSET_C,ASSET_U,ASSET_R,ASSET_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (77, N'HR', N'ASSET_REQUEST', N'ASSET_REQUEST_C,ASSET_REQUEST_REJ, ASSET_REQUEST_APP,ASSET_REQUEST_R,ASSET_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (78, N'HR', N'USER', N'USER_C,USER_R,USER_U,USER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (79, N'HR', N'PURCHASE_REQUEST', N'PURCHASE_REQUEST_C,PURCHASE_REQUEST_U,PURCHASE_REQUEST_R,PURCHASE_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (80, N'HR', N'PURCHASE_ORDER', N'PURCHASE_ORDER_C,PURCHASE_ORDER_U,PURCHASE_ORDER_R,PURCHASE_ORDER_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (81, N'HR', N'VENDER', N'VENDER_C,VENDER_U,VENDER_R,VENDER_D');                                                                           
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (82, N'HR', N'ACCOUNT', N'ACCOUNT_C,ACCOUNT_R,ACCOUNT_U,ACCOUNT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (83, N'HR', N'ANNOUNCEMENT', N'ANNOUNCEMENT_C,AANNOUNCEMENT_U,ANNOUNCEMENT_R,ANNOUNCEMENT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (84, N'HR', N'ATTENDANCE', N'ATTENDANCE_C,ATTENDANCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (85, N'HR', N'COUNTRY', N'COUNTRY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (86, N'HR', N'DASHBOARD', N'DASHBOARD_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (87, N'HR', N'DEPARTMENT', N'DEPARTMENT_C,DEPARTMENT_U,DEPARTMENT_R,DEPARTMENT_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (88, N'HR', N'DESIGNATION', N'DESIGNATION_C,DESIGNATION_U,DESIGNATION_R,DESIGNATION_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (89, N'HR', N'DISTRICT', N'DISTRICT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (90, N'HR', N'EMPLOYEE_LEAVE_REQUEST', N'EMPLOYEE_LEAVE_REQUEST_C, EMPLOYEE_LEAVE_REQUEST_R, EMPLOYEE_LEAVE_REQUEST_U,EMPLOYEE_LEAVE_REQUEST_FOR,EMPLOYEE_LEAVE_REQUEST_APP,EMPLOYEE_LEAVE_REQUEST_REJ');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (91, N'HR', N'EXPERIENCE', N'EXPERIENCE_C,EXPERIENCE_U,EXPERIENCE_R,EXPERIENCE_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (92, N'HR', N'FISCAL_YEAR', N'FISCAL_YEAR_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (93, N'HR', N'HOLIDAY_ALLOCATION', N'HOLIDAY_ALLOCATION_C,HOLIDAY_ALLOCATION_U,HOLIDAY_ALLOCATION_R,HOLIDAY_ALLOCATION_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (94, N'HR', N'LEAVE', N'LEAVE_C,LEAVE_U,LEAVE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (95, N'HR', N'LUNCH_ORDER', N'LUNCH_ORDER_C,LUNCH_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (96, N'HR', N'POLICY', N'POLICY_C,POLICY_R,POLICY_U,POLICY_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (97, N'HR', N'PROVINCE', N'PROVINCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (98, N'HR', N'TAG', N'TAG_C, TAG_U,TAG_R,TAG_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (99, N'HR', N'VACANCY_REFERRAL', N'VACANCY_REFERRAL_C,VACANCY_REFERRAL_U,VACANCY_REFERRAL_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (100, N'HR', N'VACANCY', N'VACANCY_C,VACANCY_U,VACANCY_R,VACANCY_D');


                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (101, N'Employee', N'ASSET', N'ASSET_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (102, N'Employee', N'ASSET_REQUEST', N'ASSET_REQUEST_C,ASSET_REQUEST_U,ASSET_REQUEST_R,ASSET_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (103, N'Employee', N'USER', N'USER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (104, N'Employee', N'PURCHASE_REQUEST', N'PURCHASE_REQUEST_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (105, N'Employee', N'PURCHASE_ORDER', N'PURCHASE_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (106, N'Employee', N'VENDER', N'VENDER_R,VENDER_D');                                                                                        
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (107, N'Employee', N'ACCOUNT', N'');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (108, N'Employee', N'ANNOUNCEMENT', N'ANNOUNCEMENT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (109, N'Employee', N'ATTENDANCE', N'ATTENDANCE_C,ATTENDANCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (110, N'Employee', N'COUNTRY', N'COUNTRY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (111, N'Employee', N'DASHBOARD', N'DASHBOARD_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (112, N'Employee', N'DEPARTMENT', N'DEPARTMENT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (113, N'Employee', N'DESIGNATION', N'DESIGNATION_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (114, N'Employee', N'DISTRICT', N'DISTRICT_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (115, N'Employee', N'EMPLOYEE_LEAVE_REQUEST', N'EMPLOYEE_LEAVE_REQUEST_C, EMPLOYEE_LEAVE_REQUEST_R, EMPLOYEE_LEAVE_REQUEST_U');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (116, N'Employee', N'EXPERIENCE', N'EXPERIENCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (117, N'Employee', N'FISCAL_YEAR', N'FISCAL_YEAR_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (118, N'Employee', N'HOLIDAY_ALLOCATION', N'HOLIDAY_ALLOCATION_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (119, N'Employee', N'LEAVE', N'LEAVE_C,LEAVE_U,LEAVE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (120, N'Employee', N'LUNCH_ORDER', N'LUNCH_ORDER_C,LUNCH_ORDER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (121, N'Employee', N'POLICY', N'POLICY_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (122, N'Employee', N'PROVINCE', N'PROVINCE_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (123, N'Employee', N'TAG', N'TAG_C, TAG_U,TAG_R,TAG_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (124, N'Employee', N'VACANCY_REFERRAL', N'VACANCY_REFERRAL_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (125, N'Employee', N'VACANCY', N'VACANCY_R');
                
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (126, N'User', N'ASSET', N'ASSET_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (127, N'User', N'ASSET_REQUEST', N'ASSET_REQUEST_C,ASSET_REQUEST_U,ASSET_REQUEST_R,ASSET_REQUEST_D');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (128, N'User', N'USER', N'USER_R');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (129, N'User', N'PURCHASE_REQUEST', N'');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (130, N'User', N'PURCHASE_ORDER', N'');
                INSERT [dbo].[RoleMenus] ([Id], [Role], [Menu], [Actions]) VALUES (131, N'User', N'VENDER', N'');
                
                SET IDENTITY_INSERT [dbo].[RoleMenus] OFF;
                ");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e554ea8d-73aa-4edc-9a10-dddc01b7864f", "AQAAAAIAAYagAAAAEKJVyUc4kRFy67/cF/INAD6Z2Jwoj36mvy2LmZMxFR4jzl3xZO9QWZlyKKztUGyU0w==", "8f762d65-f35f-4bc9-afc4-ebde37dc5afb" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoleMenus");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0-9412-4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bce68a74-8c18-47f2-8ed1-5232e59b2bbb", "AQAAAAIAAYagAAAAEAGka7uaOEFsco5RCzpaVJG7kgLLe5Z85dR4ACDz0He0aZoXq3c3AwSfMo+bBWTH2Q==", "5eb57f4c-d0f6-4b72-91f1-d13d8a5032fd" });
        }
    }
}
