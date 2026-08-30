using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace CleanArch.Core.Bases
{
    public class Response<T>
    {
        public Response(HttpStatusCode statusCode = HttpStatusCode.OK, bool isSuccess = false, T? data = default, string? message = null, List<string>? errors = null)
        {
            StatusCode = statusCode;
            IsSuccess = isSuccess;
            Data = data;
            Message = message;
            Errors = errors;
        }

        public HttpStatusCode StatusCode { get; }
        public bool IsSuccess { get; }
        public T? Data { get; }
        public string? Message { get; }
        public List<string>? Errors { get; }

    }
}
