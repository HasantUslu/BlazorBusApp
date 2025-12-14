// Bu kütüphane, [Required] gibi doğrulama kurallarını kullanmamızı sağlar.
using System.ComponentModel.DataAnnotations;

namespace BlazorBusApp.Data
{
    public class Passenger
    {
        // Bu yolcunun hangi koltukta oturacağını tutar.
        public int SeatNumber { get; set; } 

        // [Required]: Bu alanın boş bırakılamayacağını söyler.
        // Boş bırakılırsa "Ad alanı zorunludur" hatasını verir.
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string LastName { get; set; } = "";

        // TC Kimlik Kontrolü:
        // [RegularExpression]: Girilen yazının belirli bir kalıba uymasını zorunlu kılar.
        // Bu kalıp: 11 haneli olmalı, rakam olmalı ve 0 ile başlamamalı.
        [Required(ErrorMessage = "TC Kimlik Numarası zorunludur.")]
        [RegularExpression(@"^[1-9]{1}[0-9]{9}[0,2,4,6,8]{1}$", ErrorMessage = "Geçersiz TC Kimlik No.")]
        public string TcKimlik { get; set; } = "";

        // E-posta Kontrolü:
        // [EmailAddress]: Girilen yazının gerçek bir e-posta formatında (@ işareti vb.) olup olmadığını kontrol eder.
        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        public string Phone { get; set; } = "";
    }
}