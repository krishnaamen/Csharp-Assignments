using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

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


            // Missing method
            if (request.Method == null || request.Method == "")
            {
                return new Response { Status = "missing method", Body = "" };
            }

            // Illegal method (allowed: read, create, update, echo)
            if (request.Method != "read" && request.Method != "create" && request.Method != "update" && request.Method != "echo")
            {
                return new Response { Status = "illegal method", Body = "" };
            }

            // Missing path
            if (request.Path == null || request.Path == "")
            {
                return new Response { Status = "missing path", Body = "" };
            }

            // Missing date
            if (request.Date == null || request.Date == "")
            {
                return new Response { Status = "missing date", Body = "" };
            }

            // Illegal date (must be a number / unix timestamp)
            if (!long.TryParse(request.Date, out _))
            {
                return new Response { Status = "illegal date", Body = "" };
            }

            // Missing body (for create/update/echo)
            if ((request.Method == "create" || request.Method == "update" || request.Method == "echo") &&
                (request.Body == null || request.Body == ""))
            {
                return new Response { Status = "missing body", Body = "" };
            }

            // Illegal body (if not JSON for create/update)
            if ((request.Method == "create" || request.Method == "update") &&
                request.Body != null && request.Body != "")
            {
                try
                {
                    JsonDocument.Parse(request.Body);
                }
                catch
                {
                    return new Response { Status = "illegal body", Body = "" };
                }
            }
            
           
           
            
            return new Response { Status = "1 Ok", Body = "" };


        }
            
            
    }
}