namespace HotelManagementSystem.Models
{
    /// <summary>
    /// Dream Kingdom Resort VIP konuklarını temsil eder.
    /// Kalıtım, Çok Biçimlilik (override GetDiscountRate ve GetProfileSummary) ve LSP örneğidir.
    /// </summary>
    public class VipCustomer : Customer
    {
        public string VipTierName { get; set; }
        public string ComplimentaryPerks { get; set; }
        public override CustomerSegment Segment => CustomerSegment.VIP;

        public VipCustomer(
            string firstName,
            string lastName,
            string phone,
            string email,
            string identityNo,
            string notes = "",
            string vipTierName = "Dream Kingdom Gold",
            string complimentaryPerks = "Ücretsiz VIP Transfer & Karşılama İkramı")
            : base(firstName, lastName, phone, email, identityNo, notes)
        {
            VipTierName = string.IsNullOrWhiteSpace(vipTierName) ? "Dream Kingdom Gold" : vipTierName.Trim();
            ComplimentaryPerks = string.IsNullOrWhiteSpace(complimentaryPerks)
                ? "Ücretsiz VIP Transfer & Karşılama İkramı"
                : complimentaryPerks.Trim();
        }

        /// <summary>
        /// VIP konuklar rezervasyon hesaplamasında polimorfik olarak %10 indirim alır.
        /// </summary>
        public override decimal GetDiscountRate() => 0.10m;

        public override string GetProfileSummary()
        {
            return $"[VIP - {VipTierName}] {FullName} | %10 İndirim | Ayrıcalık: {ComplimentaryPerks}";
        }
    }
}
