using VertexERP.Service.Category;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Vender
{
    public class VenderDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage ="Name is required.")]
        [MaxLength(500, ErrorMessage = "Name must be maximum 500 character long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain alphabetic characters and spaces.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [MaxLength(200, ErrorMessage = "Email must be maximum 200 character long.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Contact Person is required.")]
        [MaxLength(200, ErrorMessage = "Contact person must be maximum 200 character long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain alphabetic characters and spaces.")]
        public string? ContactPerson { get; set; }

        [Required(ErrorMessage = "Contact Person Number is required.")]
        [MaxLength(20, ErrorMessage = "Contact Person Number must be maximum 20 character long.")]
        [RegularExpression(@"^\+?[1-9]\d{1,14}$", ErrorMessage = "Invalid contact person number format.")]
        public string? ContactPersonNumber { get; set; }

        [Required(ErrorMessage = "Contact Person Email is required.")]
        [MaxLength(500, ErrorMessage = "Contact Person Email must be maximum 500 character long.")]
        public string? ContactPersonEmail { get; set; }

        [Required(ErrorMessage = "Contact Person Address is required.")]
        [MaxLength(500, ErrorMessage = "Address must be maximum 500 character long.")]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Select a category for vender.")]
        public List<int> Categories { get; set; }
        public int? CountryCode { get; set; }
        public string? AlternateContactNumber { get; set; }
    }
    public class VenderResponseDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(500, ErrorMessage = "Name must be maximum 500 character long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain alphabetic characters and spaces.")]
        public string Name { get; set; }

        [MaxLength(200, ErrorMessage = "Email must be maximum 200 character long.")]
        public string Email { get; set; }


        [MaxLength(200, ErrorMessage = "Contact person must be maximum 200 character long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain alphabetic characters and spaces.")]
        public string? ContactPerson { get; set; }


        [MaxLength(20, ErrorMessage = "Contact Person Number must be maximum 20 character long.")]
        [RegularExpression(@"^\+?[1-9]\d{1,14}$", ErrorMessage = "Invalid contact person number format.")]
        public string? ContactPersonNumber { get; set; }


        [MaxLength(500, ErrorMessage = "Contact Person Email must be maximum 500 character long.")]
        public string? ContactPersonEmail { get; set; }


        [MaxLength(500, ErrorMessage = "Address must be maximum 500 character long.")]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Select a category for vender.")]
        public List<CategoryDto> Categories { get; set; }
        public int? CountryCode { get; set; }
        public string? AlternateContactNumber { get; set; }
        public string? CountryDialCode { get; set; }
    }
}
