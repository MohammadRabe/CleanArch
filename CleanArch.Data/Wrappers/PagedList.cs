using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Wrappers
{
    public class PagedList<T>
    {
        public PagedList(int totalCount, List<T>? data, int pageNumber, int pageSize)
        {
            TotalCount = totalCount;
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public object? Meta {get;set;}
        public bool HasNext => PageNumber < TotalCount;
        public bool HasPrev => PageNumber > 1;
        public List<T>? Data { get; set; }

        public static async Task<PagedList<T>> GetPagedListOf(IQueryable<T> query, int pageNumber, int pageSize)
        {
            int total = await query.CountAsync();
            List<T> items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new(total,items,pageNumber,pageSize);
        }

    }
}
