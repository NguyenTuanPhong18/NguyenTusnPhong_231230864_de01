using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Nnt_231230864_de01.Models;

public partial class NguyenTuanPhong231230864De01Context : DbContext
{
    public NguyenTuanPhong231230864De01Context()
    {
    }

    public NguyenTuanPhong231230864De01Context(DbContextOptions<NguyenTuanPhong231230864De01Context> options)
        : base(options)
    {
    }

    public virtual DbSet<NtpComputer> NtpComputers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=TUANPHONG; Database=NguyenTuanPhong_231230864_de01;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NtpComputer>(entity =>
        {
            entity.HasKey(e => e.NtpComId).HasName("PK__NtpCompu__5210CF70812DE6CE");

            entity.ToTable("NtpComputer");

            entity.Property(e => e.NtpComId).HasMaxLength(20);
            entity.Property(e => e.NtpComImage).HasMaxLength(200);
            entity.Property(e => e.NtpComName).HasMaxLength(90);
            entity.Property(e => e.NtpComPrice).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
