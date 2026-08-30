using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Data.Routing
{
    public static class Router
    {
        const string root = "api";

        public static class Version1
        {
            const string version = "v1";
            const string v1Rule = "/"+root+"/"+version;
            
            public static class Student
            {
                const string controller = "student";
                const string stdRule = "/" + v1Rule + "/" + controller;

                #region Endpoints
                public const string GetAll = stdRule+"/"+"getall";
                public const string GetById = stdRule+"/"+"getbyId"+"/"+"{id}";
                public const string CreateStudent = stdRule+"/"+"create";
                public const string EditStudent = stdRule+"/"+"edit";
                public const string DeleteStudent = stdRule+"/"+"delete/{id}";
                public const string Paged = stdRule+"/"+"paged";

                #endregion
            }
            public static class  Department
            {
                const string controller = "department";
                const string deptRule = "/" + v1Rule + "/" + controller;
                #region Endpoints
                public const string GetById = deptRule + "/" + "getbyid/{id}";
                #endregion
            }
        }

    }
}
