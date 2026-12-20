using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers
{
    /// <summary>
    /// Delegate/Event tabanlı bildirim merkezi.
    /// İş kuralları servisleri olay yayınlar; ana form ve Dashboard abone olarak kendini anlık yeniler.
    /// </summary>
    public class ActivityNotifier : IActivityNotifier
    {
        private readonly List<ActivityLogEntry> _logs = new();

        public event HotelActivityEventHandler ActivityOccurred;

        public IReadOnlyList<ActivityLogEntry> GetRecentLogs(int count = 50)
        {
            return _logs.OrderByDescending(x => x.Timestamp).Take(count).ToList();
        }

        public void Publish(string category, string message)
        {
            var entry = new ActivityLogEntry(category, message);
            _logs.Add(entry);
            ActivityOccurred?.Invoke(this, new ActivityEventArgs(entry));
        }
    }
}
