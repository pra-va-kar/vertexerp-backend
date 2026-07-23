using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class NotificationRepository : RepositoryBase<Notifications>, INotificationRepository
    {
        private readonly VertexERPDbContext _vertexDbContext;
        public NotificationRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
            _vertexDbContext = repositoryContext;
        }
        public async Task BulkSave(List<Notifications> list)
        {
            await _vertexDbContext.Notifications.AddRangeAsync(list);
        }
        public async Task<NotificationDetailResponseDto> GetNotificationsAsync(
            string userId,
            int pageSize = 10,
            int pageCount = 1)
        {
            try
            {


                int offset = (pageCount - 1) * pageSize;

                var sqlQuery = @"
                    SELECT 
                        ISNULL(n.[Id], 0) as Id,
                        ISNULL(u.[Id], '') as UserId,
                        ISNULL(u.[FullName], '') as FullName,
                        ISNULL(n.[Message], '') as Message,
                        ISNULL(n.[NotificationType], '') as NotificationType,
                        ISNULL(n.[IsActive], 0) as IsActive,
                        ISNULL(n.[IsSeen], 0) as IsSeen,
                        ISNULL(n.[Title], '') as Title,
                        ISNULL(n.[RedirectionUrl], '') as RedirectionUrl,
                        ISNULL(n.[Source], '') as Source,
                        ISNULL(n.[SourceId], 0) as SourceId,
                        ISNULL(n.[CreatedOn], GETDATE()) as CreatedOn
                    FROM 
                        [AspNetUsers] u
                    INNER JOIN 
                        [Notifications] n ON u.[Id] = n.[UserId]
                    WHERE u.[Id] = @userId
                    ORDER BY 
                        n.[CreatedOn] DESC
                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
                ";


                var parameters = new List<SqlParameter>
            {
                new SqlParameter("@offset", offset),
                new SqlParameter("@pageSize", pageSize),
                new SqlParameter("@userId", userId)

            };

                var notifications = await _vertexDbContext.Database
                    .SqlQueryRaw<NotificationResponse>(sqlQuery, parameters.ToArray())
                    .ToListAsync();

                var countQuery = @"
                    SELECT COUNT(*) AS TotalCount
                    FROM [Notifications] n
                    INNER JOIN [AspNetUsers] u ON u.[Id] = n.[UserId]
                    WHERE u.[Id] = @userId
                ";
                var activeCountQuery = @"
                    SELECT COUNT(*) AS TotalCount
                    FROM [Notifications] n
                    INNER JOIN [AspNetUsers] u ON u.[Id] = n.[UserId]
                    WHERE u.[Id] = @userId AND n.[IsActive] = 1
                ";

                var countParameters = new List<SqlParameter>
            {
                new SqlParameter("@offset", offset),
                new SqlParameter("@pageSize", pageSize),
                new SqlParameter("@userId", userId)

            };
                var totalCountActive = await _vertexDbContext.Database
                    .SqlQueryRaw<CountResult>(activeCountQuery, countParameters.ToArray())
                    .FirstOrDefaultAsync();
                var totalCount = await _vertexDbContext.Database
                    .SqlQueryRaw<CountResult>(countQuery, countParameters.ToArray())
                    .FirstOrDefaultAsync();
                return new NotificationDetailResponseDto()
                {
                    Notifications = notifications,
                    TotalCount = totalCount?.TotalCount ?? 0,
                    TotalActiveCount = totalCountActive?.TotalCount ?? 0
                };
            }
            catch(Exception ex)
            {
                Console.Write(ex.Message);
                throw ex;
            }
        }

    }
}
