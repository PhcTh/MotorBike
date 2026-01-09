using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("HANGXE")]
public partial class Hangxe
{
    [Key]
    [Column("MAHANG")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahang { get; set; } = null!;

    [Column("TENHANG")]
    [StringLength(100)]
    [Unicode(false)]
    public string Tenhang { get; set; } = null!;

    [InverseProperty("MahangNavigation")]
    public virtual ICollection<Xemay> Xemays { get; set; } = new List<Xemay>();
}
