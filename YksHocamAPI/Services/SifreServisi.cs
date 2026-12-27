using Microsoft.AspNetCore.Identity;
using YksHocamAPI.Models;

namespace YksHocamAPI.Services
{
    /// <summary>
    /// Şifreler düz metin değil, tuzlanmış PBKDF2 özeti olarak saklanır.
    /// Özetten şifreye geri dönülemez.
    /// </summary>
    public static class SifreServisi
    {
        // PasswordHasher özetinin Base64 hali her zaman 84 karakterdir ve böyle başlar.
        private const string OzetBasi = "AQAAAA";
        private const int OzetUzunlugu = 84;

        private static readonly PasswordHasher<Kullanicilar> Ozetleyici = new();

        public static string Ozetle(string sifre) => Ozetleyici.HashPassword(null!, sifre);

        public static bool OzetMi(string deger) =>
            deger.Length == OzetUzunlugu && deger.StartsWith(OzetBasi, StringComparison.Ordinal);

        public static bool Dogrula(string kayitliDeger, string sifre) =>
            OzetMi(kayitliDeger) &&
            Ozetleyici.VerifyHashedPassword(null!, kayitliDeger, sifre) != PasswordVerificationResult.Failed;

        /// <summary>Eski sürümden kalan düz metin şifreleri özete çevirir, sayısını döner.</summary>
        public static int EskiSifreleriOzetle(YksHocamDbContext context)
        {
            var eskiler = context.Kullanicilar.ToList().Where(x => !OzetMi(x.Sifre)).ToList();
            foreach (var kullanici in eskiler)
            {
                kullanici.Sifre = Ozetle(kullanici.Sifre);
            }
            context.SaveChanges();
            return eskiler.Count;
        }
    }
}
