using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Assignment3
{
    public class RequestValidator
    {
       public enum statusCode
        {
            Ok=1,Created=2,
            Updated=3,
            BadRequest=4,
            NotFound = 5,
            Error = 6
        }

        public Dictionary<statusCode, string> StatusMessages { get; } = new(){
            {statusCode.Ok,"1 Ok"},
            {statusCode.BadRequest,"40"},
            {statusCode.Created,"1 Ok"},
            {statusCode.Error,"1 Ok"},
            {statusCode.Updated,"1 Ok"},
            {statusCode.NotFound,"1 Ok"},
        };

        public Response ValidateRequest(Request request)
        {
            if (request.Method == null)
            {
                return new Response { Status = "missing method", Body = "" };
            }
            
             if (request.Date.GetType() != typeof(long))
                {
                    return new Response { Status = "illegal date", Body = "" };

                }

             if (request.Date == null || request.Date == "")
            {

                return new Response { Status = "missing date", Body = "" };
            }
        
             if (request.Path == null || request.Path == "")
            {
                return new Response { Status = "missing path", Body = "" };
            }
            if (request.Method != null && (request.Method != "read" || request.Method != "post"))
            {
                return new Response { Status = "illegal method", Body = "" };
            }
           
           
            
            return new Response { Status = "", Body = "" };


        }
            
            
    }
}