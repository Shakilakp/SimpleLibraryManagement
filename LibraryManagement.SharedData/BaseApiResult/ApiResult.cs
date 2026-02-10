using LibraryManagement.SharedData.Enumerations;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace LibraryManagement.SharedData.BaseApiResult
{
    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public ApiResultStatusCode StatusCode { get; set; }
        public string? ErrorCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Message { get; set; } = new List<string>();

        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, string errorCode = null, List<string> messages = null)
        {
            IsSuccess = isSuccess;
            this.StatusCode = statusCode;
            ErrorCode = errorCode;
            Message = messages;
        }
        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, List<string> messages = null)
        {
            IsSuccess = isSuccess;
            this.StatusCode = statusCode;
            Message = messages;
        }
        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode)
        {
            IsSuccess = isSuccess;
            this.StatusCode = statusCode;
        }
        public ApiResult()
        {
            IsSuccess = true;
            StatusCode = ApiResultStatusCode.Success;
        }

        #region Implicit Operators
        public static implicit operator ApiResult(OkResult result)
        {
            return new ApiResult(true, ApiResultStatusCode.Success);
        }

        public static implicit operator ApiResult(BadRequestResult result)
        {
            return new ApiResult(false, ApiResultStatusCode.BadRequest);
        }

        public static implicit operator ApiResult(BadRequestObjectResult result)
        {
            List<string> messages = new()
            {
                result.Value.ToString()
            };
            if (result.Value is SerializableError errors)
            {
                messages = errors.SelectMany(p => (string[])p.Value).Distinct().ToList();
            }
            return new ApiResult(false, ApiResultStatusCode.BadRequest, messages);
        }

        public static implicit operator ApiResult(ContentResult result)
        {
            return new ApiResult(true, ApiResultStatusCode.Success, new List<string> { result.Content });
        }

        public static implicit operator ApiResult(NotFoundResult result)
        {
            return new ApiResult(false, ApiResultStatusCode.NotFound);
        }
        #endregion
    }

    public class ApiResult<TData> : ApiResult
        where TData : class
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public TData Data { get; set; }

        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, string errorCode, TData data, List<string> messages = null)
            : base(isSuccess, statusCode, errorCode, messages)
        {
            Data = data;
        }
        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, TData data, List<string> messages = null)
            : base(isSuccess, statusCode, messages)
        {
            Data = data;
        }
        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, TData data)
            : base(isSuccess, statusCode)
        {
            Data = data;
        }
        public ApiResult()
        {
            IsSuccess = true;
            StatusCode = ApiResultStatusCode.Success;
        }

        #region Implicit Operators
        public static implicit operator ApiResult<TData>(TData data)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, data);
        }

        public static implicit operator ApiResult<TData>(OkResult result)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, null);
        }

        public static implicit operator ApiResult<TData>(OkObjectResult result)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, (TData)result.Value);
        }

        public static implicit operator ApiResult<TData>(BadRequestResult result)
        {
            return new ApiResult<TData>(false, ApiResultStatusCode.BadRequest, null);
        }

        public static implicit operator ApiResult<TData>(BadRequestObjectResult result)
        {
            List<string> messages = new List<string>()
            {
                result.Value.ToString()
            };
            if (result.Value is SerializableError errors)
            {
                messages = errors.SelectMany(p => (string[])p.Value).Distinct().ToList();
            }
            return new ApiResult<TData>(false, ApiResultStatusCode.BadRequest, null, messages);
        }

        public static implicit operator ApiResult<TData>(ContentResult result)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, null, new List<string> { result.Content });
        }

        public static implicit operator ApiResult<TData>(NotFoundResult result)
        {
            return new ApiResult<TData>(false, ApiResultStatusCode.NotFound, null);
        }

        public static implicit operator ApiResult<TData>(NotFoundObjectResult result)
        {
            return new ApiResult<TData>(false, ApiResultStatusCode.NotFound, (TData)result.Value);
        }
        #endregion
    }
}
