using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PowerFitess.BLL.Common
{
    public record Result(bool Succes , string? Error = null, ResultKind kind = ResultKind.ok)
    {
        public static Result ok() => new Result(true);
        public static Result Fail(string ErrorMessagge, ResultKind kind = ResultKind.Conflict) => new Result(false, ErrorMessagge);
        public static Result NotFound(string ErrorMessaage , ResultKind kind = ResultKind.NotFound) => new Result(false, ErrorMessaage);
        public static Result Validation(string ErrorMessagge, ResultKind kind = ResultKind.ValidationFailed) => new Result(false, ErrorMessagge);


    }
    public record Result<T>(bool Succes, T? Value , string ? Error = null, List<string>? Errors = null, ResultKind Kind = ResultKind.ok)
    {
        public static Result<T> ok(T Value) => new(true, Value);
        public static Result<T> ok(T Value, List<Result>? OK) => new (true, Value, null,null, ResultKind.ok); 
        public static Result<T> Fail ( T Value,string ErrorMessage , ResultKind kind = ResultKind.Conflict ) => new(false , Value ,ErrorMessage ,null, kind);
        public static Result<T> Fail(List<Result>? errors, ResultKind kind = ResultKind.Conflict) => new(false,default , null, null, kind);
        public static Result<T> NotFound(T Value,string? ErrorMessage, ResultKind kind = ResultKind.NotFound) => new(false, Value ,null,null, kind);
        public static Result<T> NotFound(T value, List<string> errors) => new(false, value, null,errors);
        public string? Message => !string.IsNullOrWhiteSpace(Error) ? Error : Errors is { Count: > 0 } ? string.Join(", ", Errors) : null;



                
    }
}
