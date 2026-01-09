using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo2.Models;

[Table("LICHHEN")]
public partial class Lichhen
{
    [Key]
    [Column("MALICH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Malich { get; set; } = null!;

    [Column("NGAYHEN")]
    public DateOnly Ngayhen { get; set; }

    [Column("MAKH")]
    [StringLength(20)]
    [Unicode(false)]
    public string Makh { get; set; } = null!;

    [Column("MAHDS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mahds { get; set; }

    [ForeignKey("Mahds")]
    [InverseProperty("Lichhens")]
    public virtual Hoadonsuachua? MahdsNavigation { get; set; }

    [ForeignKey("Makh")]
    [InverseProperty("Lichhens")]
    public virtual Khachhang MakhNavigation { get; set; } = null!;
}
