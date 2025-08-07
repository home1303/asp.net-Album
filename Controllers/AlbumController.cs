using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AlbumPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AlbumPro.Controllers
{
    public class AlbumController : Controller
    {
        private readonly AlbumDb1Context _context;

        public AlbumController(AlbumDb1Context context)
        {
            _context = context;
        }

        public IActionResult Create()
        {

            Album album = new Album
            {
                Songs = new List<Song>()
            };

            return View(album);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Album album, string? Addsn, int? DeleteSI, IFormFile? coverphoto)
        {

            ModelState.Remove("Createby");
            ModelState.Remove("Updateby");
            ModelState.Remove("IdFileNavigation");

            if (!string.IsNullOrEmpty(Addsn))
            {
                int maxId = album.Songs.Any() ? album.Songs.Max(s => s.Id) : 0;
                album.Songs.Add(new Song
                {
                    Id = maxId + 1,
                    Isdeleted = false,

                });
                return View(album);
            }


            if (DeleteSI != null)
            {

                Song? songToDelete = album.Songs.FirstOrDefault(s => s.Id == DeleteSI.Value); //ดึง idSongs ที่ตรงกับ ตามที่ค่าที่กดลบ
                if (songToDelete != null)
                {
                    songToDelete.Isdeleted = true;
                }
                album.Songs = album.Songs.Where(s => !s.Isdeleted).ToList(); //กรองไม่ถูกลบเท่านั้น

                return View(album);
            }


            for (int i = 0; i < album.Songs.Count; i++)
            {
                ModelState.Remove($"Songs[{i}].IdAlbumNavigation");
            }

            if (ModelState.IsValid)
            {
                foreach (var song in album.Songs)
                {
                    song.Id = 0;
                }
                bool success = album.Create(_context, coverphoto); // Model ทำงานเพิ่มเองหมดแล้ว
                if (success)
                {
                    if (coverphoto != null)
                    {
                        Models.File? file = Models.File.CreateFile(_context, coverphoto);  //Album.Model.File
                        if (file != null)
                        {
                            album.IdFile = file.Id;
                        }
                    }
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "ไม่สามารถบันทึกข้อมูลได้");
                }
            }
            return View(album);
        }


        public async Task<IActionResult> Edit(int? id)  //GET
        {
            if (id == null || _context.Albums == null)
            {
                return NotFound();
            }

            Album album = await _context.Albums
                .Include(i => i.IdFileNavigation)
                .Include(i => i.Songs)
                .FirstAsync(m => m.Id == id); //ดึงข้อมูลทั้งหมดตาม id
            if (album == null)
            {
                return NotFound();
            }

            return View(album);
        }


        [HttpPost]  //POST Update
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Album album, string? Addsn, int? DeleteSI, IFormFile? coverphoto)//ถ้าไม่ระบุ IdItem จะเกิดปัญหาในการสร้างข้อมูลใหม่ เพราะ IdItem เป็น Primary Key
        {

            if (id != album.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Createby");
            ModelState.Remove("Updateby");
            ModelState.Remove("IdFileNavigation");
            //ต้องลบก่อน เพราะ ตั้งค่าไว้ว่า NOT NULL ซึ่งถ้าไม่ลบมันจะไม่ผ่านเงื่อนไข



            if (!string.IsNullOrEmpty(Addsn))
            {
                album.Songs.Add(new Song());
                return View(album);
            }

            if (DeleteSI != null)
            {

                Song? songToDelete = album.Songs.FirstOrDefault(s => s.Id == DeleteSI.Value); //ดึง idSongs ที่ตรงกับ ตามที่ค่าที่กดลบ
                if (songToDelete != null)
                {
                    songToDelete.Isdeleted = true;
                    songToDelete.Updatedate = DateTime.Now;
                }

                return View(album);
            }

            if (album.Songs != null)
            {
                for (int i = 0; i < album.Songs.Count; i++)
                {
                    ModelState.Remove($"Songs[{i}].IdAlbumNavigation");
                }
            }

            if (ModelState.IsValid)
            {
                if (coverphoto != null)
                {
                    Models.File? newFile = Models.File.UpdateFile(_context, album.IdFile, coverphoto); //AlbumPro.Models.File
                    if (newFile != null)
                    {
                        album.IdFile = newFile.Id;
                    }
                }

                bool success = album.Update(_context, coverphoto);
                if (success)
                {
                    _context.Entry(album).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "ไม่สามารถบันทึกข้อมูลได้");
                }
            }

            return View(album);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            Album? album = _context.Albums
                .Include(a => a.Songs)
                .Include(a => a.IdFileNavigation)
                .FirstOrDefault(a => a.Id == id);

            if (album == null)
            {
                return NotFound();
            }

            bool successDel_A = album.DeleteA(_context);
            bool successDel_F = album.IdFileNavigation.DeleteF(_context);
            bool successDel_S = album.DeleteS(_context);

            if (successDel_A && successDel_F && successDel_S)
            {
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(album);

        }

        public IActionResult Index(string searchAlbum)
        {
            ViewData["CurrentFilter"] = searchAlbum;

            List<Album> albumsQ = _context.Albums
                     .Include(a => a.IdFileNavigation)
                     .Include(a => a.Songs)
                     .Where(a => !a.Isdeleted)
                     .ToList();

            if (!string.IsNullOrWhiteSpace(searchAlbum))
            {
                albumsQ = albumsQ
                    .Where(a => a.Name != null && a.Name.ToLower().Contains(searchAlbum.ToLower())).ToList();
            }

            List<Album> albums = albumsQ.ToList();

            return View(albums);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
