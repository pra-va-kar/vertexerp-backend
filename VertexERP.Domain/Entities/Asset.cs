using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class Asset : EntityBase
    {
        [Required]
        [StringLength(500)]
        public string Name { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        public decimal? UnitPrice { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public AssetType Type { get; set; }

        [ForeignKey(nameof(AssetCategory))]
        public int? CategoryId { get; set; }


        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(500)]
        public string? SerialNumber { get; set; }

        public DateOnly? PurchaseDate { get; set; }

        public DateOnly? WarrentyExpiryDate { get; set; }

        [StringLength(200)]
        public string? DepreciationMethod { get; set; }

        public DateOnly? DepreciationStartDate { get; set; }

        [StringLength(200)]
        public string? MaintenanceSchedule { get; set; }

        public bool IsDeleted { get; set; } = false;

        [StringLength(500)]
        public string? Supplier { get; set; }


        [StringLength(200)]
        public string? SupplierContactPerson { get; set; }


        [StringLength(20)]
        public string? SupplierContactPersonNumber { get; set; }


        [StringLength(500)]
        public string? SupplierEmail { get; set; }


        [StringLength(500)]
        public string? SupplierAddress { get; set; } 

        public UnitType UnitType { get; set; }
        public int? CountryCode { get; set; }
        public string? AlternateContactNumber { get; set; }
        public virtual AssetCategory AssetCategory { get; set; }
    }
}
