using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Mvc;  //--> for metadata
using AlbumPro.Models;

namespace AlbumPro.Models
{
    [ModelMetadataType(typeof(AlbumMetadata))]
    public partial class Album
    {
        public bool Create(AlbumDb1Context dbContext, IFormFile? coverPhoto)
        {
            this.Createby = "Admin";
            this.Createdate = DateTime.Now;
            this.Updateby = "Admin";
            this.Updatedate = DateTime.Now;
            this.Isdeleted = false;

            // ถ้ามีการแนบรูป Cover
            if (coverPhoto != null)
            {
                var file = File.CreateFile(dbContext, coverPhoto);
                if (file != null)
                {
                    this.IdFile = file.Id;
                }
            }

            dbContext.Albums.Add(this);
            dbContext.SaveChanges();

            if (this.Songs != null)
            {
                foreach (var sn in this.Songs.Where(s => s.Id == 0 && !string.IsNullOrWhiteSpace(s.Name)))
                {
                    sn.IdAlbum = this.Id;
                    sn.Createdate = DateTime.Now;
                    sn.Updatedate = DateTime.Now;
                    sn.Isdeleted = false;
                    dbContext.Songs.Add(sn);
                }
                dbContext.SaveChanges();
            }

            return true;
        }

        public bool Update(AlbumDb1Context dbContext, IFormFile? newCoverPhoto)
        {
            this.Updateby = "admin";
            this.Updatedate = DateTime.Now;

            // ถ้ามีรูป cover ใหม่ อัปโหลดและตั้งค่า IdFile
            if (newCoverPhoto != null)
            {
                var file = File.CreateFile(dbContext, newCoverPhoto);
                if (file != null)
                {
                    this.IdFile = file.Id;
                }
            }

            // อัปเดต Album
            dbContext.Albums.Update(this);

            // จัดการ Songs
            foreach (var song in this.Songs)
            {
                if (song.Id == 0 && !string.IsNullOrWhiteSpace(song.Name))
                {
                    // เพลงใหม่
                    song.IdAlbum = this.Id;
                    song.Createdate = DateTime.Now;
                    song.Updatedate = DateTime.Now;
                    song.Isdeleted = false;
                    dbContext.Songs.Add(song);
                }
                else
                {
                    // เพลงที่มีอยู่แล้ว อัปเดตข้อมูล
                    var existing = dbContext.Songs.FirstOrDefault(s => s.Id == song.Id);
                    if (existing != null)
                    {
                        existing.Name = song.Name;
                        existing.Isdeleted = song.Isdeleted;
                        existing.Updatedate = DateTime.Now;
                        dbContext.Songs.Update(existing);
                    }
                }
            }

            dbContext.SaveChanges();
            return true;
        }

        public bool DeleteA(AlbumDb1Context dbContext)
        {
            this.Isdeleted = true;
            return true;
        }

        public bool DeleteS(AlbumDb1Context dbContext)
        {
            foreach (var song in Songs.ToList())
            {
                song.Isdeleted = true;
            }
            return true;
        }
    }

}

public class AlbumMetadata
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Required]
    public string Description { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Createby { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Updateby { get; set; } = null!;

    public DateTime Createdate { get; set; }
    public DateTime Updatedate { get; set; }

    public bool Isdeleted { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกรูปภาพหน้าปก")]
    public int IdFile { get; set; }
}

