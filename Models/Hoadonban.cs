using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("HOADONBAN")]
public partial class Hoadonban
{
    [Key]
    [Column("MAHDB")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahdb { get; set; } = null!;

    [Column("MAKH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Makh { get; set; } = null!;

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Manv { get; set; } = null!;

    [Column("NGAYBAN", TypeName = "datetime")]
    public DateTime Ngayban { get; set; }

    [Column("TONGTIEN", TypeName = "decimal(18, 2)")]
    public decimal Tongtien { get; set; }

    [InverseProperty("MahdbNavigation")]
    public virtual ICollection<Baohanh> Baohanhs { get; set; } = new List<Baohanh>();

    [InverseProperty("MahdbNavigation")]
    public virtual ICollection<Cthdbpt> Cthdbpts { get; set; } = new List<Cthdbpt>();

    [InverseProperty("MahdbNavigation")]
    public virtual ICollection<Cthdbxe> Cthdbxes { get; set; } = new List<Cthdbxe>();

    [ForeignKey("Makh")]
    [InverseProperty("Hoadonbans")]
    public virtual Khachhang MakhNavigation { get; set; } = null!;

    [ForeignKey("Manv")]
    [InverseProperty("Hoadonbans")]
    public virtual Nhanvien ManvNavigation { get; set; } = null!;
}
