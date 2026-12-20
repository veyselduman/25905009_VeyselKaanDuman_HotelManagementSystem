using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers
{
    public static class SeedDataLoader
    {
        public static void Load(
            IRoomTypeService roomTypeService,
            IRoomService roomService,
            ICustomerService customerService,
            IReservationService reservationService,
            IStayService stayService,
            IPaymentService paymentService)
        {
            // 1) 4 Katmanlı Oda Türleri (Tepenin eteğinden zirvesine)
            var gardenType = roomTypeService.Add(new RoomType(
                "Bahçe Giriş (Ekonomik)",
                RoomTier.GardenEntry,
                "Kat 1 – Tepe Başlangıç / Giriş Kotu",
                3200m,
                "Tepenin başlangıç katında, doğa içinde ekonomik konaklama. Manzara ve odaya kahvaltı dahil değildir.",
                hasInfinityPool: false, hasStandardPool: false, hasJacuzzi: false,
                hasAirConditioning: true, hasScenicView: false, hasBreakfastIncluded: false));

            var hillsideType = roomTypeService.Add(new RoomType(
                "Yamaç Konfor (Orta-Üst)",
                RoomTier.HillsideComfort,
                "Kat 2 – Tepe Orta Yamaç Kotu",
                6400m,
                "Tepenin orta kesiminde konumlanan, havuz, jakuzi, klima ve doğa manzaralı konforlu odalar.",
                hasInfinityPool: false, hasStandardPool: true, hasJacuzzi: true,
                hasAirConditioning: true, hasScenicView: true, hasBreakfastIncluded: true));

            var vipType = roomTypeService.Add(new RoomType(
                "VIP Teras Süit",
                RoomTier.VipTerrace,
                "Kat 3 – Üst Teras Kotu",
                11500m,
                "Zirvenin hemen altında, üst düzey donanım, özel havuz, jakuzi, geniş teras ve odaya kahvaltı ayrıcalığı.",
                hasInfinityPool: false, hasStandardPool: true, hasJacuzzi: true,
                hasAirConditioning: true, hasScenicView: true, hasBreakfastIncluded: true));

            var royalType = roomTypeService.Add(new RoomType(
                "Zirve Kral Dairesi (Summit Royal)",
                RoomTier.SummitRoyal,
                "Kat 4 – Tepenin En Zirvesi",
                19500m,
                "Tepenin en üstünde sonsuzluk havuzu, 360° panoramik Muğla doğa & deniz manzarası, jakuzi, şömine ve sınırsız VIP servis.",
                hasInfinityPool: true, hasStandardPool: true, hasJacuzzi: true,
                hasAirConditioning: true, hasScenicView: true, hasBreakfastIncluded: true));

            // 2) Muğla'nın 13 İlçesi = 13 Özgün Butik Oda
            var bodrum = roomService.Add(new Room("401", "Bodrum", royalType.Id, 4, 4, 19500m, RoomStatus.Musait, "Sonsuzluk havuzlu zirve kral dairesi"));

            var fethiye = roomService.Add(new Room("301", "Fethiye", vipType.Id, 3, 3, 12000m, RoomStatus.Musait, "Özel teraslı VIP süit, gün batımı cephesi"));
            var marmaris = roomService.Add(new Room("302", "Marmaris", vipType.Id, 3, 3, 11800m, RoomStatus.Musait, "Çam ormanı ve körfez manzaralı VIP süit"));
            var datca = roomService.Add(new Room("303", "Datça", vipType.Id, 3, 2, 11500m, RoomStatus.Musait, "Badem bahçesi ve deniz esintili VIP süit"));
            var koycegiz = roomService.Add(new Room("304", "Köyceğiz", vipType.Id, 3, 3, 11200m, RoomStatus.Musait, "Sakin göl ve vadi manzaralı VIP süit"));

            var milas = roomService.Add(new Room("201", "Milas", hillsideType.Id, 2, 3, 6600m, RoomStatus.Musait, "Zeytinlik cepheli, havuz & jakuzili oda"));
            var seydikemer = roomService.Add(new Room("202", "Seydikemer", hillsideType.Id, 2, 3, 6400m, RoomStatus.Musait, "Kanyon esintili, jakuzili yamaç odası"));
            var ortaca = roomService.Add(new Room("203", "Ortaca", hillsideType.Id, 2, 2, 6200m, RoomStatus.Musait, "Narenciye bahçesi cepheli yamaç odası"));
            var dalaman = roomService.Add(new Room("204", "Dalaman", hillsideType.Id, 2, 2, 6500m, RoomStatus.Bakimda, "Sezonluk jakuzi bakımında"));

            var mentese = roomService.Add(new Room("101", "Menteşe", gardenType.Id, 1, 2, 3400m, RoomStatus.Musait, "Giriş katı ekonomik oda (kahvaltı opsiyonel)"));
            var yatagan = roomService.Add(new Room("102", "Yatağan", gardenType.Id, 1, 2, 3200m, RoomStatus.Musait, "Giriş katı ekonomik oda (kahvaltı opsiyonel)"));
            var ula = roomService.Add(new Room("103", "Ula", gardenType.Id, 1, 2, 3300m, RoomStatus.Musait, "Giriş katı ekonomik oda (kahvaltı opsiyonel)"));
            var kavaklidere = roomService.Add(new Room("104", "Kavaklıdere", gardenType.Id, 1, 2, 3100m, RoomStatus.Musait, "Giriş katı ekonomik oda (kahvaltı opsiyonel)"));

            // 3) Örnek Müşteriler
            var c1 = customerService.Add(new VipCustomer("Selin", "Karahan", "05324102211", "selin.karahan@mail.com", "18429011234", "Balayı misafiri", "Dream Kingdom Platinum", "VIP Transfer + Şampanya Karşılama"));
            var c2 = customerService.Add(new VipCustomer("Emre", "Aydın", "05337894560", "emre.aydin@mail.com", "29541088712", "Sürekli VIP konuk", "Dream Kingdom Gold", "Ücretsiz Geç Check-Out"));
            var c3 = customerService.Add(new Customer("Zeynep", "Demir", "05426123388", "zeynep.demir@mail.com", "36712044519", "Doğa yürüyüşü meraklısı"));
            var c4 = customerService.Add(new Customer("Burak", "Yılmaz", "05559011425", "burak.yilmaz@mail.com", "41209877654", "Sessiz oda tercih ediyor"));
            var c5 = customerService.Add(new Customer("Elif", "Şahin", "05063217790", "elif.sahin@mail.com", "U4829103", "Pasaportlu misafir"));

            var today = DateTime.Today;

            // 4) Örnek Rezervasyonlar, Konaklamalar ve Ödemeler
            var resBodrum = reservationService.CreateReservation(c1.Id, bodrum.Id, today, today.AddDays(3), 2);
            stayService.CheckIn(resBodrum.Id);
            paymentService.RecordPayment(resBodrum.Id, 25000m, PaymentMethod.KrediKarti, "Ön ödeme (kapora)", cardNumber: "4532015112830366", cvv: "482");

            var resMilas = reservationService.CreateReservation(c3.Id, milas.Id, today.AddDays(-1), today.AddDays(2), 2);
            stayService.CheckIn(resMilas.Id);
            paymentService.RecordPayment(resMilas.Id, resMilas.TotalAmount, PaymentMethod.HavaleEFT, "Tam konaklama ödemesi", accountNumber: "102938475610");

            var resFethiye = reservationService.CreateReservation(c2.Id, fethiye.Id, today, today.AddDays(4), 2);
            paymentService.RecordPayment(resFethiye.Id, 15000m, PaymentMethod.KrediKarti, "Rezervasyon ön ödemesi", cardNumber: "5425233430109903", cvv: "719");

            // 1 Haftalık (7 gece) %10 indirimli rezervasyon örneği
            reservationService.CreateReservation(c4.Id, mentese.Id, today.AddDays(1), today.AddDays(8), 2);

            var resMarmaris = reservationService.CreateReservation(c5.Id, marmaris.Id, today.AddDays(2), today.AddDays(5), 2);
            paymentService.RecordPayment(resMarmaris.Id, resMarmaris.TotalAmount, PaymentMethod.Nakit, "Elden peşin tahsilat");
        }
    }
}
