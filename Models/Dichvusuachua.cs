using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("DICHVUSUACHUA")]
public partial class Dichvusuachua
{
    [Key]
    [Column("MADV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madv { get; set; } = null!;

    [Column("TENDV")]
    [StringLength(120)]
    [Unicode(false)]
    public string Tendv { get; set; } = null!;

    [Column("MOTA")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Mota { get; set; }

    [Column("GIA", TypeName = "decimal(18, 2)")]
    public decimal Gia { get; set; }

    [Column("THOIGIANDUKIEN")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Thoigiandukien { get; set; }

    [InverseProperty("MadvNavigation")]
    public virtual ICollection<Hoadonsuachua> Hoadonsuachuas { get; set; } = new List<Hoadonsuachua>();
}
