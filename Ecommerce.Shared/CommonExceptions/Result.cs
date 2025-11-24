using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared.CommonExceptions
{
    public class Result
    {
        private readonly List<Error> _errors = [];
        public bool IsSuccess => _errors.Count == 0;
        public bool IsFaild => !IsSuccess;
        public IReadOnlyList<Error> Errors => _errors;
        // Success
        protected Result()
        {
        }
        //Faild with error
        protected Result(Error error)
        {
            _errors.Add(error);
        }
        //Faild with errors
        protected Result(List<Error> errors)
        {
            _errors.AddRange(errors);
        }
        // Factory Methods 
        public static Result Success() => new Result();
        public static Result FaildWithError(Error error) => new Result(error);
        public static Result FaildWithErrors(List<Error> errors) => new Result(errors);
            
        
    }
    public class Result<TValue> : Result
    {
        private TValue _value { get; }
        public TValue Value => IsSuccess ? _value : throw new InvalidOperationException("Cannot access the value of a failed result.");
        // Success with value
        protected Result(TValue value) : base()
        {
            _value = value;
        }
        // Faild with error
        protected Result(Error error) : base(error)
        {
        }
        // Faild with errors
        protected Result(List<Error> errors) : base(errors)
        {
        }
        // Factory Methods
        public static Result<TValue> Success(TValue value) => new Result<TValue>(value);
        public static new Result<TValue> FaildWithError(Error error) => new Result<TValue>(error);
        public static new Result<TValue> FaildWithErrors(List<Error> errors) => new Result<TValue>(errors);
        public static implicit operator Result<TValue>(TValue value) => Success(value);
        public static implicit operator Result<TValue>(Error error) => FaildWithError(error);
        public static implicit operator Result<TValue>(List<Error> errors) => FaildWithErrors(errors);
    }
}
