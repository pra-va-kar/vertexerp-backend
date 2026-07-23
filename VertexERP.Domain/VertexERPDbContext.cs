using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain
{
    public class VertexERPDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string, IdentityUserClaim<string>, IdentityUserRole<string>, IdentityUserLogin<string>, ApplicationRoleClaim, IdentityUserToken<string>>
    {
        public VertexERPDbContext(DbContextOptions<VertexERPDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<EmployeeLeave>()
              .HasMany(el => el.EmployeeLeaveLogs)
              .WithOne(e => e.Leave)
              .HasForeignKey(e => e.LeaveId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeLeave>()
                .HasOne(el => el.Employee)
                .WithMany()
                .HasForeignKey(el => el.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeLeave>()
                .HasOne(el => el.Approver)
                .WithMany()
                .HasForeignKey(el => el.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeLeaveLog>()
                .HasOne(e => e.ActionBy)
                .WithMany()
                .HasForeignKey(e => e.ActionById)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Supervisor>()
             .HasOne(s => s.Employee)
             .WithMany()
             .HasForeignKey(s => s.SupervisorId)
             .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<EmployeeAddress>()
            .HasOne(e => e.Province)
            .WithMany()
            .HasForeignKey(e => e.ProvinceId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeAddress>()
                .HasOne(e => e.District)
                .WithMany()
                .HasForeignKey(e => e.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeAddress>()
                .HasOne(e => e.LocalLevel)
                .WithMany()
                .HasForeignKey(e => e.LocalLevelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EmployeeAddress>()
                .HasOne(e => e.Employee)
                .WithMany(x => x.EmployeeAddresses)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<VacancyReferall>()
                .HasOne(vr => vr.Employee)
                .WithMany()
                .HasForeignKey(v => v.ReferredBy)
                .OnDelete(DeleteBehavior.Restrict);
            base.OnModelCreating(builder);

            string SUPER_ADMIN_ID = "02174cf0-9412-4cfe-afbf-59f706d72cf6";
            string ROLE_ID = "341743f0-asd2-42de-afbf-59kmkkmk72cf6";
            string MANAGER_ROLE_ID = "271eae04-f893-4d60-b181-6e5bb60cc084";
            string EMPLOYEE_ROLE_ID = "f91429b7-9a71-4114-b582-e3cb133a16b9";
            string HR_ROLE_ID = "12345678-abcd-4321-efgh-5678ijklmnop";
            string ADMIN_ROLE_ID = "41d0f5ed-6270-41fb-90c5-cf5113f5d04f";


            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "Manager",
                NormalizedName = "MANAGER",
                Id = MANAGER_ROLE_ID,
                ConcurrencyStamp = MANAGER_ROLE_ID
            });
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "Admin",
                NormalizedName = "ADMIN",
                Id = ADMIN_ROLE_ID,
                ConcurrencyStamp = ADMIN_ROLE_ID
            });
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "Employee",
                NormalizedName = "EMPLOYEE",
                Id = EMPLOYEE_ROLE_ID,
                ConcurrencyStamp = EMPLOYEE_ROLE_ID
            });

            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "HR",
                NormalizedName = "HR",
                Id = HR_ROLE_ID,
                ConcurrencyStamp = HR_ROLE_ID
            });

            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "SuperAdmin",
                NormalizedName = "SUPERADMIN",
                Id = ROLE_ID,
                ConcurrencyStamp = ROLE_ID
            });

            var appUser = new ApplicationUser
            {
                Id = SUPER_ADMIN_ID,
                Email = "contact@vertexspecial.com",
                NormalizedEmail = "CONTACT@VERTEXSPECIAL.COM",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                UserName = "contact@vertexspecial.com",
                NormalizedUserName = "CONTACT@VERTEXSPECIAL.COM"
            };

            PasswordHasher<ApplicationUser> ph = new PasswordHasher<ApplicationUser>();
            appUser.PasswordHash = ph.HashPassword(appUser, "XqZVz03@$!!");

            builder.Entity<ApplicationUser>().HasData(appUser);

            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = ROLE_ID,
                UserId = SUPER_ADMIN_ID
            });
            builder.Entity<AnnouncementTag>()
                .HasKey(at => new { at.AnnouncementId, at.TagId });
        }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetRequest> AssetRequests { get; set; }
        public DbSet<AssetRequestLog> AssetRequestLogs { get; set; }
        public DbSet<AssetPhysicalVerification> AssetPhysicalVerifications { get; set; }
        public DbSet<Vender> Venders { get; set; }
        public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<RoleMenu> RoleMenus { get; set; }
        public DbSet<PurchaseRequestItem> PurchaseRequestItems { get; set; }
        public DbSet<PurchaseRequestApproval> PurchaseRequestApprovals { get; set; }
        public DbSet<VendorProposal> VendorProposals { get; set; }
        public DbSet<VendorProposalApproval> VendorProposalApprovals { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<VenderCategory> VenderCategory { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<LocalLevel> LocalLevels { get; set; }


        public DbSet<Department> Department { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeFiles> EmployeeFiles { get; set; }
        public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
        public DbSet<Supervisor> Supervisors { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<AnnouncementTag> AnnouncementTags { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<FiscalYear> FiscalYear { get; set; }
        public DbSet<LeaveConfiguration> LeaveConfigurations { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Workshift> Workshifts { get; set; }
        public DbSet<EmployeeLeave> EmployeeLeaves { get; set; }
        public DbSet<EmployeeLeaveLog> EmployeeLeaveLogs { get; set; }
        public DbSet<PolicyDocuments> PolicyDocuments { get; set; }
        public DbSet<LunchOrder> LunchOrders { get; set; }
        public DbSet<Notifications> Notifications { get; set; }
        public DbSet<Experience> Experience { get; set; }
        public DbSet<Vacancy> Vacancies { get; set; }
        public DbSet<VacancyReferall> VacancyReferalls { get; set; }
        public DbSet<HolidayAllocation> HolidayAllocations { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<Competency> Competency { get; set; }
        public DbSet<Criteria> Criteria { get; set; }
        public DbSet<CompetencyRemarks> CompetencyRemarks { get; set; }
        public DbSet<PerformanceEvaluation> PerformanceEvaluations { get; set; }
        public DbSet<ReviewAnswers> ReviewAnswers { get; set; }
        public DbSet<ReviewQuestions> ReviewQuestions { get; set; }
        public DbSet<RevokedToken> RevokedTokens { get; set; }
        public DbSet<BiometricSyncLog> BiometricSyncLogs { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehicleAssignment> VehicleAssignment { get; set; }
        public DbSet<EmployeeLeaveDates> EmployeeLeaveDates { get; set; }
        public DbSet<AssetReturn> AssetReturns { get; set; }
        public DbSet<InterviewEvaluation> InterviewEvaluations { get; set; }
        public DbSet<InterviewEvaluationDetails> InterviewEvaluationDetails { get; set; }
        public DbSet<AttendanceAdjustmentRequest> AttendanceAdjustmentRequests { get; set; }
        public DbSet<Form> Forms { get; set; }
        public DbSet<ReviewLog> ReviewLogs { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Utilization> Utilizations { get; set; }
        public DbSet<AssetCategory> AssetCategory { get; set; }
        public DbSet<AppModule> Modules { get; set; }
        public DbSet<ReferenceMaterial> ReferenceMaterials { get; set; }
        public DbSet<ReferenceMaterialCompletionTracking> ReferenceMaterialCompletionTrackings { get; set; }
        public DbSet<ResignationDetail> ResignationDetails { get; set; }
        public DbSet<ExitForm> ExitForm { get; set; }
        public DbSet<EmployeeExitFeedback> EmployeeExitFeedbacks { get; set;}
        public DbSet<EmployeeExitFeedbackDetail> EmployeeExitFeedbackDetails { get; set; }
        public DbSet<OfficeEvent> OfficeEvents { get; set; }
    }
}



