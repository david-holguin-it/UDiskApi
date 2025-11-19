using System;
using System.Collections.Generic;

namespace UDiskApi.Model.Entity;

/// <summary>
/// 系统日志表;
/// </summary>
public partial class SystemLog
{
    /// <summary>
    /// Id;主键，自增
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// TraceId
    /// </summary>
    public string? TraceId { get; set; }

    /// <summary>
    /// 请求的方法
    /// </summary>
    public string? Action { get; set; }

    /// <summary>
    /// 操作用戶
    /// </summary>
    public string? Badge { get; set; }

    /// <summary>
    /// 请求状态
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// 堆栈信息
    /// </summary>
    public string? StackTrace { get; set; }

    /// <summary>
    /// 记录时间
    /// </summary>
    public DateTime? LogDate { get; set; }

    /// <summary>
    /// 请求时间
    /// </summary>
    public DateTime? RequestDateTime { get; set; }

    /// <summary>
    /// 创建人;预留审计字段
    /// </summary>
    public string? CreationUser { get; set; }

    /// <summary>
    /// 创建时间;默认入库当前时间
    /// </summary>
    public DateTime? CreationDateTime { get; set; }

    /// <summary>
    /// 耗时（毫秒）
    /// </summary>
    public long? ElapsedMilliseconds { get; set; }

    /// <summary>
    /// 请求方法
    /// </summary>
    public string? Method { get; set; }

    /// <summary>
    /// 请求参数
    /// </summary>
    public string? RequestParam { get; set; }

    /// <summary>
    /// 返回信息
    /// </summary>
    public string? ResponseText { get; set; }
}
