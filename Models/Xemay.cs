using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("XEMAY")]
public partial class Xemay
{
    [Key]
    [Column("MAXE")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maxe { get; set; } = null!;

    [Column("TENXE")]
    [StringLength(120)]
    [Unicode(false)]
    public string Tenxe { get; set; } = null!;

    [Column("MAHANG")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahang { get; set; } = null!;

    [Column("MALOAI")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maloai { get; set; } = null!;

    [Column("SOLUONG")]
    public int Soluong { get; set; }

    [Column("GIABAN", TypeName = "decimal(18, 2)")]
    public decimal Giaban { get; set; }

    [Column("ANH")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Anh { get; set; }

    [Column("ISDELETE")]
    public int Isdelete { get; set; }

    [InverseProperty("MaxeNavigation")]
    public virtual ICollection<Cthdbxe> Cthdbxes { get; set; } = new List<Cthdbxe>();

    [InverseProperty("MaxeNavigation")]
    public virtual ICollection<Cthdnxe> Cthdnxes { get; set; } = new List<Cthdnxe>();

    [ForeignKey("Mahang")]
    [InverseProperty("Xemays")]
    public virtual Hangxe MahangNavigation { get; set; } = null!;

    [ForeignKey("Maloai")]
    [InverseProperty("Xemays")]
    public virtual Loaixe MaloaiNavigation { get; set; } = null!;
}
