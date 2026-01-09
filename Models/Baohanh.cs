using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("BAOHANH")]
public partial class Baohanh
{
    [Key]
    [Column("MABH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mabh { get; set; } = null!;

    [Column("MAHDB")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahdb { get; set; } = null!;

    [Column("MAKH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Makh { get; set; } = null!;

    [Column("NGAYTAO")]
    public DateOnly Ngaytao { get; set; }

    [ForeignKey("Mahdb")]
    [InverseProperty("Baohanhs")]
    public virtual Hoadonban MahdbNavigation { get; set; } = null!;

    [ForeignKey("Makh")]
    [InverseProperty("Baohanhs")]
    public virtual Khachhang MakhNavigation { get; set; } = null!;
}
