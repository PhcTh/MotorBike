using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("HOADONSUACHUA")]
public partial class Hoadonsuachua
{
    [Key]
    [Column("MAHDS")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahds { get; set; } = null!;

    [Column("MAKH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Makh { get; set; } = null!;

    [Column("MADV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madv { get; set; } = null!;

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Manv { get; set; } = null!;

    [Column("NGAYSUA")]
    public DateOnly Ngaysua { get; set; }

    [Column("TRANGTHAI")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Trangthai { get; set; }

    [Column("TONGTIEN", TypeName = "decimal(18, 2)")]
    public decimal Tongtien { get; set; }

    [InverseProperty("MahdsNavigation")]
    public virtual ICollection<Lichhen> Lichhens { get; set; } = new List<Lichhen>();

    [ForeignKey("Madv")]
    [InverseProperty("Hoadonsuachuas")]
    public virtual Dichvusuachua MadvNavigation { get; set; } = null!;

    [ForeignKey("Makh")]
    [InverseProperty("Hoadonsuachuas")]
    public virtual Khachhang MakhNavigation { get; set; } = null!;

    [ForeignKey("Manv")]
    [InverseProperty("Hoadonsuachuas")]
    public virtual Nhanvien ManvNavigation { get; set; } = null!;
}
