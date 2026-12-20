namespace HotelManagementSystem.Models
{
    public enum RoomStatus
    {
        Musait = 1,
        Rezerve = 2,
        Dolu = 3,
        Bakimda = 4
    }

    public enum RoomTier
    {
        GardenEntry = 1,      // Kat 1: Bahçe Giriş (Menteşe, Yatağan, Ula, Kavaklıdere)
        HillsideComfort = 2,  // Kat 2: Yamaç Konfor (Milas, Seydikemer, Ortaca, Dalaman)
        VipTerrace = 3,       // Kat 3: VIP Teras (Fethiye, Marmaris, Datça, Köyceğiz)
        SummitRoyal = 4       // Kat 4: Zirve Kral Dairesi (Bodrum)
    }

    public enum ReservationStatus
    {
        Onaylandi = 1,
        GirisYapildi = 2,
        Tamamlandi = 3,
        IptalEdildi = 4
    }

    public enum StayStatus
    {
        Aktif = 1,
        Tamamlandi = 2
    }

    public enum PaymentMethod
    {
        Nakit = 1,
        KrediKarti = 2,
        HavaleEFT = 3
    }

    public enum PaymentStatus
    {
        Odenmedi = 1,
        KismiOdendi = 2,
        TamOdendi = 3
    }

    public enum CustomerSegment
    {
        Standart = 1,
        VIP = 2
    }
}
