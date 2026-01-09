using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("CTHDNPT")]
public partial class Cthdnpt
{
    [Key]
    [Column("MACTHDN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Macthdn { get; set; } = null!;

    [Column("MAHDN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahdn { get; set; } = null!;

    [Column("MAPT")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapt { get; set; } = null!;

    [Column("SOLUONG")]
    public int Soluong { get; set; }

    [Column("DONGIANHAP", TypeName = "decimal(18, 2)")]
    public decimal Dongianhap { get; set; }

    [Column("THANHTIEN", TypeName = "decimal(18, 2)")]
    public decimal Thanhtien { get; set; }

    [ForeignKey("Mahdn")]
    [InverseProperty("Cthdnpts")]
    public virtual Hoadonnhap MahdnNavigation { get; set; } = null!;

    [ForeignKey("Mapt")]
    [InverseProperty("Cthdnpts")]
    public virtual Phutung MaptNavigation { get; set; } = null!;
}
