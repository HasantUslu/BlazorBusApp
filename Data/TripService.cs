// Bu kütüphane, internetten veya dosyadan gelen JSON verisini okumamızı sağlar.
using System.Net.Http.Json;

// Bu dosyanın projenin "Data" klasöründe olduğunu belirtir.
namespace BlazorBusApp.Data
{
    // TripService: Sefer verilerini yöneten ve dağıtan "garson" sınıfımız.
    public class TripService
    {
        // _http: Bu araçla "trips.json" dosyasını okuyacağız.
        private readonly HttpClient _http;
        
        // _allTrips: Verileri bir kere okuduktan sonra saklayacağımız "hafıza" (cache).
        // Başlangıçta boştur (null).
        private List<Trip>? _allTrips;

        // Kurucu Metot (Constructor): Bu servis ilk çalıştırıldığında burası çalışır.
        // Program.cs'ten bize hazır bir 'HttpClient' gönderilir, onu içeri alırız.
        public TripService(HttpClient http)
        {
            _http = http; // Bize verilen aracı, kendi değişkenimize kaydederiz.
        }

        // LoadTripsAsync: Seferleri yükleyen ve tarihleri ayarlayan ana fonksiyon.
        // "async Task" demek: "Bu işlem uzun sürebilir, beni bekle ama ekranı dondurma."
        public async Task<List<Trip>> LoadTripsAsync()
        {
            // Eğer _allTrips null ise, daha önce veri yüklenmemiş demektir.
            if (_allTrips == null) 
            {
                // 1. ADIM: "trips.json" dosyasını oku ve listeye çevir.
                // 'await': Dosya okunana kadar bekle.
                var staticTrips = await _http.GetFromJsonAsync<List<Trip>>("trips.json");
                
                // Dosya bulunamazsa veya içi boşsa, boş bir liste döndür ve çık.
                if (staticTrips == null || staticTrips.Count == 0)
                {
                    _allTrips = new List<Trip>();
                    return _allTrips;
                }

                // 2. ADIM: JSON içindeki "En Eski Tarihi" bul (Referans Noktası).
                // Başlangıçta en büyük tarihi veriyoruz ki, karşılaştırma yapabilelim.
                DateTime baseStaticDate = DateTime.MaxValue;
                
                // Listedeki her bir seferi tek tek gez.
                foreach (var trip in staticTrips)
                {
                    // Eğer bu seferin tarihi, bildiğimiz en küçük tarihten daha küçükse...
                    if (trip.DepartureTime.Date < baseStaticDate)
                    {
                        // Yeni en küçük tarih budur.
                        baseStaticDate = trip.DepartureTime.Date;
                    }
                }
                
                // 3. ADIM: Bilgisayarın şu anki tarihini al (Bugün).
                var today = DateTime.Today;

                // Tarihleri düzeltilmiş seferleri koyacağımız yeni liste.
                var dynamicTrips = new List<Trip>();

                // 4. ADIM: Tarihleri İleri Sarma (Zaman Makinesi).
                // Eski listedeki her seferi tekrar gez.
                foreach (var trip in staticTrips)
                {
                    // Bu seferin tarihi ile en eski tarih (referans) arasında kaç gün var?
                    // Örn: Sefer 22 Kasım, Referans 20 Kasım -> Fark = 2 gün.
                    TimeSpan fark = trip.DepartureTime.Date - baseStaticDate;
                    
                    // Gün farkını tam sayıya çevir (2).
                    int daysOffset = fark.Days;

                    // Bu farkı bugüne ekle.
                    // Bugün (15 Kasım) + 2 gün = Yeni Tarih (17 Kasım).
                    var newDynamicDate = today.AddDays(daysOffset);
                    
                    // Seferin orijinal saatini (09:00) al (Kaybolmasın diye).
                    TimeSpan originalTime = trip.DepartureTime.TimeOfDay;
                    
                    // Yeni tarih ile orijinal saati birleştir. (17 Kasım 09:00).
                    trip.DepartureTime = newDynamicDate.Add(originalTime);
                    
                    // Güncellenmiş seferi yeni listeye ekle.
                    dynamicTrips.Add(trip);
                }
                
                // İşlem bitti! Hazırladığımız yeni listeyi hafızaya (_allTrips) kaydet.
                // Artık bir dahaki sefere bu işlemleri tekrar yapmayacağız.
                _allTrips = dynamicTrips; 
            }
            
            // Hazır olan listeyi isteyen sayfaya gönder.
            return _allTrips;
        }

        // GetTripByIdAsync: ID numarasına göre tek bir seferi bulan fonksiyon.
        public async Task<Trip?> GetTripByIdAsync(string tripId)
        {
            // Önce yukarıdaki fonksiyonu çağırarak güncel listeyi al.
            var trips = await LoadTripsAsync();
            
            // Listeyi tek tek gez.
            foreach (var trip in trips)
            {
                // Eğer bu seferin ID'si, aranan ID ile aynıysa...
                if (trip.Id == tripId)
                {
                    // Buldum! Bu seferi geri gönder.
                    return trip;
                }
            }

            // Eğer döngü biter ve bulunamazsa, boş (null) dön.
            return null;
        }
    }
}