using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("KHACHHANG")]
public partial class Khachhang
{
    [Key]
    [Column("MAKH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Makh { get; set; } = null!;

    [Column("HOTEN")]
    [StringLength(120)]
    [Unicode(false)]
    public string Hoten { get; set; } = null!;

    [Column("SDT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [Column("SOLANSUA")]
    public int Solansua { get; set; }

    [InverseProperty("MakhNavigation")]
    public virtual ICollection<Baohanh> Baohanhs { get; set; } = new List<Baohanh>();

    [InverseProperty("MakhNavigation")]
    public virtual ICollection<Hoadonban> Hoadonbans { get; set; } = new List<Hoadonban>();

    [InverseProperty("MakhNavigation")]
    public virtual ICollection<Hoadonsuachua> Hoadonsuachuas { get; set; } = new List<Hoadonsuachua>();

    [InverseProperty("MakhNavigation")]
    public virtual ICollection<Lichhen> Lichhens { get; set; } = new List<Lichhen>();
}
