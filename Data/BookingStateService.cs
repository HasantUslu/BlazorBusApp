// Projenin veri klasöründe olduğunu belirtir.
namespace BlazorBusApp.Data
{
    // BookingStateService: Bu sınıfı bir "Alışveriş Sepeti" olarak düşünebilirsin.
    // Sayfalar değişse bile, içindeki veriler (seçilen koltuklar vb.) kaybolmaz.
    public class BookingStateService
    {
        // 1. Seçilen Sefer:
        // Kullanıcı hangi otobüsü seçti? (İstanbul-Ankara, Saat 09:00 vb.)
        // 'Trip?' sonundaki soru işareti, "Başlangıçta boş (null) olabilir" demektir.
        public Trip? SelectedTrip { get; set; }

        // 2. Seçilen Koltuklar:
        // Kullanıcının tıkladığı koltuk numaraları (Örn: 5, 12).
        // 'HashSet' kullanıyoruz çünkü aynı koltuğun listeye iki kere girmesini engeller.
        // '= new()' diyerek başlangıçta boş bir sepet oluşturuyoruz.
        public HashSet<int> SelectedSeats { get; set; } = new();

        // 3. Toplam Fiyat (Hesaplama):
        // Bu, içine veri yazılan bir kutu değil, o anki durumu hesaplayan bir "Formül"dür.
        public decimal TotalPrice
        {
            get // "Bu değeri biri okumak istediğinde şunları yap:"
            {
                // Eğer bir sefer seçilmişse hesaplamayı yap.
                if (SelectedTrip != null)
                {
                    // Kaç tane koltuk seçildiğini say.
                    decimal adet = SelectedSeats.Count;
                    
                    // O seferin tek bilet fiyatını al.
                    decimal fiyat = SelectedTrip.Price;
                    
                    // Adet ile fiyatı çarp ve sonucu söyle.
                    return fiyat * adet;
                }
                // Eğer sefer seçilmemişse, fiyat 0'dır.
                else
                {
                    return 0;
                }
            }
        }

        // 4. Sepeti Temizle (ClearState):
        // İşlem bittiğinde veya kullanıcı "Yeni Arama" dediğinde burası çalışır.
        public void ClearState()
        {
            // Sefer bilgisini sil (boşa çıkar).
            SelectedTrip = null;
            
            // Seçilen koltukların hepsini listeden sil.
            SelectedSeats.Clear();
        }
    }
}