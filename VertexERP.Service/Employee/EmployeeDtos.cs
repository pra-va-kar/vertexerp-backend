using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text.Json.Serialization;
using VertexERP.Common.Extension;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Service.Department;

namespace VertexERP.Service.EmployeeService
{
    public class EmployeeAddressDto : IValidatableObject
    {
        [GreaterThanZero]
        public int? DistrictId { get; set; }
        [GreaterThanZero]
        public int? ProvinceId { get; set; }
        [GreaterThanZero]
        public int? LocalLevelId { get; set; }
        [StringLength(100, ErrorMessage = "Street name cannot exceed 100 characters.")]
        public string? Street { get; set; }

        [StringLength(10, ErrorMessage = "House number cannot exceed 10 characters.")]
        public string? HouseNumber { get; set; }

        [Required(ErrorMessage = "Address type is required.")]
        [EnumDataType(typeof(AddressType), ErrorMessage = "Address value doesn't exist.")]
        public AddressType AddressType { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

    public class EmployeeAddressDetailedDto
    {
        public int? DistrictId { get; set; }

        public string? DistrictName { get; set; }


        public int? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }


        public int? LocalLevelId { get; set; }
        public string? LocalLevelName { get; set; }

        public string? Street { get; set; }

        public string? HouseNumber { get; set; }

        public AddressType? AddressType { get; set; }
        public string? AddressTypeName { get; set; }

    }


    public class UpdateEmployeeDto
    {
        [Required(ErrorMessage = "EmployeeId is required.")]
        public string Id { get; set; }
        public string FullName { get; set; }
        [EnumDataType(typeof(BloodGroup), ErrorMessage = "Blood group doesn't exist.")]
        public BloodGroup? BloodGroup { get; set; }
        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }

        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? EmergencyContactNumber { get; set; }

        [StringLength(100, ErrorMessage = "Emergency contact person name cannot exceed 100 characters.")]
        public string? EmergencyContactPerson { get; set; }
        public int? DesignationId { get; set; }
        public int? DepartmentId { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        public int? GenderId { get; set; }
        public string? PanCardNumber { get; set; }
        public string? NationalCardNumber { get; set; }
        public string? CitizenshipNumber { get; set; }

    }
    public class HRUpdateEmployeeDto
    {
        [Required(ErrorMessage = "EmployeeId is required.")]
        public string Id { get; set; }
        [MinLength(2)]
        public string FullName { get; set; }
        public int? SupervisorId { get; set; }
        public DateOnly? JoiningDate { get; set; }
        public EmployeeType? EmployeeType { get; set; }
        public int? DesignationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? WorkshiftId { get; set; }
        public string? RoleId { get; set; }
        [StringLength(150, ErrorMessage = "BankName cannot exceed 150 characters.")]
        public string? BankName { get; set; }
        [StringLength(50, ErrorMessage = "BankAccountNumber cannot exceed 20 characters.")]
        public string? BankAccountNumber { get; set; }
        [StringLength(100, ErrorMessage = "BankBranch cannot exceed 100 characters.")]
        public string? BankBranch { get; set; }
        [StringLength(100, ErrorMessage = "BankAccountHolderName cannot exceed 100 characters.")]
        public string? BankAccountHolderName { get; set; }
        public string? JobDescription { get; set; }

    }

