using Microsoft.AspNetCore.Mvc;
using YksHocamAPI.Models;
using System.Linq;
using System;
using System.ComponentModel.DataAnnotations;
using YksHocamAPI.Services;

namespace YksHocamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullanicilarController : ControllerBase
    {
        // Fotoğraflar herkese açık sunulduğu için yalnızca resim dosyaları kabul edilir
        private static readonly string[] ResimUzantilari = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long EnBuyukResim = 5 * 1024 * 1024; // 5 MB

        private readonly YksHocamDbContext _context;
        private readonly IConfiguration _configuration;

        public KullanicilarController(YksHocamDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GİRİŞ YAPMA
        [HttpPost("Giris")]
        public IActionResult Giris([FromBody] GirisModel veri)
        {
            var girilenEmail = veri.Email.Trim();
            var girilenSifre = veri.Sifre.Trim();

            var user = _context.Kullanicilar.FirstOrDefault(x => x.Email == girilenEmail);

            if (user != null && SifreServisi.Dogrula(user.Sifre, girilenSifre))
            {
                return Ok(new
                {
                    message = "Giriş Başarılı",
                    userId = user.KullaniciId,
                    adSoyad = user.AdSoyad,
                    email = user.Email,
                    alan = user.Alan,
                    profilFotoUrl = user.ProfilFotoUrl
                });
            }
            return Unauthorized(new { message = "Hatalı Email veya Şifre" });
        }
        // KAYIT OLMA
        [HttpPost("Ekle")]
        public IActionResult Ekle([FromBody] KayitModel veri)
        {
            var email = veri.Email.Trim();
            if (_context.Kullanicilar.Any(x => x.Email == email))
            {
                return BadRequest(new { message = "Bu email adresi zaten kayıtlı." });
            }

            var yeniKullanici = new Kullanicilar
            {
                AdSoyad = veri.AdSoyad.Trim(),
                Email = email,
                Sifre = SifreServisi.Ozetle(veri.Sifre.Trim()),
                Alan = veri.Alan,
                KayitTarihi = DateTime.Now
            };
            _context.Kullanicilar.Add(yeniKullanici);
            _context.SaveChanges();
            return Ok(new { message = "Kayıt Başarılı", id = yeniKullanici.KullaniciId });
        }

        // SINAV TARİHİ (appsettings.json içindeki "SinavTarihi")
        [HttpGet("CanliSinavTarihi")]
        public IActionResult GetCanliSinavTarihi()
        {
            return Ok(new { tarih = _configuration.GetValue<DateTime>("SinavTarihi") });
        }

        // PROFİL GÜNCELLEME
        [HttpPut("Guncelle/{id}")]
        public IActionResult Guncelle(int id, [FromForm] int KullaniciId, [FromForm] string AdSoyad, [FromForm] string Email, [FromForm] string Alan, IFormFile? ProfilFoto)
        {
            if (id != KullaniciId) return BadRequest(new { message = "ID Hatası" });

            var user = _context.Kullanicilar.FirstOrDefault(x => x.KullaniciId == id);
            if (user == null) return NotFound(new { message = "Kullanıcı yok" });

            user.AdSoyad = AdSoyad;
            user.Email = Email;
            user.Alan = Alan;

            // Fotoğraf gelmişse işle
            if (ProfilFoto != null && ProfilFoto.Length > 0)
            {
                var uzanti = Path.GetExtension(ProfilFoto.FileName).ToLowerInvariant();
                if (!ResimUzantilari.Contains(uzanti) || ProfilFoto.Length > EnBuyukResim)
                {
                    return BadRequest(new { message = "Fotoğraf JPG, PNG veya WEBP olmalı ve 5 MB'ı geçmemeli." });
                }

                // Dosyayı sunucuya kaydetmek için bir yol oluştur (Örn: wwwroot/uploads)
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                var dosyaAdi = Guid.NewGuid().ToString() + uzanti;
                var tamYol = Path.Combine(path, dosyaAdi);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    ProfilFoto.CopyTo(stream);
                }

                user.ProfilFotoUrl = "/uploads/" + dosyaAdi; // Veritabanına dosya yolunu kaydet
            }

            _context.SaveChanges();
            return Ok(new { message = "Güncelleme Başarılı", fotoUrl = user.ProfilFotoUrl });
        }
        // İSTATİSTİKLER 
        [HttpGet("Istatistikler/{userId}")]
        public IActionResult GetIstatistikler(int userId)
        {
            try
            {
                // Çalışma Süresi: Pomodoro tablosundan toplam dakika
                var toplamDakika = _context.PomodoroOturumlaris
                    .Where(x => x.KullaniciId == userId)
                    .Sum(x => x.SureDakika ?? 0);

                string calismaStr = toplamDakika >= 60
                    ? $"{(toplamDakika / 60.0):N1} Saat"
                    : $"{toplamDakika} Dakika";

                // Bitirilen Konular: KullanıcıKonuTakips tablosundan Tamamlandi=true olanları say
                var bitenKonuSayisi = _context.KullaniciKonuTakips
                    .Count(x => x.KullaniciId == userId && x.TamamlandiMi == true);

                return Ok(new
                {
                    calisma = calismaStr,
                    konu = $"{bitenKonuSayisi} Konu"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hata oluştu: " + ex.Message });
            }
        }

    } // Controller Class Sonu

    // --- MODELLER (DTOs) ---

    public class GirisModel
    {
        public string Email { get; set; } = "";
        public string Sifre { get; set; } = "";
    }

    public class KayitModel
    {
        [Required, StringLength(100)]
        public string AdSoyad { get; set; } = "";

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        [Required, StringLength(128, MinimumLength = 6)]
        public string Sifre { get; set; } = "";

        [StringLength(50)]
        public string? Alan { get; set; }
    }

    public class ProfilGuncelleModel
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; } = "";
        public string Email { get; set; } = "";
        public string Alan { get; set; } = "";
        public string? ProfilFoto { get; set; }
    }

}