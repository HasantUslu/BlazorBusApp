namespace BlazorBusApp.Data
{
    public class Reservation
    {
        // PNR Kodu (Örn: OBR-2025-1234).
        // Rezervasyonu benzersiz yapan kimliktir.
        public string ReservationCode { get; set; } = "";
        
        // Satın alınan seferin bilgileri.
        // 'Trip?' sonundaki soru işareti, "Bu bilgi başlangıçta boş (null) olabilir" demektir.
        public Trip? SelectedTrip { get; set; }
        
        // Satın alınan koltuk numaralarının listesi (Örn: 5, 6, 7).
        // 'new()' diyerek boş bir liste olarak başlatıyoruz.
        public List<int> SelectedSeatNumbers { get; set; } = new();
        
        // Her koltuktaki yolcunun bilgilerini tutan liste.
        public List<Passenger> Passengers { get; set; } = new();
        
        // Ödenen toplam tutar.
        public decimal TotalPrice { get; set; }
        
        // İşlemin yapıldığı tarih ve saat.
        public DateTime ReservationDate { get; set; }
    }
}