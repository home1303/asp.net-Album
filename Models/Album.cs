using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlbumPro.Models;

[Table("Album")]
public partial class Album
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string Description { get; set; } = null!;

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

    [Column("id_file")]
    public int IdFile { get; set; }

    [ForeignKey("IdFile")]
    [InverseProperty("Albums")]
    public virtual File IdFileNavigation { get; set; } = null!;

    [InverseProperty("IdAlbumNavigation")]
    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
}
