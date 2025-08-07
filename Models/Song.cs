using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlbumPro.Models;

[Table("Song")]
public partial class Song
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column("createdate")]
    public DateTime Createdate { get; set; }

    [Column("updatedate")]
    public DateTime Updatedate { get; set; }

    [Column("isdeleted")]
    public bool Isdeleted { get; set; }

    [Column("id_album")]
    public int IdAlbum { get; set; }

    [ForeignKey("IdAlbum")]
    [InverseProperty("Songs")]
    public virtual Album IdAlbumNavigation { get; set; } = null!;
}
