using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("NHANVIEN")]
public partial class Nhanvien
{
    [Key]
    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Manv { get; set; } = null!;

    [Column("HOTENNV")]
    [StringLength(120)]
    [Unicode(false)]
    public string Hotennv { get; set; } = null!;

    [Column("SDT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [Column("EMAIL")]
    [StringLength(120)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("NGAYSINH")]
    public DateOnly? Ngaysinh { get; set; }

    [Column("LOAI")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Loai { get; set; }

    [Column("CHUCVU")]
    [StringLength(80)]
    [Unicode(false)]
    public string? Chucvu { get; set; }

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<Hoadonban> Hoadonbans { get; set; } = new List<Hoadonban>();

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<Hoadonnhap> Hoadonnhaps { get; set; } = new List<Hoadonnhap>();

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<Hoadonsuachua> Hoadonsuachuas { get; set; } = new List<Hoadonsuachua>();
}
