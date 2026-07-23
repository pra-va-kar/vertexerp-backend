using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class AssetCategory : EntityBase
    {
        public string Name { get; set; }
        public AssetType Type { get; set; }
    }
}
