using System;
using System.Collections.Generic;

namespace UDiskApi.Model.Entity;

public partial class UdiskScanRecord
{
    public long Id { get; set; }

    public string? PlantArea { get; set; }

    /// <summary>
    /// U盘硬件ID
    /// </summary>
    public string? UdiskSerialNo { get; set; }

    /// <summary>
    /// 扫描开始时间
    /// </summary>
    public DateTime? ScanStime { get; set; }

    /// <summary>
    /// 扫描结束时间
    /// </summary>
    public DateTime? ScanEtime { get; set; }

    /// <summary>
    /// 杀毒结果
    /// </summary>
    public string? ScanResult { get; set; }

    /// <summary>
    /// 杀毒详情
    /// </summary>
    public string? ScanDetail { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? Cdt { get; set; }

    /// <summary>
    /// 注册PC
    /// </summary>
    public string? CreateMachine { get; set; }
}
