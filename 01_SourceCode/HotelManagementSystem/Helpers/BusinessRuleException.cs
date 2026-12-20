namespace HotelManagementSystem.Helpers
{
    /// <summary>
    /// İş kuralları ihlal edildiğinde fırlatılan özel istisna sınıfı.
    /// Form katmanında try-catch ile yakalanıp kullanıcıya anlaşılır mesaj gösterilir.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
