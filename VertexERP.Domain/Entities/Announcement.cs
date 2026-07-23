using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class Announcement : EntityBase
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public string? FileUrl { get; set; }
        public DateTimeOffset? FromDate { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? ToDate { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}