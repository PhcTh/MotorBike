using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("CTHDBPT")]
public partial class Cthdbpt
{
    [Key]
    [Column("MACTHDB")]
    [StringLength(20)]
    [Unicode(false)]
    public string Macthdb { get; set; } = null!;

    [Column("MAHDB")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahdb { get; set; } = null!;

    [Column("MAPT")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapt { get; set; } = null!;

    [Column("SOLUONG")]
    public int Soluong { get; set; }

    [Column("DONGIABAN", TypeName = "decimal(18, 2)")]
    public decimal Dongiaban { get; set; }

    [Column("THANHTIEN", TypeName = "decimal(18, 2)")]
    public decimal Thanhtien { get; set; }

    [ForeignKey("Mahdb")]
    [InverseProperty("Cthdbpts")]
    public virtual Hoadonban MahdbNavigation { get; set; } = null!;

    [ForeignKey("Mapt")]
    [InverseProperty("Cthdbpts")]
    public virtual Phutung MaptNavigation { get; set; } = null!;
}
