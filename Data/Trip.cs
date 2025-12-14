// Bu kütüphane, JSON dosyasındaki isimlerle C# isimlerini eşleştirmemizi sağlar.
using System.Text.Json.Serialization;

// Dosyanın 'Data' klasörü altında olduğunu belirtir.
namespace BlazorBusApp.Data
{
    // Trip: Bir otobüs seferinin taşıdığı tüm bilgileri tutan şablon.
    public class Trip
    {
        // [JsonPropertyName("id")]: JSON dosyasında küçük harfle "id" yazan veriyi al,
        // aşağıdaki "Id" kutusuna koy demektir.
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";
        
        // Otobüs firmasının adı (Örn: Kamil Koç).
        [JsonPropertyName("company")]
        public string Company { get; set; } = "";
        
        // Kalkış şehri.
        [JsonPropertyName("departureCity")]
        public string DepartureCity { get; set; } = "";
        
        // Varış şehri.
        [JsonPropertyName("arrivalCity")]
        public string ArrivalCity { get; set; } = "";
        
        // Kalkış tarihi ve saati. 
        // DateTime türünü kullanıyoruz ki tarih hesaplaması yapabilelim.
        [JsonPropertyName("departureTime")]
        public DateTime DepartureTime { get; set; }
        
        // Bilet fiyatı.
        // Para birimleri için en güvenli sayı tipi 'decimal'dır.
        [JsonPropertyName("price")]
        public decimal Price { get; set; }
        
        // Otobüs tipi (2+1 veya 2+2).
        [JsonPropertyName("busType")]
        public string BusType { get; set; } = "";
        
        // Otobüsteki toplam koltuk sayısı.
        [JsonPropertyName("seats")]
        public int Seats { get; set; }
    }
}