using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Infrastructure.Models
{
    public class DbMessageModel<T>
    {
        public string? Errors { get; set; }
        public bool IsSuccess { get; set; }
        public T? Data {  get; set; }
        public DbMessageModel(bool isSuccess)
        {
            IsSuccess = isSuccess;
        }
    }
}
