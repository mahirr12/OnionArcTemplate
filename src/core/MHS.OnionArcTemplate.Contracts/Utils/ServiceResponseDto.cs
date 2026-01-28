using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Contracts.Utils
{
    public class ServiceResponseDto<T>
    {
        public T Result { get; set; }


        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<string> Errors { get; set; }

        [JsonIgnore]
        public int StatusCode { get; set; }

        [JsonIgnore]
        public bool IsSuccess => StatusCode >= 200 && StatusCode < 300;
        [JsonIgnore]
        public bool IsFailure => !IsSuccess;

        public static ServiceResponseDto<T> Success(T data, int statusCode = 200)
        {
            return new ServiceResponseDto<T>
            {
                Result = data,
                StatusCode = statusCode,
                Errors = null
            };
        }

        public static ServiceResponseDto<T> Success(int statusCode = 204)
        {
            return new ServiceResponseDto<T>
            {
                Result = default,
                StatusCode = statusCode,
                Errors = null
            };
        }

        public static ServiceResponseDto<T> Fail(int statusCode, List<string> errors)
        {
            return new ServiceResponseDto<T>
            {
                Result = default,
                StatusCode = statusCode,
                Errors = errors
            };
        }

        public static ServiceResponseDto<T> Fail(int statusCode, string error)
        {
            return new ServiceResponseDto<T>
            {
                Result = default,
                StatusCode = statusCode,
                Errors = new List<string> { error }
            };
        }
    }


}
