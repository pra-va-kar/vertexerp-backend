using VertexERP.Common.Extension;
using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Asset
{
    public class AssetRequestCreateDto
    {
        public int Id { get; set; } = 0;
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(500, ErrorMessage = "Maximum length of Name is 500 characters.")]
        public string Name { get; set; }

        [MaxLength(1000, ErrorMessage = "Maximum length of Description is 1000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity cannot be zero or less than zero.")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "AssetType is Required.")]
        [EnumValue(typeof(AssetType), ErrorMessage = "Invalid Asset Type.")]
        public AssetType Type { get; set; }

        [Required(ErrorMessage = "UnitType is Required.")]
        [EnumValue(typeof(UnitType), ErrorMessage = "Invalid Unit Type.")]
        public UnitType UnitType { get; set; }
        public int? CategoryId { get; set; }
    }
    public class AssetDto : AssetRequestCreateDto
    {
        public decimal? Balance { get; set; } = 0;

        public decimal? NumberOfAssignedQuantity
        {
            get
            {
                if (Quantity > 0 && Balance > 0)
                {
                    decimal numberOfAssignedQuantity = (Quantity - (Balance ?? 0));
                    return numberOfAssignedQuantity;
                }
                return null;
            }
        }
    }
    public class AssetDetailDto : AssetDto
    {
        public string? UnitTypeName { get; set; }
        public string? TypeName { get; set; }

    }
}
