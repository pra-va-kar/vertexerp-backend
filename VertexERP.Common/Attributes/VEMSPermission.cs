using System.Collections.ObjectModel;

namespace VertexERP.Common.Attributes
{
    public static class VEMSAction
    {
        public const string View = nameof(View);
        public const string Create = nameof(Create);
        public const string Update = nameof(Update);
        public const string Delete = nameof(Delete);
        public const string Export = nameof(Export);
        public const string Cancel = nameof(Cancel);
    }

    public static class VEMSResource
    {
        public const string Accounts = nameof(Accounts);
        public const string Annoucements = nameof(Annoucements);
        public const string Assets = nameof(Assets);
        public const string AssetRequests = nameof(AssetRequests);
        public const string AssetReturn = nameof(AssetReturn);
        public const string Attendance = nameof(Attendance);
        public const string AttendanceRequests = nameof(AttendanceRequests);
        public const string AppModules = nameof(AppModules);
        public const string Dashboard = nameof(Dashboard);
        public const string Departments = nameof(Departments);
        public const string Designations = nameof(Designations);
        public const string Downloads = nameof(Downloads);
        public const string Employee = nameof(Employee);
        public const string EmployeeLeaves = nameof(EmployeeLeaves);
        public const string Experience = nameof(Experience);
        public const string FiscalYear = nameof(FiscalYear);
        public const string HolidayAllocation = nameof(HolidayAllocation);
        public const string Interview = nameof(Interview);
        public const string LeaveConfiguration = nameof(LeaveConfiguration);
        public const string LunchOrder = nameof(LunchOrder);
        public const string Notifications = nameof(Notifications);
        public const string Policy = nameof(Policy);
        public const string Projects = nameof(Projects);
        public const string AppPermissions = nameof(AppPermissions);
        public const string ReviewForms = nameof(ReviewForms);
        public const string Reviews = nameof(Reviews);
        public const string Tags = nameof(Tags);
        public const string Utilization = nameof(Utilization);
        public const string VacancyReferrals = nameof(VacancyReferrals);
        public const string Vacancy = nameof(Vacancy);
        public const string VehicleAssignment = nameof(VehicleAssignment);
        public const string Vehicles = nameof(Vehicles);
        public const string Workshifts = nameof(Workshifts);
        public const string ReferenceMaterial = nameof(ReferenceMaterial);
        public const string ResignationDetails = nameof(ResignationDetails);
        public const string ExitForm = nameof(ExitForm);
        public const string ReferenceMaterialCompletionTracking = nameof(ReferenceMaterialCompletionTracking);
        public const string OfficeEvent = nameof(OfficeEvent);


    }
    public static class VEMSPermissions
    {
        private static readonly VEMSPermission[] _all = new VEMSPermission[]
        {
            #region Accounts
            new("View Accounts", VEMSAction.View, VEMSResource.Accounts),
            new("Create Accounts", VEMSAction.Create, VEMSResource.Accounts),
            new("Update Accounts", VEMSAction.Update, VEMSResource.Accounts),
            new("Delete Accounts", VEMSAction.Delete, VEMSResource.Accounts),
            #endregion

            #region Annoucements
            new("View Annoucements", VEMSAction.View, VEMSResource.Annoucements),
            new("Create Annoucements", VEMSAction.Create, VEMSResource.Annoucements),
            new("Update Annoucements", VEMSAction.Update, VEMSResource.Annoucements),
            new("Delete Annoucements", VEMSAction.Delete, VEMSResource.Annoucements),
            #endregion

            #region Assets
            new("View Assets", VEMSAction.View, VEMSResource.Assets),
            new("Create Assets", VEMSAction.Create, VEMSResource.Assets),
            new("Update Assets", VEMSAction.Update, VEMSResource.Assets),
            new("Delete Assets", VEMSAction.Delete, VEMSResource.Assets),
            #endregion

            #region AssetRequests
            new("View AssetRequests", VEMSAction.View, VEMSResource.AssetRequests),
            new("Create AssetRequests", VEMSAction.Create, VEMSResource.AssetRequests),
            new("Update AssetRequests", VEMSAction.Update, VEMSResource.AssetRequests),
            new("Delete AssetRequests", VEMSAction.Cancel, VEMSResource.AssetRequests),
            #endregion

            #region AssetReturn
            new("View AssetReturn", VEMSAction.View, VEMSResource.AssetReturn),
            new("Create AssetReturn", VEMSAction.Create, VEMSResource.AssetReturn),
            new("Update AssetReturn", VEMSAction.Update, VEMSResource.AssetReturn),
            new("Delete AssetReturn", VEMSAction.Delete, VEMSResource.AssetReturn),
            #endregion

            #region Attendance
            new("View Attendance", VEMSAction.View, VEMSResource.Attendance),
            new("Create Attendance", VEMSAction.Create, VEMSResource.Attendance),
            new("Update Attendance", VEMSAction.Update, VEMSResource.Attendance),
            new("Delete Attendance", VEMSAction.Delete, VEMSResource.Attendance),
            #endregion

            #region AttendanceRequests
            new("View AttendanceRequests", VEMSAction.View, VEMSResource.AttendanceRequests),
            new("Create AttendanceRequests", VEMSAction.Create, VEMSResource.AttendanceRequests),
            new("Update AttendanceRequests", VEMSAction.Update, VEMSResource.AttendanceRequests),
            new("Delete AttendanceRequests", VEMSAction.Cancel, VEMSResource.AttendanceRequests),
            #endregion

            #region AppModules
            new("View AppModules", VEMSAction.View, VEMSResource.AppModules),
            new("Create AppModules", VEMSAction.Create, VEMSResource.AppModules),
            new("Update AppModules", VEMSAction.Update, VEMSResource.AppModules),
            new("Delete AppModules", VEMSAction.Cancel, VEMSResource.AppModules),
            #endregion

            #region Dashboard
            new("View Dashboard", VEMSAction.View, VEMSResource.Dashboard),
            #endregion

            #region Departments
            new("View Departments", VEMSAction.View, VEMSResource.Departments),
            new("Create Departments", VEMSAction.Create, VEMSResource.Departments),
            new("Update Departments", VEMSAction.Update, VEMSResource.Departments),
            new("Delete Departments", VEMSAction.Delete, VEMSResource.Departments),
            #endregion

            #region Designations
            new("View Designations", VEMSAction.View, VEMSResource.Designations),
            new("Create Designations", VEMSAction.Create, VEMSResource.Designations),
            new("Update Designations", VEMSAction.Update, VEMSResource.Designations),
            new("Delete Designations", VEMSAction.Delete, VEMSResource.Designations),
            #endregion

            #region Downloads
            new("Export Downloads", VEMSAction.Export, VEMSResource.Downloads),
            #endregion

            #region EmployeeLeaves
            new("View EmployeeLeaves", VEMSAction.View, VEMSResource.EmployeeLeaves),
            new("Create EmployeeLeaves", VEMSAction.Create, VEMSResource.EmployeeLeaves),
            new("Update EmployeeLeaves", VEMSAction.Update, VEMSResource.EmployeeLeaves),
            new("Delete EmployeeLeaves", VEMSAction.Delete, VEMSResource.EmployeeLeaves),
            #endregion

            #region Experience
            new("View Experience", VEMSAction.View, VEMSResource.Experience),
            new("Create Experience", VEMSAction.Create, VEMSResource.Experience),
            new("Update Experience", VEMSAction.Update, VEMSResource.Experience),
            new("Delete Experience", VEMSAction.Delete, VEMSResource.Experience),
            #endregion

            #region FiscalYear
            new("View FiscalYear", VEMSAction.View, VEMSResource.FiscalYear),
            new("Create FiscalYear", VEMSAction.Create, VEMSResource.FiscalYear),
            new("Update FiscalYear", VEMSAction.Update, VEMSResource.FiscalYear),
            new("Delete FiscalYear", VEMSAction.Delete, VEMSResource.FiscalYear),
            #endregion

            #region HolidayAllocation
            new("View HolidayAllocation", VEMSAction.View, VEMSResource.HolidayAllocation),
            new("Create HolidayAllocation", VEMSAction.Create, VEMSResource.HolidayAllocation),
            new("Update HolidayAllocation", VEMSAction.Update, VEMSResource.HolidayAllocation),
            new("Delete HolidayAllocation", VEMSAction.Delete, VEMSResource.HolidayAllocation),
            #endregion

            #region Interview
            new("View Interview", VEMSAction.View, VEMSResource.Interview),
            new("Create Interview", VEMSAction.Create, VEMSResource.Interview),
            new("Update Interview", VEMSAction.Update, VEMSResource.Interview),
            new("Delete Interview", VEMSAction.Delete, VEMSResource.Interview),
            #endregion

            #region LeaveConfiguration
            new("View LeaveConfiguration", VEMSAction.View, VEMSResource.LeaveConfiguration),
            new("Create LeaveConfiguration", VEMSAction.Create, VEMSResource.LeaveConfiguration),
            new("Update LeaveConfiguration", VEMSAction.Update, VEMSResource.LeaveConfiguration),
            new("Delete LeaveConfiguration", VEMSAction.Delete, VEMSResource.LeaveConfiguration),
            #endregion

            #region LunchOrder
            new("View LunchOrder", VEMSAction.View, VEMSResource.LunchOrder),
            new("Create LunchOrder", VEMSAction.Create, VEMSResource.LunchOrder),
            new("Update LunchOrder", VEMSAction.Update, VEMSResource.LunchOrder),
            new("Delete LunchOrder", VEMSAction.Cancel, VEMSResource.LunchOrder),
            #endregion

            #region Notifications
            new("View Notifications", VEMSAction.View, VEMSResource.Notifications),
            new("Create Notifications", VEMSAction.Create, VEMSResource.Notifications),
            new("Update Notifications", VEMSAction.Update, VEMSResource.Notifications),
            new("Delete Notifications", VEMSAction.Delete, VEMSResource.Notifications),
            #endregion

            #region Policy
            new("View Policy", VEMSAction.View, VEMSResource.Policy),
            new("Create Policy", VEMSAction.Create, VEMSResource.Policy),
            new("Update Policy", VEMSAction.Update, VEMSResource.Policy),
            new("Delete Policy", VEMSAction.Delete, VEMSResource.Policy),
            #endregion

            #region Projects
            new("View Projects", VEMSAction.View, VEMSResource.Projects),
            new("Create Projects", VEMSAction.Create, VEMSResource.Projects),
            new("Update Projects", VEMSAction.Update, VEMSResource.Projects),
            new("Delete Projects", VEMSAction.Delete, VEMSResource.Projects),
            #endregion

            #region AppPermissions
            new("View Permissions", VEMSAction.View, VEMSResource.AppPermissions),
            new("Create Permissions", VEMSAction.Create, VEMSResource.AppPermissions),
            new("Update Permissions", VEMSAction.Update, VEMSResource.AppPermissions),
            new("Delete Permissions", VEMSAction.Delete, VEMSResource.AppPermissions),
            #endregion

            #region ReviewForms
            new("View ReviewForms", VEMSAction.View, VEMSResource.ReviewForms),
            new("Create ReviewForms", VEMSAction.Create, VEMSResource.ReviewForms),
            new("Update ReviewForms", VEMSAction.Update, VEMSResource.ReviewForms),
            new("Delete ReviewForms", VEMSAction.Delete, VEMSResource.ReviewForms),
            #endregion

            #region Reviews
            new("View Reviews", VEMSAction.View, VEMSResource.Reviews),
            new("Create Reviews", VEMSAction.Create, VEMSResource.Reviews),
            new("Update Reviews", VEMSAction.Update, VEMSResource.Reviews),
            new("Delete Reviews", VEMSAction.Delete, VEMSResource.Reviews),
            #endregion

            #region Tags
            new("View Tags", VEMSAction.View, VEMSResource.Tags),
            new("Create Tags", VEMSAction.Create, VEMSResource.Tags),
            new("Update Tags", VEMSAction.Update, VEMSResource.Tags),
            new("Delete Tags", VEMSAction.Delete, VEMSResource.Tags),
            #endregion

            #region Utilization
            new("View Utilization", VEMSAction.View, VEMSResource.Utilization),
            new("Create Utilization", VEMSAction.Create, VEMSResource.Utilization),
            new("Update Utilization", VEMSAction.Update, VEMSResource.Utilization),
            new("Delete Utilization", VEMSAction.Delete, VEMSResource.Utilization),
            #endregion

            #region VacancyReferrals
            new("View VacancyReferrals", VEMSAction.View, VEMSResource.VacancyReferrals),
            new("Create VacancyReferrals", VEMSAction.Create, VEMSResource.VacancyReferrals),
            new("Update VacancyReferrals", VEMSAction.Update, VEMSResource.VacancyReferrals),
            new("Delete VacancyReferrals", VEMSAction.Delete, VEMSResource.VacancyReferrals),
            #endregion

            #region Vacancy
            new("View Vacancy", VEMSAction.View, VEMSResource.Vacancy),
            new("Create Vacancy", VEMSAction.Create, VEMSResource.Vacancy),
            new("Update Vacancy", VEMSAction.Update, VEMSResource.Vacancy),
            new("Delete Vacancy", VEMSAction.Delete, VEMSResource.Vacancy),
            #endregion

            #region VehicleAssignment
            new("View VehicleAssignment", VEMSAction.View, VEMSResource.VehicleAssignment),
            new("Create VehicleAssignment", VEMSAction.Create, VEMSResource.VehicleAssignment),
            new("Update VehicleAssignment", VEMSAction.Update, VEMSResource.VehicleAssignment),
            new("Delete VehicleAssignment", VEMSAction.Delete, VEMSResource.VehicleAssignment),
            #endregion

            #region Vehicles
            new("View Assets", VEMSAction.View, VEMSResource.Vehicles),
            new("Create Assets", VEMSAction.Create, VEMSResource.Vehicles),
            new("Update Assets", VEMSAction.Update, VEMSResource.Vehicles),
            new("Delete Assets", VEMSAction.Delete, VEMSResource.Vehicles),
            #endregion

            #region WorkShifts
            new("View WorkShifts", VEMSAction.View, VEMSResource.Workshifts),
            new("Create WorkShifts", VEMSAction.Create, VEMSResource.Workshifts),
            new("Update WorkShifts", VEMSAction.Update, VEMSResource.Workshifts),
            new("Delete WorkShifts", VEMSAction.Delete, VEMSResource.Workshifts),
            #endregion

            #region ReferenceMaterial
            new("View ReferenceMaterial", VEMSAction.View, VEMSResource.ReferenceMaterial),
            new("Create ReferenceMaterial", VEMSAction.Create, VEMSResource.ReferenceMaterial),
            new("Update ReferenceMaterial", VEMSAction.Update, VEMSResource.ReferenceMaterial),
            new("Create ReferenceMaterial", VEMSAction.Delete, VEMSResource.ReferenceMaterial),
            #endregion
            #region ResignationDetails
            new("View ResignationDetails", VEMSAction.View, VEMSResource.ResignationDetails),
            new("Create ResignationDetails", VEMSAction.Create, VEMSResource.ResignationDetails),
            new("Update ResignationDetails", VEMSAction.Update, VEMSResource.ResignationDetails),
            new("Create ResignationDetails", VEMSAction.Delete, VEMSResource.ResignationDetails),
            #endregion
            #region ExitForm
            new("View ExitForm", VEMSAction.View, VEMSResource.ExitForm),
            new("Create ExitForm", VEMSAction.Create, VEMSResource.ExitForm),
            new("Update ExitForm", VEMSAction.Update, VEMSResource.ExitForm),
            new("Create ExitForm", VEMSAction.Delete, VEMSResource.ExitForm),
            #endregion
            #region ReferenceMaterialCompletionTracking
            new("View ReferenceMaterialCompletionTracking", VEMSAction.View, VEMSResource.ReferenceMaterialCompletionTracking),
            new("Create ReferenceMaterialCompletionTracking", VEMSAction.Create, VEMSResource.ReferenceMaterialCompletionTracking),
            new("Update ReferenceMaterialCompletionTracking", VEMSAction.Update, VEMSResource.ReferenceMaterialCompletionTracking),
            new("Create ReferenceMaterialCompletionTracking", VEMSAction.Delete, VEMSResource.ReferenceMaterialCompletionTracking),
            #endregion

            #region OfficeEvent
            new("View OfficeEvent", VEMSAction.View, VEMSResource.OfficeEvent),
            new("Create OfficeEvent", VEMSAction.Create, VEMSResource.OfficeEvent),
            new("Update OfficeEvent", VEMSAction.Update, VEMSResource.OfficeEvent),
            new("Delete OfficeEvent", VEMSAction.Delete, VEMSResource.OfficeEvent),
            #endregion
        };
        public static IReadOnlyList<VEMSPermission> All { get; } = new ReadOnlyCollection<VEMSPermission>(_all);

    }
    public record VEMSPermission(string Description, string Action, string Resource)
    {
        public string Name => NameFor(Action, Resource);
        public static string NameFor(string action, string resource) => $"Permissions.{resource}.{action}";
    }
}
