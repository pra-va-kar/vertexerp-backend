using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Response
{
  
        public class AssetRequestPagedList<T>
        {
            public List<T> Items { get; set; }
            public int TotalCount { get; set; }
            public int CurrentPage { get; set; }
            public int PageSize { get; set; }
            public int ApprovedCount { get; set; }
            public int RejectedCount { get; set; }
            public int PendingCount { get; set; }


        public AssetRequestPagedList(List<T> items, int totalCount, int currentPage, int pageSize, int approvedCount, int rejectedCount, int pendingCount)
            {
                Items = items;
                TotalCount = totalCount;
                CurrentPage = currentPage;
                PageSize = pageSize;
                ApprovedCount = approvedCount;
                RejectedCount = rejectedCount;
                PendingCount = pendingCount;
            }

            public static async Task<AssetRequestPagedList<T>> CreateAsync(
                IQueryable<T> source,
                int pageNumber,
                int pageSize,
                Func<IQueryable<T>, Task<int>> approvedCountFunc,
                Func<IQueryable<T>, Task<int>> rejectedCountFunc,
                Func<IQueryable<T>, Task<int>> pendingCountFunc
                )
            {
                var totalCount = await source.CountAsync();
                var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var approvedCount = await approvedCountFunc(source);
                var rejectedCount = await rejectedCountFunc(source);
                var pendingCount = await pendingCountFunc(source);

                return new AssetRequestPagedList<T>(items, totalCount, pageNumber, pageSize, approvedCount, rejectedCount,pendingCount);
            }
        }

}
