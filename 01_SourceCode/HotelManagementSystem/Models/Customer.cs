namespace HotelManagementSystem.Models
{
    /// <summary>
    /// Standart otel müşterisini temsil eder. Person soyut sınıfından kalıtım alır.
    /// </summary>
    public class Customer : Person
    {
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public virtual CustomerSegment Segment => CustomerSegment.Standart;

        public Customer(string firstName, string lastName, string phone, string email, string identityNo, string notes = "")
            : base(firstName, lastName, phone, email, identityNo)
        {
            Notes = notes?.Trim() ?? string.Empty;
        }

        public override string GetProfileSummary()
        {
            return $"[Standart Konuk] {FullName} | Tel: {Phone} | Kimlik/Pasaport: {IdentityNo}";
        }
    }
}
