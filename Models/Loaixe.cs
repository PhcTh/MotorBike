using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("LOAIXE")]
public partial class Loaixe
{
    [Key]
    [Column("MALOAI")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maloai { get; set; } = null!;

    [Column("TENLOAI")]
    [StringLength(100)]
    [Unicode(false)]
    public string Tenloai { get; set; } = null!;

    [InverseProperty("MaloaiNavigation")]
    public virtual ICollection<Xemay> Xemays { get; set; } = new List<Xemay>();
}
