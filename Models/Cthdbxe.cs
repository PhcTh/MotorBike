using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("CTHDBXE")]
public partial class Cthdbxe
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

    [Column("MAXE")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maxe { get; set; } = null!;

    [Column("SOLUONG")]
    public int Soluong { get; set; }

    [Column("DONGIABAN", TypeName = "decimal(18, 2)")]
    public decimal Dongiaban { get; set; }

    [Column("THANHTIEN", TypeName = "decimal(18, 2)")]
    public decimal Thanhtien { get; set; }

    [ForeignKey("Mahdb")]
    [InverseProperty("Cthdbxes")]
    public virtual Hoadonban MahdbNavigation { get; set; } = null!;

    [ForeignKey("Maxe")]
    [InverseProperty("Cthdbxes")]
    public virtual Xemay MaxeNavigation { get; set; } = null!;
}
