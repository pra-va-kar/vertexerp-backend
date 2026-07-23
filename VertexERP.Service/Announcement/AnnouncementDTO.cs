using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using VertexERP.Common.Extension;

namespace VertexERP.Service.Announcement
{
    public class AddEditAnnouncementDTO
    {
        public int? Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public List<int>? TagIds { get; set; }
        [FileExtensionValidation]
        [MaxFileSizeInMB(5)]
        public IFormFile? OriginalFile { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }
    }
    public class AnnouncementResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public string? Tags { get; set; }
        public string? FileUrl { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }

        public string Status
        {
            get
            {
                if (ToDate.HasValue && ToDate.Value.Date >= DateTimeOffset.Now.Date)
                {
                    return "Active";
                }
                else
                {
                    return "Archived";
                }
            }
        }
    }
}
