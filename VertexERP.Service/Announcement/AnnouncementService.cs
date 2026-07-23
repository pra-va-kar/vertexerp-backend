using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Transactions;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;

namespace VertexERP.Service.Announcement
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly IAnnouncementRepository _announcementRepository;
        private readonly IAwsService _awsService;
        private readonly IAnnouncementTagRepository _announcementTagRepository;
        private readonly ITagRepository _tagRepository;
        private readonly VertexERPDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly AwsConfiguration _awsConfiguration;

        public AnnouncementService(IAnnouncementRepository announcementRepository, IAwsService awsService, IAnnouncementTagRepository announcementTagRepository, ITagRepository tagRepository, IOptions<AwsConfiguration> options, VertexERPDbContext context)
        {
            _announcementRepository = announcementRepository;
            _awsService = awsService;
            _announcementTagRepository = announcementTagRepository;
            _tagRepository = tagRepository;
            _context = context;
            _awsConfiguration = options.Value;
        }

        public async Task<string> CreateOrEdit(AddEditAnnouncementDTO addEdit, string loggedInUserId)
        {
            var announcement = (await _announcementRepository.FindByCondition(x => x.Id == addEdit.Id)).FirstOrDefault();
            if (announcement == null)
            {
                if (addEdit.TagIds != null)
                {

                    var tags = await _tagRepository.GetTagsByIdsAsync(addEdit?.TagIds);
                    if (tags.Count == 0)
                    {
                        return ("Tag not available.");
                    }
                }
                var guid = Guid.NewGuid();
                var s3BucketFilePath = string.Empty;
                if (addEdit.OriginalFile != null)
                {
                    s3BucketFilePath = "Annoucements/" + addEdit.Title + "/" + guid.ToString() + "_" + Path.GetFileName(addEdit.OriginalFile.FileName);
                    await _awsService.UploadFileAsync(addEdit.OriginalFile, s3BucketFilePath);
                }
                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var newAnnouncement = new Domain.Entities.Announcement()
                    {
                        Title = addEdit.Title,
                        Description = addEdit.Description,
                        FileUrl = s3BucketFilePath,
                        FromDate = addEdit.FromDate,
                        ToDate = addEdit.ToDate,
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTimeOffset.Now
                    };
                    await _announcementRepository.Create(newAnnouncement);
                    await _announcementRepository.SaveChanges();
                    if (addEdit.TagIds != null)
                    {
                        var announcementTags = new List<AnnouncementTag>();
                        foreach (var tagId in addEdit.TagIds)
                        {
                            var announcementTag = new AnnouncementTag
                            {
                                AnnouncementId = newAnnouncement.Id,
                                TagId = tagId
                            };

                            announcementTags.Add(announcementTag);
                        }
                        try
                        {
                            await _announcementTagRepository.AddRange(announcementTags);
                            await _announcementTagRepository.SaveChanges();
                        }
                        catch (Exception ex)
                        {

                            throw;
                        }
                    }
                    scope.Complete();
                    return ($"{newAnnouncement.Title} annoucement has been created");
                }

            }
            else
            {
                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var announcementTags = await _announcementTagRepository.FindByCondition(x => x.AnnouncementId == announcement.Id);
                    _announcementTagRepository.DeleteRange(announcementTags);
                    await _announcementTagRepository.SaveChanges();
                    if (addEdit.TagIds != null)
                    {
                        var announcementTagsList = new List<AnnouncementTag>();
                        foreach (var tagId in addEdit.TagIds)
                        {
                            var announcementTag = new AnnouncementTag
                            {
                                AnnouncementId = announcement.Id,
                                TagId = tagId
                            };
                            announcementTagsList.Add(announcementTag);
                        }
                        await _announcementTagRepository.AddRange(announcementTagsList);
                        await _announcementTagRepository.SaveChanges();
                    }
                    var guid = Guid.NewGuid();
                    var s3BucketFilePath = string.Empty;
                    if (addEdit.OriginalFile != null)
                    {
                        s3BucketFilePath = "Annoucements/" + addEdit.Title + "/" + guid.ToString() + "_" + Path.GetFileName(addEdit.OriginalFile.FileName);
                        await _awsService.UploadFileAsync(addEdit.OriginalFile, s3BucketFilePath);
                        announcement.FileUrl = s3BucketFilePath;
                    }
                    else
                    {
                        announcement.FileUrl = announcement.FileUrl;
                    }
                    announcement.FromDate = addEdit.FromDate ?? announcement.FromDate;
                    announcement.ToDate = addEdit.ToDate ?? announcement.ToDate;
                    announcement.Title = addEdit.Title;
                    announcement.Description = addEdit.Description;
                    announcement.UpdatedBy = loggedInUserId;
                    announcement.UpdatedOn = DateTimeOffset.Now;
                    await _announcementRepository.Update(announcement);
                    await _announcementRepository.SaveChanges();
                    scope.Complete();
                    return ($"{announcement.Title} annoucement has been updated.");
                }
            }
        }

        public async Task<string> Delete(int Id)
        {
            var annoucement = (await _announcementRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault();
            if (annoucement == null)
            {
                return ("Annoucement Not Found");
            }
            annoucement.IsDeleted = true;
            await _announcementRepository.Update(annoucement);
            await _announcementRepository.SaveChanges();
            return ($"{annoucement.Title} announcement has been deleted.");
        }

        public async Task<PagedList<AnnouncementResponse>> FilterAnnouncement(BaseFilter filter)
        {
            int offset = (filter.PageNumber - 1) * filter.PageSize;
            var sql = @"
            SELECT 
                a.Id,
                a.Title,
                a.Description,
                a.FileUrl,
                a.FromDate,
                a.ToDate,
                STRING_AGG(t.Title, ',') AS Tags
            FROM 
                Announcements a
            LEFT JOIN 
                AnnouncementTags at ON a.Id = at.AnnouncementId
            LEFT JOIN 
                Tags t ON at.TagId = t.Id
            WHERE 
                a.IsDeleted = 0
                AND CAST(a.FromDate AS DATE) >= CAST(GETDATE() AS DATE)
                AND (@SearchTerm IS NULL OR LOWER(a.Title) LIKE '%' + LOWER(@SearchTerm) + '%')
            GROUP BY
                a.Id, a.Title, a.Description, a.FileUrl, a.FromDate, a.ToDate
            ORDER BY 
                a.Id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@SearchTerm", string.IsNullOrEmpty(filter.SearchTerm) ? (object)DBNull.Value : $"%{filter.SearchTerm}%"),
                new SqlParameter("@Offset", offset),
                new SqlParameter("@PageSize", filter.PageSize)
            };
            try
            {
                var announcements = await _context.Database
                        .SqlQueryRaw<AnnouncementResponse>(sql, parameters.ToArray())
                        .ToListAsync();
                foreach (var announcement in announcements)
                {
                    string fileUrl = announcement.FileUrl;
                    if (!string.IsNullOrWhiteSpace(fileUrl))
                    {
                        announcement.FileUrl = await _awsService.GetDocumentUrl(fileUrl);
                    }
                }
                var totalRecords = await _context.Announcements
                    .Where(a => a.IsDeleted == false)
                    .Where(a => string.IsNullOrWhiteSpace(filter.SearchTerm) || EF.Functions.Like(a.Title.ToLower(), $"%{filter.SearchTerm.ToLower()}%"))
                    .CountAsync();

                return new PagedList<AnnouncementResponse>(announcements, totalRecords, filter.PageNumber, filter.PageSize);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
        public async Task<AnnouncementResponse> GetById(int Id)
        {
            var announcement = (await _announcementRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault() ?? throw new Exception("Announcement not found.");
            var announcementTags = await _announcementTagRepository.FindByCondition(x => x.AnnouncementId == announcement.Id) ?? throw new Exception("Tag not found.");
            var announcementTagsList = announcementTags.ToList();
            var tagIds = announcementTags.Select(at => at.TagId).ToList();
            var tags = await _tagRepository.FindByCondition(t => tagIds.Contains(t.Id));
            var tagTitlesString = string.Join(",", tagIds.Select(tagId =>
            {
                var tag = tags.FirstOrDefault(t => t.Id == tagId)
                    ?? throw new Exception($"Tag with ID {tagId} not found.");
                return tag.Title;
            }));
            string signedUrl = null;
            if (!string.IsNullOrWhiteSpace(announcement.FileUrl))
            {
                signedUrl = await _awsService.GetDocumentUrl(announcement.FileUrl);
            }
            return new AnnouncementResponse
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Description = announcement.Description,
                Tags = tagTitlesString,
                FileUrl = signedUrl,
                FromDate = announcement.FromDate,
                ToDate = announcement.ToDate,
            };
        }
        public async Task<List<AnnouncementResponse>> GetActiveAnnouncements(DateOnly? fromDate )
        {
            fromDate ??= DateOnly.FromDateTime(DateTime.Now);
            var sql = @"
                    SELECT 
                        a.Id,
                        a.Title,
                        a.Description,
                        a.FileUrl,
                        a.FromDate,
                        a.ToDate,
                        STRING_AGG(t.Title, ',') AS Tags
                    FROM 
                        Announcements a
                    LEFT JOIN 
                        AnnouncementTags at ON a.Id = at.AnnouncementId
                    LEFT JOIN 
                        Tags t ON at.TagId = t.Id
                    WHERE 
                        a.IsDeleted = 0 
                        AND @FromDate BETWEEN CAST(a.FromDate AS DATE) AND CAST(a.ToDate AS DATE)
                     GROUP BY
                        a.Id, a.Title, a.Description, a.FileUrl, a.FromDate, a.ToDate
                    ORDER BY
                        a.Id DESC;";

            var announcements = await _context.Database
                       .SqlQueryRaw<AnnouncementResponse>(sql, new SqlParameter("@FromDate", fromDate))
                       .ToListAsync();

            foreach (var announcement in announcements)
            {
                string fileUrl = announcement.FileUrl;
                if (!string.IsNullOrWhiteSpace(fileUrl))
                {
                    announcement.FileUrl = await _awsService.GetDocumentUrl(fileUrl);
                }
            }

            return announcements;
        }


    }
}

