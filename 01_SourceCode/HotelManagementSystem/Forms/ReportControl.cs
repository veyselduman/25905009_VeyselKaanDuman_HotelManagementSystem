using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 8: Raporlama (3 Farklı Dinamik LINQ Raporu + HTML Rapor Dışa Aktarma).
    /// </summary>
    public class ReportControl : UserControl, IRefreshableView
    {
        private readonly IReportService _reportService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;

        private readonly DateTimePicker _dtStart = new() { Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-7) };
        private readonly DateTimePicker _dtEnd = new() { Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(14) };
        private readonly DataGridView _gridDateReservations;
        private readonly DataGridView _gridRoomStatuses;
        private readonly DataGridView _gridRevenue;

        public ReportControl(IReportService reportService, ICustomerService customerService, IRoomService roomService)
        {
            _reportService = reportService;
            _customerService = customerService;
            _roomService = roomService;
            BackColor = ThemeHelper.PageBg;

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            // Filtre & HTML Dışa Aktarma Barı
            var barCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 8, 12, 8), Margin = new Padding(0, 0, 0, 10) };
            var barFlow = new FlowLayoutPanel { Dock = DockStyle.Fill };
            var btnRefresh = ThemeHelper.CreateActionButton("Raporları Güncelle", ThemeHelper.PrimaryMid, 150, 32);
            btnRefresh.Click += (_, _) => RefreshData();

            var btnExportHtml = ThemeHelper.CreateActionButton("HTML Rapor Dışa Aktar", ThemeHelper.AccentGold, 185, 32);
            btnExportHtml.Click += (_, _) => ExportHtml();

            barFlow.Controls.Add(new Label { Text = "Başlangıç:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
            barFlow.Controls.Add(_dtStart);
            barFlow.Controls.Add(new Label { Text = "Bitiş:", AutoSize = true, Padding = new Padding(8, 7, 0, 0) });
            barFlow.Controls.Add(_dtEnd);
            barFlow.Controls.Add(btnRefresh);
            barFlow.Controls.Add(btnExportHtml);
            barCard.Controls.Add(barFlow);

            // Rapor 1: Tarih Aralığına Göre Rezervasyonlar
            var r1Card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 10) };
            var r1Title = ThemeHelper.CreateSectionTitle("Rapor 1: Tarih Aralığına Göre Rezervasyonlar");
            r1Title.Dock = DockStyle.Top;
            r1Title.Height = 28;
            _gridDateReservations = ThemeHelper.CreateStyledGrid();
            r1Card.Controls.Add(_gridDateReservations);
            r1Card.Controls.Add(r1Title);

            // Alt Satır: Rapor 2 (Oda Durum Dağılımı) & Rapor 3 (Oda Türüne Göre Gelir Özeti)
            var bottomSplit = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));

            var r2Card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 10, 0) };
            var r2Title = ThemeHelper.CreateSectionTitle("Rapor 2: Oda Durum Dağılımı");
            r2Title.Dock = DockStyle.Top;
            r2Title.Height = 28;
            _gridRoomStatuses = ThemeHelper.CreateStyledGrid();
            r2Card.Controls.Add(_gridRoomStatuses);
            r2Card.Controls.Add(r2Title);

            var r3Card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            var r3Title = ThemeHelper.CreateSectionTitle("Rapor 3: Oda Türlerine Göre Gelir Özeti");
            r3Title.Dock = DockStyle.Top;
            r3Title.Height = 28;
            _gridRevenue = ThemeHelper.CreateStyledGrid();
            r3Card.Controls.Add(_gridRevenue);
            r3Card.Controls.Add(r3Title);

            bottomSplit.Controls.Add(r2Card, 0, 0);
            bottomSplit.Controls.Add(r3Card, 1, 0);

            mainLayout.Controls.Add(barCard, 0, 0);
            mainLayout.Controls.Add(r1Card, 0, 1);
            mainLayout.Controls.Add(bottomSplit, 0, 2);
            Controls.Add(mainLayout);
        }

        private void ExportHtml()
        {
            try
            {
                var customers = _customerService.GetAll().ToDictionary(c => c.Id, c => c.FullName);
                var rooms = _roomService.GetAll().ToDictionary(r => r.Id, r => r.DisplayTitle);

                string fileName = $"DreamKingdom_Rapor_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                string fullPath = Path.Combine(AppContext.BaseDirectory, fileName);

                HtmlReportExporter.ExportSummaryHtml(
                    fullPath,
                    _reportService.GetDashboardSummary(),
                    _reportService.GetRoomStatusDistribution(),
                    _reportService.GetRevenueByRoomType(),
                    _reportService.GetReservationsByDateRange(_dtStart.Value.Date, _dtEnd.Value.Date),
                    id => customers.TryGetValue(id, out var cn) ? cn : "-",
                    id => rooms.TryGetValue(id, out var rn) ? rn : "-",
                    _dtStart.Value.Date,
                    _dtEnd.Value.Date);

                ThemeHelper.ShowSuccess($"HTML rapor oluşturuldu:\n{fullPath}");
                Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ThemeHelper.ShowError($"HTML rapor dışa aktarılamadı: {ex.Message}");
            }
        }

        public void RefreshData()
        {
            var customers = _customerService.GetAll().ToDictionary(c => c.Id, c => c.FullName);
            var rooms = _roomService.GetAll().ToDictionary(r => r.Id, r => r.DisplayTitle);

            var r1 = _reportService.GetReservationsByDateRange(_dtStart.Value.Date, _dtEnd.Value.Date).Select(r => new
            {
                RezNo = $"#{r.Id}",
                Musteri = customers.TryGetValue(r.CustomerId, out var cn) ? cn : "-",
                Oda = rooms.TryGetValue(r.RoomId, out var rn) ? rn : "-",
                Giris = r.CheckInDate.ToString("dd.MM.yyyy"),
                Cikis = r.CheckOutDate.ToString("dd.MM.yyyy"),
                Gece = r.Nights,
                Tarife = r.PricingStrategyName,
                Tutar = $"{r.TotalAmount:N2} ₺",
                Durum = ValidationHelper.FormatReservationStatus(r.Status)
            }).ToList();
            _gridDateReservations.DataSource = r1;

            var r2 = _reportService.GetRoomStatusDistribution().Select(s => new
            {
                Durum = s.StatusName,
                OdaSayisi = s.RoomCount,
                Odalar = s.RoomNames
            }).ToList();
            _gridRoomStatuses.DataSource = r2;

            var r3 = _reportService.GetRevenueByRoomType().Select(rev => new
            {
                OdaTuru = rev.RoomTypeName,
                Kat = $"Kat {rev.TierLevel}",
                OdaSayisi = rev.RoomCount,
                Rezervasyon = rev.ReservationCount,
                TahsilEdilenGelir = $"{rev.TotalRevenue:N2} ₺"
            }).ToList();
            _gridRevenue.DataSource = r3;
        }
    }
}
