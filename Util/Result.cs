namespace UDiskApi.Util
{

    /// <summary>
    /// 所有API的返回值结构（无附带数据）
    /// </summary>
    public class Result
    {
        /// <summary>
        /// 成功
        /// </summary>
        public const string STATUS_OK = "200";
        /// <summary>
        /// 无权限
        /// </summary>
        public const string STATUS_INTERNAL_FORBIDDEN = "403";
        /// <summary>
        /// 异常
        /// </summary>
        public const string STATUS_INTERNAL_ERROR = "999";
        /// <summary>
        /// 待确认
        /// </summary>
        public const string STATUS_INTERNAL_CONFIRME = "998";

        /// <summary>
        /// API调用结果，200--API调用成功，999--API调用失败，服务器内部发生了错误
        /// </summary>
        public string Status { get; set; } = null!;

        /// <summary>
        /// API调用失败时，返回对应错误信息
        /// </summary>
        public string Message { get; set; } = null!;

        /// <summary>
        /// 生成成功响应的快捷方式
        /// </summary>
        /// <returns></returns>
        public static Result Ok()
        {
            Result result = new()
            {
                Status = STATUS_OK
            };
            return result;
        }

        /// <summary>
        /// 生成成功响应的快捷方式（有附带数据）
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Result<T> Ok<T>(T data)
        {
            Result<T> result = new()
            {
                Data = data,
                Status = STATUS_OK
            };
            return result;
        }

        /// <summary>
        /// 生成成功响应的快捷方式（有附带数据）
        /// </summary>
        /// <param name="data"></param>
        /// <param name="additionalData"></param>
        /// <returns></returns>
        public static Result<T, U> Ok<T, U>(T data, U additionalData)
        {
            Result<T, U> result = new()
            {
                Data = data,
                Status = STATUS_OK,
                AdditionalData = additionalData
            };
            return result;
        }

        /// <summary>
        /// 生成失败响应的快捷方式
        /// </summary>
        /// <param name="error"></param>
        /// <returns></returns>
        public static Result Error(string error)
        {
            Result result = new()
            {
                Status = STATUS_INTERNAL_ERROR,
                Message = error
            };
            return result;
        }

        /// <summary>
        /// 生成失败响应的快捷方式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="error"></param>
        /// <returns></returns>
        public static Result<T> Error<T>(string error)
        {
            Result<T> result = new()
            {
                Status = STATUS_INTERNAL_ERROR,
                Message = error
            };
            return result;
        }

        /// <summary>
        /// 生成失败响应的快捷方式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="U"></typeparam>
        /// <param name="error"></param>
        /// <param name="errorData"></param>
        /// <returns></returns>
        public static Result<T, U> Error<T, U>(string error, U? errorData)
        {
            Result<T, U> result = new()
            {
                Status = STATUS_INTERNAL_ERROR,
                Message = error,
                AdditionalData = errorData
            };

            return result;
        }

        /// <summary>
        /// 生成確認框快捷方式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="warningStr"></param>
        /// <returns></returns>
        public static Result<T> Confirme<T>(string warningStr)
        {
            Result<T> result = new()
            {
                Status = STATUS_INTERNAL_CONFIRME,
                Message = warningStr
            };
            return result;
        }

        /// <summary>
        /// 生成確認框快捷方式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="U"></typeparam>
        /// <param name="warningStr"></param>
        /// <param name="warningData"></param>
        /// <returns></returns>
        public static Result<T, U> Confirme<T, U>(string warningStr, U? warningData)
        {
            Result<T, U> result = new()
            {
                Status = STATUS_INTERNAL_CONFIRME,
                Message = warningStr,
                AdditionalData = warningData,
            };
            return result;
        }
    }


    /// <summary>
    /// 所有API的返回值结构（有附带数据）
    /// </summary>
    /// <typeparam name="T">附带数据的类型</typeparam>
    public class Result<T> : Result
    {
        /// <summary>
        /// 附带的数据
        /// </summary>
        public T Data { get; set; }

    }

    /// <summary>
    /// 所有API的返回值结构（有附带数据）
    /// </summary>
    /// <typeparam name="T">附带数据的类型</typeparam>
    /// <typeparam name="U">错误需返回的对象</typeparam>
    public class Result<T, U> : Result<T>
    {
        /// <summary>
        /// 附带的数据
        /// </summary>
        public U? AdditionalData { get; set; }

    }

    /// <summary>
    /// 部分分页搜索API的返回值结构
    /// </summary>
    /// <typeparam name="T">分页数据的类型</typeparam>
    public class PageResult<T> : Result
    {
        /// <summary>
        /// 当前页数据
        /// </summary>
        public List<T> Data { get; set; }

        /// <summary>
        /// 数据总量
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 当前页号（从1开始）
        /// </summary>
        public int PageNo { get; set; }

        /// <summary>
        /// 每页数据量
        /// </summary>
        public int PageSize { get; set; }
    }

    /// <summary>
    /// 部分分页搜索API的返回值结构
    /// </summary>
    /// <typeparam name="T">分页数据的类型</typeparam>
    /// <typeparam name="U"></typeparam>
    public class PageResult<T, U> : Result
    {
        /// <summary>
        /// 当前页数据
        /// </summary>
        public List<T> Data { get; set; } = null!;

        /// <summary>
        /// 附加屬性
        /// </summary>
        public U? AdditionalData { get; set; }

        /// <summary>
        /// 数据总量
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 当前页号（从1开始）
        /// </summary>
        public int PageNo { get; set; }

        /// <summary>
        /// 每页数据量
        /// </summary>
        public int PageSize { get; set; }
    }

    /// <summary>
    /// 动态列页面搜索API的返回值结构
    /// </summary>
    /// <typeparam name="T">分页数据的类型</typeparam>
    public class DynamicPageResult<T> : PageResult<T>
    {
        /// <summary>
        /// 需要显示的列的定义（code是字段名，name是列的标题）
        /// </summary>
        public List<DynamicColumn> Columns { get; set; } = null!;
    }

    public class DynamicColumn
    {
        /// <summary>
        /// 字段
        /// </summary>
        public string Filed { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = null!;
    }
}
