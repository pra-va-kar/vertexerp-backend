using System.Text.Json.Serialization;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.AssetCategory
{
    public class AssetCategoryDTO
    {
        //public int? Id { get; set; }
        public required string Name { get; set; }
        public required AssetType Type { get; set; }
    }
    public class AssetCategoryResponseDTO
    {
        public int? Id { get; set; }
        public required string Name { get; set; }
        public required AssetType Type { get; set; }
    }
    public class AssetCategoryDropDownDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class TypeWiseAssetCategoryDTO
    {
        public string AssetType { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<AssetsUnderCategoriesDTO>? Categories { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<AssetDTO> Assets { get; set; }
    }
    public class AssetsUnderCategoriesDTO
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string CategoryName { get; set; }
        public List<AssetDTO> Assets { get; set; }
    }
    public class AssetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AssetType Type { get; set; }
        public UnitType UnitType { get; set; }
        public string UnitTypeName { get; set; }
        public int? CategoryId { get; set; }
        public int Total { get; set; }
        public int Available { get; set; }
        public string? Description { get; set; }
    }
}
