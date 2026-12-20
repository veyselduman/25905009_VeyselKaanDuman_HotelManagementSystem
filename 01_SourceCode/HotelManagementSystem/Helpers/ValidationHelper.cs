using System.Text.RegularExpressions;

namespace HotelManagementSystem.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidPersonName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            string trimmed = name.Trim();
            if (trimmed.Length < 2) return false;
            // Yalnızca harf (Türkçe karakterler dahil) ve boşluk kabul edilir; sayı ve noktalama yasaktır.
            return trimmed.All(c => char.IsLetter(c) || c == ' ');
        }

        public static bool IsValidRoomName(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName)) return false;
            string trimmed = roomName.Trim();
            if (trimmed.Length < 2) return false;
            // Oda adında sayı ve noktalama işareti yasaktır.
            return trimmed.All(c => char.IsLetter(c) || c == ' ');
        }

        public static bool IsValidRoomNumber(string roomNumber)
        {
            if (string.IsNullOrWhiteSpace(roomNumber)) return false;
            string trimmed = roomNumber.Trim();
            return trimmed.Length >= 1 && trimmed.Length <= 6 && trimmed.All(char.IsDigit);
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            var digits = Regex.Replace(phone, @"\D", "");
            return digits.Length >= 10 && digits.Length <= 15;
        }

        public static bool IsValidIdentityOrPassport(string identityNo)
        {
            if (string.IsNullOrWhiteSpace(identityNo)) return false;
            var trimmed = identityNo.Trim();
            // Sadece harf ve rakam, noktalama işareti yok
            return trimmed.Length >= 6 && trimmed.Length <= 20 && trimmed.All(char.IsLetterOrDigit);
        }

        public static bool IsValidCardNumber(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber)) return false;
            string digits = Regex.Replace(cardNumber, @"\s+", "");
            if (digits.Length != 16 || !digits.All(char.IsDigit))
                return false;
            // Aynı sayılardan oluşamaz (ör. 1111111111111111 yasak)
            return digits.Distinct().Count() > 1;
        }

        public static bool IsValidCvv(string cvv)
        {
            if (string.IsNullOrWhiteSpace(cvv)) return false;
            string trimmed = cvv.Trim();
            return trimmed.Length == 3 && trimmed.All(char.IsDigit);
        }

        public static bool IsValidAccountNumber(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber)) return false;
            string digits = Regex.Replace(accountNumber, @"\s+", "");
            if (digits.Length < 10 || digits.Length > 26 || !digits.All(char.IsDigit))
                return false;
            // Tüm rakamları aynı olamaz
            return digits.Distinct().Count() > 1;
        }

        public static string MaskCardNumber(string cardNumber)
        {
            string digits = Regex.Replace(cardNumber ?? "", @"\D", "");
            if (digits.Length < 4) return "****";
            return $"**** **** **** {digits[^4..]}";
        }

        public static string FormatRoomStatus(Models.RoomStatus status) => status switch
        {
            Models.RoomStatus.Musait => "Müsait",
            Models.RoomStatus.Rezerve => "Rezerve",
            Models.RoomStatus.Dolu => "Dolu",
            Models.RoomStatus.Bakimda => "Bakımda",
            _ => status.ToString()
        };

        public static string FormatReservationStatus(Models.ReservationStatus status) => status switch
        {
            Models.ReservationStatus.Onaylandi => "Onaylandı",
            Models.ReservationStatus.GirisYapildi => "Giriş Yapıldı",
            Models.ReservationStatus.Tamamlandi => "Tamamlandı",
            Models.ReservationStatus.IptalEdildi => "İptal Edildi",
            _ => status.ToString()
        };

        public static string FormatPaymentStatus(Models.PaymentStatus status) => status switch
        {
            Models.PaymentStatus.Odenmedi => "Ödenmedi",
            Models.PaymentStatus.KismiOdendi => "Kısmi Ödendi",
            Models.PaymentStatus.TamOdendi => "Tam Ödendi",
            _ => status.ToString()
        };

        public static string FormatPaymentMethod(Models.PaymentMethod method) => method switch
        {
            Models.PaymentMethod.Nakit => "Nakit (Elden Ödeme)",
            Models.PaymentMethod.KrediKarti => "Kredi Kartı",
            Models.PaymentMethod.HavaleEFT => "Hesaptan Gönderme (Havale/EFT)",
            _ => method.ToString()
        };
    }
}
