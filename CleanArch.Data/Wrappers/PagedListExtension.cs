using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Wrappers
{
    public static class PagedListExtension
    {
        public static async Task<PagedList<T>> ToPagedList<T>(this IQueryable<T> source,int pageNumber, int pageSize)
        {
            return await PagedList<T>.GetPagedListOf(source,pageNumber,pageSize);
        }
    }
}
