using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UDiskApi.Model.Entity;

public partial class UDiskManageContext : DbContext
{
    public UDiskManageContext(DbContextOptions<UDiskManageContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SystemDictionary> SystemDictionaries { get; set; }

    public virtual DbSet<SystemLog> SystemLogs { get; set; }

    public virtual DbSet<Udisk> Udisks { get; set; }

    public virtual DbSet<UdiskInoutRecord> UdiskInoutRecords { get; set; }

    public virtual DbSet<UdiskScanRecord> UdiskScanRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemDictionary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SystemDi__3214EC07EF4ED92C");

            entity.ToTable("SystemDictionary", tb => tb.HasComment("系统字典表;"));

            entity.Property(e => e.Id).HasComment("Id;主键，自增");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasComment("字典代码;唯一键，三位一级");
            entity.Property(e => e.CreationDateTime)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间;默认入库当前时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreationUser).HasComment("创建人;预留审计字段");
            entity.Property(e => e.DeletionDateTime)
                .HasComment("删除时间;预留审计字段")
                .HasColumnType("datetime");
            entity.Property(e => e.DeletionUser).HasComment("删除人;预留审计字段");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasComment("描述");
            entity.Property(e => e.Extend)
                .HasMaxLength(2000)
                .HasComment("扩展值;预留");
            entity.Property(e => e.International)
                .HasMaxLength(1000)
                .HasComment("国际化信息");
            entity.Property(e => e.IsDeleted).HasComment("是否删除;默认不删除");
            entity.Property(e => e.IsEnabled)
                .HasDefaultValue(true)
                .HasComment("是否启用;默认启用");
            entity.Property(e => e.LastModifyDateTime)
                .HasComment("更新时间;预留审计字段")
                .HasColumnType("datetime");
            entity.Property(e => e.LastModifyUser).HasComment("更新人;预留审计字段");
            entity.Property(e => e.Sq)
                .HasDefaultValue(1)
                .HasComment("顺序号;排序的顺序号，默认都一样");
            entity.Property(e => e.Value)
                .HasMaxLength(255)
                .HasComment("字典值");
        });

        modelBuilder.Entity<SystemLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SystemLo__3214EC0721E42BC3");

            entity.ToTable("SystemLog", tb => tb.HasComment("系统日志表;"));

            entity.Property(e => e.Id).HasComment("Id;主键，自增");
            entity.Property(e => e.Action)
                .HasMaxLength(255)
                .HasComment("请求的方法");
            entity.Property(e => e.Badge)
                .HasMaxLength(255)
                .HasComment("操作用戶");
            entity.Property(e => e.CreationDateTime)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间;默认入库当前时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreationUser)
                .HasMaxLength(255)
                .HasComment("创建人;预留审计字段");
            entity.Property(e => e.ElapsedMilliseconds).HasComment("耗时（毫秒）");
            entity.Property(e => e.LogDate)
                .HasComment("记录时间")
                .HasColumnType("datetime");
            entity.Property(e => e.Message)
                .HasComment("错误信息")
                .HasColumnType("text");
            entity.Property(e => e.Method)
                .HasMaxLength(255)
                .HasComment("请求方法");
            entity.Property(e => e.RequestDateTime)
                .HasComment("请求时间")
                .HasColumnType("datetime");
            entity.Property(e => e.RequestParam)
                .HasComment("请求参数")
                .HasColumnType("text");
            entity.Property(e => e.ResponseText)
                .HasComment("返回信息")
                .HasColumnType("text");
            entity.Property(e => e.StackTrace)
                .HasComment("堆栈信息")
                .HasColumnType("text");
            entity.Property(e => e.Status)
                .HasMaxLength(255)
                .HasComment("请求状态");
            entity.Property(e => e.TraceId)
                .HasMaxLength(255)
                .HasComment("TraceId");
        });

        modelBuilder.Entity<Udisk>(entity =>
        {
            entity.ToTable("UDisk");

            entity.Property(e => e.Id).HasComment("主键ID");
            entity.Property(e => e.Cdt)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateMachine)
                .HasMaxLength(500)
                .HasComment("注册PC");
            entity.Property(e => e.DataStatus).HasComment("数据状态");
            entity.Property(e => e.GetDate)
                .HasComment("领取日期")
                .HasColumnType("datetime");
            entity.Property(e => e.KeepBadge)
                .HasMaxLength(50)
                .HasComment("保管人工号");
            entity.Property(e => e.KeepDep)
                .HasMaxLength(150)
                .HasComment("保管人部门");
            entity.Property(e => e.KeepName)
                .HasMaxLength(150)
                .HasComment("保管人姓名");
            entity.Property(e => e.KeepTel)
                .HasMaxLength(50)
                .HasComment("保管人电话");
            entity.Property(e => e.PlantArea).HasMaxLength(50);
            entity.Property(e => e.RegisterDate)
                .HasComment("注册日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasComment("状态");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasComment("状态名称");
            entity.Property(e => e.UdiskSerialNo)
                .HasMaxLength(100)
                .HasComment("U盘硬件ID")
                .HasColumnName("UDiskSerialNo");
            entity.Property(e => e.Utag)
                .HasMaxLength(100)
                .HasComment("U盘标签")
                .HasColumnName("UTag");
            entity.Property(e => e.Utype)
                .HasMaxLength(50)
                .HasComment("U盘类型")
                .HasColumnName("UType");
        });

        modelBuilder.Entity<UdiskInoutRecord>(entity =>
        {
            entity.ToTable("UDiskInoutRecord");

            entity.Property(e => e.Cdt)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateMachine)
                .HasMaxLength(50)
                .HasComment("操作PC");
            entity.Property(e => e.NewKeepBadge)
                .HasMaxLength(50)
                .HasComment("新保管人工号");
            entity.Property(e => e.NewKeepDep)
                .HasMaxLength(150)
                .HasComment("新保管人部门");
            entity.Property(e => e.NewKeepName)
                .HasMaxLength(150)
                .HasComment("新保管人姓名");
            entity.Property(e => e.NewKeepTel)
                .HasMaxLength(50)
                .HasComment("新保管人电话");
            entity.Property(e => e.NewStatus)
                .HasMaxLength(50)
                .HasComment("新状态");
            entity.Property(e => e.NewStatusName)
                .HasMaxLength(50)
                .HasComment("新状态名称");
            entity.Property(e => e.OldKeepBadge)
                .HasMaxLength(50)
                .HasComment("原保管人工号");
            entity.Property(e => e.OldKeepDep)
                .HasMaxLength(150)
                .HasComment("原保管人部门");
            entity.Property(e => e.OldKeepName)
                .HasMaxLength(150)
                .HasComment("原保管人姓名");
            entity.Property(e => e.OldKeepTel)
                .HasMaxLength(50)
                .HasComment("原保管人电话");
            entity.Property(e => e.OldStatus)
                .HasMaxLength(50)
                .HasComment("原状态");
            entity.Property(e => e.OldStatusName)
                .HasMaxLength(50)
                .HasComment("原状态名称");
            entity.Property(e => e.OpType)
                .HasMaxLength(50)
                .HasComment("操作类型：1 出库 0 返仓 ");
            entity.Property(e => e.PlantArea).HasMaxLength(50);
            entity.Property(e => e.UdiskSerialNo)
                .HasMaxLength(100)
                .HasComment("U盘硬件ID")
                .HasColumnName("UDiskSerialNo");
        });

        modelBuilder.Entity<UdiskScanRecord>(entity =>
        {
            entity.ToTable("UDiskScanRecord");

            entity.Property(e => e.Cdt)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateMachine)
                .HasMaxLength(500)
                .HasComment("注册PC");
            entity.Property(e => e.PlantArea).HasMaxLength(50);
            entity.Property(e => e.ScanDetail)
                .HasComment("杀毒详情")
                .HasColumnType("ntext");
            entity.Property(e => e.ScanEtime)
                .HasComment("扫描结束时间")
                .HasColumnType("datetime")
                .HasColumnName("ScanETime");
            entity.Property(e => e.ScanResult)
                .HasMaxLength(500)
                .HasComment("杀毒结果");
            entity.Property(e => e.ScanStime)
                .HasComment("扫描开始时间")
                .HasColumnType("datetime")
                .HasColumnName("ScanSTime");
            entity.Property(e => e.UdiskSerialNo)
                .HasMaxLength(100)
                .HasComment("U盘硬件ID")
                .HasColumnName("UDiskSerialNo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
