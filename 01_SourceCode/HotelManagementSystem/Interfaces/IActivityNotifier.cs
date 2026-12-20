using HotelManagementSystem.Helpers;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces
{
    /// <summary>
    /// Özel Delegate tanımı: Otel içi kritik olayları (rezervasyon, check-in/out, ödeme vb.) yayınlar.
    /// </summary>
    public delegate void HotelActivityEventHandler(object sender, ActivityEventArgs e);

    public interface IActivityNotifier
    {
        event HotelActivityEventHandler ActivityOccurred;
        IReadOnlyList<ActivityLogEntry> GetRecentLogs(int count = 50);
        void Publish(string category, string message);
    }
}
