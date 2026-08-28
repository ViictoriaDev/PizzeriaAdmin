using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Common.Results
{
    public class Result
    {
        private Result(Error? error, bool isSuccess)
        {
            Error = error;
            IsSuccess = isSuccess;
        }

        public Error? Error { get; }
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        public static Result Success()
        {
            return new Result(null, true);
        }

        public static Result Failure(Error error)
        {
            return new Result(error, false);
        }

        public static implicit operator Result(Error error)
        {
            return Failure(error);
        }
    }
}
