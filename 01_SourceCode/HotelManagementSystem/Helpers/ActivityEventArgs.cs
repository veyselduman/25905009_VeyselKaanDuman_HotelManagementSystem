using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers
{
    public class ActivityEventArgs : EventArgs
    {
        public ActivityLogEntry Entry { get; }

        public ActivityEventArgs(ActivityLogEntry entry)
        {
            Entry = entry;
        }
    }
}
