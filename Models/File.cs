using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlbumPro.Models;

[Table("File")]
public partial class File
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("filepath")]
    public string Filepath { get; set; } = null!;

    [Column("createby")]
    [StringLength(50)]
    public string Createby { get; set; } = null!;

    [Column("updateby")]
    [StringLength(50)]
    public string Updateby { get; set; } = null!;

    [Column("createdate")]
    public DateTime Createdate { get; set; }

    [Column("updatedate")]
    public DateTime Updatedate { get; set; }

    [Column("isdeleted")]
    public bool Isdeleted { get; set; }

    [InverseProperty("IdFileNavigation")]
    public virtual ICollection<Album> Albums { get; set; } = new List<Album>();
}
