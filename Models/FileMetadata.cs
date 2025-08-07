using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using AlbumPro.Models;

namespace AlbumPro.Models
{

    public class FileMetadata
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Filepath { get; set; } = null!;

        public DateTime Createdate { get; set; }
    }

    [ModelMetadataType(typeof(FileMetadata))]
    public partial class File
    {
        public static File? CreateFile(AlbumDb1Context db, IFormFile ifile)
        {
            if (ifile == null || ifile.Length == 0)
                return null;

            string originalFileName = Path.GetFileName(ifile.FileName);
            string newFileName = Guid.NewGuid().ToString() + Path.GetExtension(originalFileName);
            string uploadDir = Path.Combine("wwwroot/uploads");
            Directory.CreateDirectory(uploadDir);

            string filePath = Path.Combine(uploadDir, newFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                ifile.CopyTo(stream);
            }

            var file = new File
            {
                Filepath = "/uploads/" + newFileName,
                Createby = "Admin",
                Updateby = "Admin",
                Createdate = DateTime.Now,
                Updatedate = DateTime.Now,
                Isdeleted = false
            };

            db.Files.Add(file);
            db.SaveChanges();

            return file;
        }

        public static File? UpdateFile(AlbumDb1Context db, int? oldFileId, IFormFile? newFile)
        {
            if (newFile == null || newFile.Length == 0)
            {
                // ไม่ได้อัปโหลดไฟล์ใหม่ → ใช้ของเดิม
                return oldFileId.HasValue ? db.Files.FirstOrDefault(f => f.Id == oldFileId.Value) : null;
            }

            File? fileToUpdate = null;

            if (oldFileId.HasValue)
            {
                fileToUpdate = db.Files.FirstOrDefault(f => f.Id == oldFileId.Value);
            }

            if (fileToUpdate != null)
            {
                // ลบไฟล์เก่าจาก wwwroot
                var oldPath = Path.Combine("wwwroot", fileToUpdate.Filepath.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }

                // สร้าง path ใหม่ (ใช้ชื่อใหม่ก็ได้ ป้องกัน cache)
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(newFile.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                // สร้างโฟลเดอร์ถ้ายังไม่มี
                var dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir!);
                }

                // Save file ใหม่ลงไป
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    newFile.CopyTo(stream);
                }

                // Update path เดิมในฐานข้อมูล
                fileToUpdate.Filepath = "/uploads/" + fileName;
                fileToUpdate.Updatedate = DateTime.Now;

                db.Files.Update(fileToUpdate);
                db.SaveChanges();

                return fileToUpdate;
            }
            else
            {
                // ถ้ายังไม่มีไฟล์เก่า → สร้างใหม่
                var newFileEntity = CreateFile(db, newFile);
                db.SaveChanges();
                return newFileEntity;
            }
        }

        public bool DeleteF(AlbumDb1Context dbContext)
        {
            this.Isdeleted = true;
            return true;
        }

    }
}