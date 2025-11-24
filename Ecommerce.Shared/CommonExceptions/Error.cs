using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared.CommonExceptions
{
    public class Error
    {
        public string Description { get; set; }
        public string Code { get; set; }
        public ErrorType ErrorType { get;set; }
        private Error(string code,string description,  ErrorType errorType)
        {
            Code = code;
            Description = description;
            ErrorType = errorType;
        }
        public static Error Failure(string code, string description)
        {
            return new Error(code,description,  ErrorType.Failure);
        }
        public static Error NotFound(string code , string description)
        {
            return new Error(code,description,  ErrorType.NotFound);
        }
        public static Error Validation(string code, string description)
        {
            return new Error(code, description, ErrorType.Validation);
        }
        public static Error Unauthorized(string code, string description)
        {
            return new Error(code, description, ErrorType.Unauthorized);
        }
        public static Error Forbidden(string code, string description)
        {
            return new Error(code, description, ErrorType.Forbidden);
        }
        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string description = "the provided Credentials are invalid")
        {
            return new Error(code, description, ErrorType.InvalidCredentials);
        }

    }
}
