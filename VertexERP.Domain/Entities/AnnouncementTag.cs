using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class AnnouncementTag
    {
        public int AnnouncementId { get; set; }

        [ForeignKey(nameof(AnnouncementId))]
        public virtual Announcement Announcement { get; set; }
        public int TagId { get; set; }

        [ForeignKey(nameof(TagId))]
        public virtual Tag Tag { get; set; }
    }
}
