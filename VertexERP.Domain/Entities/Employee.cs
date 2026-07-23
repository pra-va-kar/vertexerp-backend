using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class Employee : EntityBase
    {
        [ForeignKey("Designation")]
        public int DesignationId { get; set; }
        public string? PanCardNumber { get; set; }
        public string? NationalCardNumber { get; set; }
        public string? CitizenshipNumber { get; set; }
        [ForeignKey("Gender")]
        public int GenderId { get; set; }
        [ForeignKey("Department")]
        public int? DepartmentId { get; set;}
        [ForeignKey("User")]
        public string UserId { get; set; }
        public DateOnly? DateOfJoining { get; set; }
        public BloodGroup? BloodGroup { get; set; }
        [ForeignKey("Workshift")]
        public int? WorkshiftId { get; set; }

        public string? EmergencyContactNumber { get; set; }
        public string? EmergencyContactPerson { get; set; }  
        public DateOnly? DateOfBirth { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? BankBranch { get; set; }
        public int? LeaveCount { get; set; } = 0;       
        public EmployeeType EmployeeType { get; set; } = EmployeeType.FullTime; 
        public virtual Department Department { get; set; }
        public virtual Gender Gender { get; set; }  
        public virtual ApplicationUser User { get; set; }
        public virtual Designation Designation { get; set; }
        public virtual Workshift Workshift { get; set; }

        public ICollection<EmployeeFiles> EmployeeFiles{ get; set; }
        public ICollection<EmployeeAddress> EmployeeAddresses { get; set; }
        public string? BankAccountName { get; set; }
        public DateOnly ReviewDate { get; set; }

        public int? EnrollId { get; set; }

        [StringLength(100)]
        public string? PickUpLocation { get; set; }

        public bool IsReferenceMaterialCompleted { get; set; } = false;

        public bool IsExitFeedbackInitiated { get; set; } = false;

        public string? JobDescription { get; set; }

    }
}
