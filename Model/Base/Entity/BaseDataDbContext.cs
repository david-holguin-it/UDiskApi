using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.EntityFrameworkCore;
 

namespace UDiskApi.Model.Base.Entity;

public partial class BaseDataDbContext : DbContext
{
    public BaseDataDbContext()
    {
    }

    public BaseDataDbContext(DbContextOptions<BaseDataDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Department { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:BaseData");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.Badge, "NonClusteredIndex-20220115-113329");

            entity.Property(e => e.Badge)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CompArba)
                .HasMaxLength(50)
                .HasColumnName("CompARBA");
            entity.Property(e => e.DepId)
                .HasMaxLength(50)
                .HasColumnName("DepID");
            entity.Property(e => e.DepName).HasMaxLength(100);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Extension)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Identification).HasMaxLength(50);
            entity.Property(e => e.JobGrade).HasMaxLength(50);
            entity.Property(e => e.JobName).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(40);
            entity.Property(e => e.ReportTo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Status1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tw).HasColumnName("TW");
        });
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasNoKey();
            entity.Property(e => e.DepName).IsRequired(false);
            entity.Property(e => e.DepCName).IsRequired(false);
            entity.Property(e => e.ABBR).IsRequired(false);
            entity.Property(e => e.AdminID).IsRequired(false);
            entity.Property(e => e.Director).IsRequired(false);
            entity.Property(e => e.Director1).IsRequired(false);
            entity.Property(e => e.Director2).IsRequired(false);
            entity.Property(e => e.Director3).IsRequired(false);
            entity.Property(e => e.OldDirector).IsRequired(false);
            entity.Property(e => e.Agent1).IsRequired(false);
            entity.Property(e => e.Agent2).IsRequired(false); 
            entity.Property(e => e.Description).IsRequired(false);
            entity.Property(e => e.PoDirector).IsRequired(false);
            entity.Property(e => e.CostID).IsRequired(false);
            entity.Property(e => e.CompID).IsRequired(false);
            entity.Property(e => e.JobNum).IsRequired(false); 
            entity.Property(e => e.Remark).IsRequired(false);
            entity.Property(e => e.InfoPath).IsRequired(false);
            entity.Property(e => e.InfoPath2).IsRequired(false); 
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
