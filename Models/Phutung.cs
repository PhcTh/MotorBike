using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("PHUTUNG")]
public partial class Phutung
{
    [Key]
    [Column("MAPT")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapt { get; set; } = null!;

    [Column("TENPT")]
    [StringLength(150)]
    [Unicode(false)]
    public string Tenpt { get; set; } = null!;

    [Column("GIABAN", TypeName = "decimal(18, 2)")]
    public decimal Giaban { get; set; }

    [Column("GIANHAP", TypeName = "decimal(18, 2)")]
    public decimal Gianhap { get; set; }

    [Column("TONKHO")]
    public int Tonkho { get; set; }

    [Column("ANH")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Anh { get; set; }

    [Column("ISDELETE")]
    public int Isdelete { get; set; }

    [InverseProperty("MaptNavigation")]
    public virtual ICollection<Cthdbpt> Cthdbpts { get; set; } = new List<Cthdbpt>();

    [InverseProperty("MaptNavigation")]
    public virtual ICollection<Cthdnpt> Cthdnpts { get; set; } = new List<Cthdnpt>();
}
