using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    public interface IRefreshableView
    {
        void RefreshData();
    }

    /// <summary>
    /// Dream Kingdom Resort Boutique Hotel ortak görsel tema yardımcısı.
    /// </summary>
    public static class ThemeHelper
    {
        public static readonly Color PrimaryDark = Color.FromArgb(19, 50, 43);      // Koyu Orman Yeşili
        public static readonly Color PrimaryMid = Color.FromArgb(30, 77, 64);       // Çam Yeşili
        public static readonly Color AccentGold = Color.FromArgb(197, 155, 67);     // Altın Vurgu
        public static readonly Color PageBg = Color.FromArgb(244, 246, 244);        // Açık Doğa Zemini
        public static readonly Color CardBg = Color.White;
        public static readonly Color TextDark = Color.FromArgb(31, 42, 36);
        public static readonly Color TextMuted = Color.FromArgb(95, 112, 102);

        public static readonly Color StatusAvailable = Color.FromArgb(46, 125, 50);
        public static readonly Color StatusReserved = Color.FromArgb(217, 119, 6);
        public static readonly Color StatusOccupied = Color.FromArgb(198, 40, 40);
        public static readonly Color StatusMaintenance = Color.FromArgb(100, 116, 139);

        public static Color GetRoomStatusColor(RoomStatus status) => status switch
        {
            RoomStatus.Musait => StatusAvailable,
            RoomStatus.Rezerve => StatusReserved,
            RoomStatus.Dolu => StatusOccupied,
            RoomStatus.Bakimda => StatusMaintenance,
            _ => TextMuted
        };

        public static Button CreateActionButton(string text, Color backColor, int width = 130, int height = 34)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = height,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        public static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 32 },
                GridColor = Color.FromArgb(230, 236, 232)
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 238, 232);
            grid.DefaultCellStyle.SelectionForeColor = PrimaryDark;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 249);

            return grid;
        }

        public static Label CreateSectionTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = PrimaryDark,
                AutoSize = true
            };
        }

        public static void ShowError(string message) =>
            MessageBox.Show(message, "Dream Kingdom Resort - Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void ShowSuccess(string message) =>
            MessageBox.Show(message, "Dream Kingdom Resort - Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
