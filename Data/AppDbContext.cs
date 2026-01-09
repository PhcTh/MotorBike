using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using demo2.Models;

namespace demo2.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Baohanh> Baohanhs { get; set; }

    public virtual DbSet<Cthdbpt> Cthdbpts { get; set; }

    public virtual DbSet<Cthdbxe> Cthdbxes { get; set; }

    public virtual DbSet<Cthdnpt> Cthdnpts { get; set; }

    public virtual DbSet<Cthdnxe> Cthdnxes { get; set; }

    public virtual DbSet<Dichvusuachua> Dichvusuachuas { get; set; }

    public virtual DbSet<Hangxe> Hangxes { get; set; }

    public virtual DbSet<Hoadonban> Hoadonbans { get; set; }

    public virtual DbSet<Hoadonnhap> Hoadonnhaps { get; set; }

    public virtual DbSet<Hoadonsuachua> Hoadonsuachuas { get; set; }

    public virtual DbSet<Khachhang> Khachhangs { get; set; }

    public virtual DbSet<Lichhen> Lichhens { get; set; }

    public virtual DbSet<Loaixe> Loaixes { get; set; }

    public virtual DbSet<Nhanvien> Nhanviens { get; set; }

    public virtual DbSet<Phutung> Phutungs { get; set; }

    public virtual DbSet<Xemay> Xemays { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-392TCLG\\SQLEXPRESS01;Database=QLBAN_XE_MAY;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Baohanh>(entity =>
        {
            entity.HasKey(e => e.Mabh).HasName("PK__BAOHANH__603FFF85E886B068");

            entity.Property(e => e.Ngaytao).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MahdbNavigation).WithMany(p => p.Baohanhs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BH_HDB");

            entity.HasOne(d => d.MakhNavigation).WithMany(p => p.Baohanhs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BH_KH");
        });

        modelBuilder.Entity<Cthdbpt>(entity =>
        {
            entity.HasKey(e => e.Macthdb).HasName("PK__CTHDBPT__B18CA27F3FD956AE");

            entity.HasOne(d => d.MahdbNavigation).WithMany(p => p.Cthdbpts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDBPT_HDB");

            entity.HasOne(d => d.MaptNavigation).WithMany(p => p.Cthdbpts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDBPT_PT");
        });

        modelBuilder.Entity<Cthdbxe>(entity =>
        {
            entity.HasKey(e => e.Macthdb).HasName("PK__CTHDBXE__B18CA27F79A5A503");

            entity.HasOne(d => d.MahdbNavigation).WithMany(p => p.Cthdbxes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDBXE_HDB");

            entity.HasOne(d => d.MaxeNavigation).WithMany(p => p.Cthdbxes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDBXE_XE");
        });

        modelBuilder.Entity<Cthdnpt>(entity =>
        {
            entity.HasKey(e => e.Macthdn).HasName("PK__CTHDNPT__B18CA20B036BBDD0");

            entity.HasOne(d => d.MahdnNavigation).WithMany(p => p.Cthdnpts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDNPT_HDN");

            entity.HasOne(d => d.MaptNavigation).WithMany(p => p.Cthdnpts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDNPT_PT");
        });

        modelBuilder.Entity<Cthdnxe>(entity =>
        {
            entity.HasKey(e => e.Macthdn).HasName("PK__CTHDNXE__B18CA20B3A0E2DED");

            entity.HasOne(d => d.MahdnNavigation).WithMany(p => p.Cthdnxes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDNXE_HDN");

            entity.HasOne(d => d.MaxeNavigation).WithMany(p => p.Cthdnxes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHDNXE_XE");
        });

        modelBuilder.Entity<Dichvusuachua>(entity =>
        {
            entity.HasKey(e => e.Madv).HasName("PK__DICHVUSU__603F00556816588E");
        });

        modelBuilder.Entity<Hangxe>(entity =>
        {
            entity.HasKey(e => e.Mahang).HasName("PK__HANGXE__279EA4C2ACC1D786");
        });

        modelBuilder.Entity<Hoadonban>(entity =>
        {
            entity.HasKey(e => e.Mahdb).HasName("PK__HOADONBA__78C57A9B1135466F");

            entity.Property(e => e.Ngayban).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MakhNavigation).WithMany(p => p.Hoadonbans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDB_KH");

            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.Hoadonbans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDB_NV");
        });

        modelBuilder.Entity<Hoadonnhap>(entity =>
        {
            entity.HasKey(e => e.Mahdn).HasName("PK__HOADONNH__78C57AAFC2F55148");

            entity.Property(e => e.Ngaynhap).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.Hoadonnhaps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDN_NHANVIEN");
        });

        modelBuilder.Entity<Hoadonsuachua>(entity =>
        {
            entity.HasKey(e => e.Mahds).HasName("PK__HOADONSU__78C57AA84E1B9D76");

            entity.Property(e => e.Ngaysua).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MadvNavigation).WithMany(p => p.Hoadonsuachuas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDSC_DV");

            entity.HasOne(d => d.MakhNavigation).WithMany(p => p.Hoadonsuachuas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDSC_KH");

            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.Hoadonsuachuas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDSC_NV");
        });

        modelBuilder.Entity<Khachhang>(entity =>
        {
            entity.HasKey(e => e.Makh).HasName("PK__KHACHHAN__603F592C498194C8");
        });

        modelBuilder.Entity<Lichhen>(entity =>
        {
            entity.HasKey(e => e.Malich).HasName("PK__LICHHEN__35F24F0EE5A38620");

            entity.HasOne(d => d.MahdsNavigation).WithMany(p => p.Lichhens).HasConstraintName("FK_LH_HDS");

            entity.HasOne(d => d.MakhNavigation).WithMany(p => p.Lichhens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LH_KH");
        });

        modelBuilder.Entity<Loaixe>(entity =>
        {
            entity.HasKey(e => e.Maloai).HasName("PK__LOAIXE__2F633F23C9E6F093");
        });

        modelBuilder.Entity<Nhanvien>(entity =>
        {
            entity.HasKey(e => e.Manv).HasName("PK__NHANVIEN__603F5114D6F99AA6");
        });

        modelBuilder.Entity<Phutung>(entity =>
        {
            entity.HasKey(e => e.Mapt).HasName("PK__PHUTUNG__603F61D4F73FEB0F");
        });

        modelBuilder.Entity<Xemay>(entity =>
        {
            entity.HasKey(e => e.Maxe).HasName("PK__XEMAY__6022929BCF7EFB45");

            entity.HasOne(d => d.MahangNavigation).WithMany(p => p.Xemays)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEMAY_HANGXE");

            entity.HasOne(d => d.MaloaiNavigation).WithMany(p => p.Xemays)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEMAY_LOAIXE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
