using System;
using System.Collections.Generic;

namespace UDiskApi.Model.Entity;

public partial class Udisk
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public long Id { get; set; }

    public string? PlantArea { get; set; }

    /// <summary>
    /// U盘硬件ID
    /// </summary>
    public string? UdiskSerialNo { get; set; }

    /// <summary>
    /// U盘类型
    /// </summary>
    public string? Utype { get; set; }

    /// <summary>
    /// 注册日期
    /// </summary>
    public DateTime? RegisterDate { get; set; }

    /// <summary>
    /// 领取日期
    /// </summary>
    public DateTime? GetDate { get; set; }

    /// <summary>
    /// 保管人工号
    /// </summary>
    public string? KeepBadge { get; set; }

    /// <summary>
    /// 保管人姓名
    /// </summary>
    public string? KeepName { get; set; }

    /// <summary>
    /// 保管人部门
    /// </summary>
    public string? KeepDep { get; set; }

    /// <summary>
    /// 保管人电话
    /// </summary>
    public string? KeepTel { get; set; }

    /// <summary>
    /// U盘标签
    /// </summary>
    public string? Utag { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 状态名称
    /// </summary>
    public string? StatusName { get; set; }

    /// <summary>
    /// 数据状态
    /// </summary>
    public int? DataStatus { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? Cdt { get; set; }

    /// <summary>
    /// 注册PC
    /// </summary>
    public string? CreateMachine { get; set; }
}
