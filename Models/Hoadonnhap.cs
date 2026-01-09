using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("HOADONNHAP")]
public partial class Hoadonnhap
{
    [Key]
    [Column("MAHDN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahdn { get; set; } = null!;

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Manv { get; set; } = null!;

    [Column("NGAYNHAP", TypeName = "datetime")]
    public DateTime Ngaynhap { get; set; }

    [Column("LOAINHAP")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Loainhap { get; set; }

    [Column("GHICHU")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Ghichu { get; set; }

    [Column("TONGTIEN", TypeName = "decimal(18, 2)")]
    public decimal Tongtien { get; set; }

    [InverseProperty("MahdnNavigation")]
    public virtual ICollection<Cthdnpt> Cthdnpts { get; set; } = new List<Cthdnpt>();

    [InverseProperty("MahdnNavigation")]
    public virtual ICollection<Cthdnxe> Cthdnxes { get; set; } = new List<Cthdnxe>();

    [ForeignKey("Manv")]
    [InverseProperty("Hoadonnhaps")]
    public virtual Nhanvien ManvNavigation { get; set; } = null!;
}