    public class EmployeeDetailedDto
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationType { get; set; }
        public string? PanCardNumber { get; set; }
        public string? NationalCardNumber { get; set; }
        public string? CitizenshipNumber { get; set; }
        public int GenderId { get; set; }
        public string GenderType { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string UserId { get; set; }
        public DateOnly? DateOfJoining { get; set; }
        public BloodGroup? BloodGroup { get; set; }
        public string? BloodGroupName { get; set; }
        public string? EmergencyContactNumber { get; set; }
        public string? EmergencyContactPerson { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public bool IsActive { get; set; } = true;
        public List<EmployeeFileDetailedDto> Files { get; set; } = new List<EmployeeFileDetailedDto>();
        public List<EmployeeAddressDetailedDto> Address { get; set; } = new List<EmployeeAddressDetailedDto>();
        public int? SupervisorId { get; set; }
        public string? SupervisorName { get; set; }
        public int? EmployeeId { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? BankBranch { get; set; }
        public string? BankAccountHolderName { get; set; }
        public int LeaveCount { get; set; }
        public int? WorkShiftId { get; set; }
        public string? WorkShiftType { get; set; }
        public DateOnly ReviewDate { get; set; }
        public DateOnly JoiningDate { get; set; }
        public string? RoleId { get; set; }
        public string? Role { get; set; }
        public string PhoneNumber { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public string JobDescription { get; set; }

    }
    public class EmployeeFileDetailedDto
    {
        public string FilePath { get; set; }
        public EmployeeFileType FileType { get; set; }
        public string FileTypeName { get; set; }

    }
    public class EmployeeFilesDto
    {
        public string FilePath { get; set; }
        public EmployeeFileType FileType { get; set; }
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual EmployeeDetailedDto Employee { get; set; }
    }


    public class RegisterEmployeeDto : IValidatableObject
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
        public string FullName { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [EnumDataType(typeof(BloodGroup), ErrorMessage = "Blood group doesn't exist.")]
        public BloodGroup? BloodGroup { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required]
        public string RoleId { get; set; }

        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? EmergencyContactNumber { get; set; }

        [StringLength(100, ErrorMessage = "Emergency contact person name cannot exceed 100 characters.")]
        public string? EmergencyContactPerson { get; set; }
        [GreaterThanZero]
        [Required(ErrorMessage = "DepartmentId is required.")]
        public int DepartmentId { get; set; }
        [GreaterThanZero]
        public int? WorkshiftId { get; set; }
        [GreaterThanZero]

        [Required(ErrorMessage = "DesignationId is required.")]
        public int DesignationId { get; set; }
        [GreaterThanZero]

        [Required(ErrorMessage = "GenderId is required.")]
        public int GenderId { get; set; }
        [StringLength(100, ErrorMessage = "PanCardNumber cannot exceed 100 characters.")]

        public string? PanCardNumber { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? PanCardFrontFile { get; set; }
        [StringLength(100, ErrorMessage = "NationalCardNumber cannot exceed 100 characters.")]

        public string? NationalCardNumber { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? NationalCardFrontFile { get; set; }

        [StringLength(100, ErrorMessage = "CitizenshipNumber cannot exceed 100 characters.")]
        public string? CitizenshipNumber { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]

        public IFormFile? CitizenshipFrontFile { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? CitizenshipBackFile { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? NationalCardBackFile { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? PanCardBackFile { get; set; }


        public List<EmployeeAddressDto>? Addresses { get; set; } = new List<EmployeeAddressDto>();
        [Range(0, int.MaxValue, ErrorMessage = "Leave count must be greater than or equal to 0.")]
        public int? LeaveCount { get; set; } = 0;
        [Required(ErrorMessage = "Employee Type is required")]
        [EnumDataType(typeof(EmployeeType), ErrorMessage = "Employee Type doesn't exist.")]
        public EmployeeType EmployeeType { get; set; }
        public string ClientUrl { get; set; }
        [StringLength(150, ErrorMessage = "BankName cannot exceed 150 characters.")]
        public string? BankName { get; set; }
        [StringLength(20, ErrorMessage = "BankAccountNumber cannot exceed 20 characters.")]
        public string? BankAccountNumber { get; set; }
        [StringLength(100, ErrorMessage = "BankBranch cannot exceed 100 characters.")]
        public string? BankBranch { get; set; }
        [StringLength(100, ErrorMessage = "BankAccountHolderName cannot exceed 100 characters.")]
        public string? BankAccountHolderName { get; set; }
        //[Required(ErrorMessage = "Supervisor is required.")]
        public int? SupervisorId { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Addresses.Any())
            {
                if (Addresses?.Count != 2)
                {
                    yield return new ValidationResult("Exactly two addresses are required: one Permanent and one Temporary.", new[] { nameof(Addresses) });
                }

                bool hasPermanent = Addresses.Any(a => a.AddressType == AddressType.Permanent);
                bool hasTemporary = Addresses.Any(a => a.AddressType == AddressType.Temporary);
                if (!hasPermanent || !hasTemporary)
                {
                    yield return new ValidationResult("There must be one Permanent address and one Temporary address.", new[] { nameof(Addresses) });
                }

                // Validate each address object
                foreach (var address in Addresses)
                {
                    var context = new ValidationContext(address, serviceProvider: null, items: null);
                    Validator.ValidateObject(address, context, validateAllProperties: true);
                } 
            }
        }
        [Required(ErrorMessage = "Review Date is required.")]
        public DateOnly ReviewDate { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? Photo { get; set; }
        [Required(ErrorMessage = "Joining Date is required.")]
        public DateOnly JoiningDate { get; set; }
        public string? JobDescription { get; set; }
    }
    public class EmployeeDropDownDto
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? DesignationName { get; set; }

    }

    public class UnreturnedAssetsDTO
    {
        public int AssetId { get; set; }
        public string AssetName { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public string? Type { get; set; }
        public DateOnly RequestedOn { get; set; }
        public string? Approver { get; set; }
        public DateOnly? ApprovedOn { get; set; }
        public string? Approvalremarks { get; set; }
    }

    public class OffBoardedEmployeeDTO
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateOnly? OffBoardingDate { get; set; }
    }

    public class SelfUpdateDTO : IValidatableObject
    {
        public DateOnly? DateOfBirth { get; set; }

        [EnumDataType(typeof(BloodGroup), ErrorMessage = "Blood group doesn't exist.")]
        public BloodGroup? BloodGroup { get; set; }

        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }
        public List<EmployeeAddressDto>? Addresses { get; set; } = new List<EmployeeAddressDto>();
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Addresses.Any())
            {
                if (Addresses?.Count() != 2)
                {
                    yield return new ValidationResult("Exactly two addresses are required: one Permanent and one Temporary.", new[] { nameof(Addresses) });
                }

                bool hasPermanent = Addresses.Any(a => a.AddressType == AddressType.Permanent);
                bool hasTemporary = Addresses.Any(a => a.AddressType == AddressType.Temporary);
                if (!hasPermanent || !hasTemporary)
                {
                    yield return new ValidationResult("There must be one Permanent address and one Temporary address.", new[] { nameof(Addresses) });
                }

                // Validate each address object
                foreach (var address in Addresses)
                {
                    var context = new ValidationContext(address, serviceProvider: null, items: null);
                    Validator.ValidateObject(address, context, validateAllProperties: true);
                } 
            }
        }
        [StringLength(100, ErrorMessage = "PanCardNumber cannot exceed 100 characters.")]
        [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "PanCardNumber name cannot be just whitespace.")]
        public string? PanCardNumber { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? PanCardFrontFile { get; set; }
        [StringLength(100, ErrorMessage = "NationalCardNumber cannot exceed 100 characters.")]
        [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "NationalCardNumber cannot be just whitespace.")]
        public string? NationalCardNumber { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? NationalCardFrontFile { get; set; }

        [StringLength(100, ErrorMessage = "CitizenshipNumber cannot exceed 100 characters.")]
        [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "CitizenshipNumber cannot be just whitespace.")]
        public string? CitizenshipNumber { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? CitizenshipFrontFile { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? CitizenshipBackFile { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? NationalCardBackFile { get; set; }
        [AllowedFileExtensions(".png", ".jpg", ".jpeg")]
        [MaxFileSizeInMB(5)]
        public IFormFile? PanCardBackFile { get; set; }
        [StringLength(100, ErrorMessage = "Emergency contact person name cannot exceed 100 characters.")]
        [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "Emergency contact person name cannot be just whitespace.")]
        public string? EmergencyContactPerson { get; set; }
        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? EmergencyContactNumber { get; set; }
    }
    public class BulkAddEmployeeRequestDto
    {
        [Required]
        [AllowedFileExtensions(".xls", ".xlsx")]
        public IFormFile ExcelFile { get; set; }
    }

    public class BulkAddEmployeeDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
        public string FullName { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [EnumDataType(typeof(BloodGroup), ErrorMessage = "Blood group doesn't exist.")]
        public BloodGroup? BloodGroup { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required]
        public string RoleId { get; set; }

        [RegularExpression(@"^(\+?\d{1,4}|\d{1,4})?\s?\d{7,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? EmergencyContactNumber { get; set; }

        [StringLength(100, ErrorMessage = "Emergency contact person name cannot exceed 100 characters.")]
        public string? EmergencyContactPerson { get; set; }
        [Required(ErrorMessage = "DepartmentId is required.")]
        public int DepartmentId { get; set; }
        public int? WorkshiftId { get; set; }

        [Required(ErrorMessage = "DesignationId is required.")]
        public int DesignationId { get; set; }

        [Required(ErrorMessage = "GenderId is required.")]
        public int GenderId { get; set; }
        [StringLength(100, ErrorMessage = "PanCardNumber cannot exceed 100 characters.")]

        public string? PanCardNumber { get; set; }
        [StringLength(100, ErrorMessage = "NationalCardNumber cannot exceed 100 characters.")]

        public string? NationalCardNumber { get; set; }

        [StringLength(100, ErrorMessage = "CitizenshipNumber cannot exceed 100 characters.")]
        public string? CitizenshipNumber { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Leave count must be greater than or equal to 0.")]
        public int? LeaveCount { get; set; } = 0;
        [Required(ErrorMessage = "Employee Type is required")]
        [EnumDataType(typeof(EmployeeType), ErrorMessage = "Employee Type doesn't exist.")]
        public EmployeeType? EmployeeType { get; set; }
        public string ClientUrl { get; set; }
        [StringLength(150, ErrorMessage = "BankName cannot exceed 150 characters.")]
        public string? BankName { get; set; }
        [StringLength(20, ErrorMessage = "BankAccountNumber cannot exceed 20 characters.")]
        public string? BankAccountNumber { get; set; }
        [StringLength(100, ErrorMessage = "BankBranch cannot exceed 100 characters.")]
        public string? BankBranch { get; set; }
        [StringLength(100, ErrorMessage = "BankAccountHolderName cannot exceed 100 characters.")]
        public string? BankAccountHolderName { get; set; }
        //[Required(ErrorMessage = "Supervisor is required.")]
        public int? SupervisorId { get; set; }
       
        [Required(ErrorMessage = "Review Date is required.")]
        public DateOnly ReviewDate { get; set; }

        [Required(ErrorMessage = "Joining Date is required.")]
        public DateOnly JoiningDate { get; set; }
        public string? JobDescription { get; set; }
        public bool? Overwrite { get; set; } = false;   
    }
    public class CreateApplicationUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
    public class SendWelcomeEmailDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ClientUrl { get; set; }
    }
}
