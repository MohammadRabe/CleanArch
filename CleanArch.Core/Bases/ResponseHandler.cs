using CleanArch.Data.Localization;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace CleanArch.Core.Bases
{
    public class ResponseHandler
    {
        protected readonly IStringLocalizer<SharedResource> _localizer;

        public ResponseHandler(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }

        public Response<T> Success<T>(T? data)
        {
            return new Response<T>(HttpStatusCode.OK, true, data, _localizer[SharedResourcesKeys.Success], null);
        }
        public Response<T> Created<T>(T? data)
        {
            return new Response<T>(HttpStatusCode.Created, true, data, "successful", null);
        }
        public Response<T> BadRequest<T>(T? data)     
        {
            return new Response<T>(HttpStatusCode.BadRequest, false, data, "unsuccessful", null);
        }
        public Response<T> NotFound<T>(T? data,List<string> errors)
        {
            return new Response<T>(HttpStatusCode.NotFound, false, data, "not found", errors);
        }
        public Response<T> InternalServerError<T>(T? data)
        {
            return new Response<T>(HttpStatusCode.InternalServerError, false, data, "internal server error", null);
        }
        public Response<T> Unauthorized<T>(T? data)
        {
            return new Response<T>(HttpStatusCode.Unauthorized, false, data, "unauthorized", null);
        }
        public Response<T> NoContent<T>(List<string> errors)
        {
            return new Response<T>(HttpStatusCode.NoContent, true,default, "no content", errors);
        }
        public Response<T> UnprocessableEntity<T>(List<string>? errors)
        {
            return new Response<T>(HttpStatusCode.UnprocessableEntity, false, default, "unprocessable entity", errors);
        }
        public Response<T> Deleted<T>(T? data, string? message=null)
        {
            return new Response<T>(HttpStatusCode.Created, true, data, message??"entity deleted",null);
        }
    }
}
