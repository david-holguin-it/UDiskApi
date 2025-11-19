using System;
using System.Collections.Generic;

namespace UDiskApi.Model.Entity;

public partial class UdiskInoutRecord
{
    public long Id { get; set; }

    public string? PlantArea { get; set; }

    /// <summary>
    /// U盘硬件ID
    /// </summary>
    public string? UdiskSerialNo { get; set; }

    /// <summary>
    /// 操作类型：1 出库 0 返仓 
    /// </summary>
    public string? OpType { get; set; }

    /// <summary>
    /// 原保管人工号
    /// </summary>
    public string? OldKeepBadge { get; set; }

    /// <summary>
    /// 原保管人姓名
    /// </summary>
    public string? OldKeepName { get; set; }

    /// <summary>
    /// 原保管人部门
    /// </summary>
    public string? OldKeepDep { get; set; }

    /// <summary>
    /// 原保管人电话
    /// </summary>
    public string? OldKeepTel { get; set; }

    /// <summary>
    /// 原状态
    /// </summary>
    public string? OldStatus { get; set; }

    /// <summary>
    /// 原状态名称
    /// </summary>
    public string? OldStatusName { get; set; }

    /// <summary>
    /// 新保管人工号
    /// </summary>
    public string? NewKeepBadge { get; set; }

    /// <summary>
    /// 新保管人姓名
    /// </summary>
    public string? NewKeepName { get; set; }

    /// <summary>
    /// 新保管人部门
    /// </summary>
    public string? NewKeepDep { get; set; }

    /// <summary>
    /// 新保管人电话
    /// </summary>
    public string? NewKeepTel { get; set; }

    /// <summary>
    /// 新状态
    /// </summary>
    public string? NewStatus { get; set; }

    /// <summary>
    /// 新状态名称
    /// </summary>
    public string? NewStatusName { get; set; }

    /// <summary>
    /// 操作PC
    /// </summary>
    public string? CreateMachine { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? Cdt { get; set; }
}
