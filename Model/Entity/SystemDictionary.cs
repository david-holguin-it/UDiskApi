using System;
using System.Collections.Generic;

namespace UDiskApi.Model.Entity;

/// <summary>
/// 系统字典表;
/// </summary>
public partial class SystemDictionary
{
    /// <summary>
    /// Id;主键，自增
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 字典代码;唯一键，三位一级
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 字典值
    /// </summary>
    public string Value { get; set; } = null!;

    /// <summary>
    /// 扩展值;预留
    /// </summary>
    public string? Extend { get; set; }

    /// <summary>
    /// 国际化信息
    /// </summary>
    public string? International { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 是否删除;默认不删除
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// 顺序号;排序的顺序号，默认都一样
    /// </summary>
    public int? Sq { get; set; }

    /// <summary>
    /// 是否启用;默认启用
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 删除人;预留审计字段
    /// </summary>
    public long? DeletionUser { get; set; }

    /// <summary>
    /// 删除时间;预留审计字段
    /// </summary>
    public DateTime? DeletionDateTime { get; set; }

    /// <summary>
    /// 创建人;预留审计字段
    /// </summary>
    public long? CreationUser { get; set; }

    /// <summary>
    /// 创建时间;默认入库当前时间
    /// </summary>
    public DateTime? CreationDateTime { get; set; }

    /// <summary>
    /// 更新人;预留审计字段
    /// </summary>
    public long? LastModifyUser { get; set; }

    /// <summary>
    /// 更新时间;预留审计字段
    /// </summary>
    public DateTime? LastModifyDateTime { get; set; }
}
