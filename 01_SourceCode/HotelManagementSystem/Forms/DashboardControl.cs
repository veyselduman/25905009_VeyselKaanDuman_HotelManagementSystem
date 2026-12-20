using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 1: Dinamik KPI kartları + Dream Kingdom Resort 4 Katmanlı Tepe Haritası + Canlı İşlem Günlüğü.
    /// </summary>
    public class DashboardControl : UserControl, IRefreshableView
    {
        private readonly IReportService _reportService;
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly IActivityNotifier _notifier;

        private readonly Dictionary<string, Label> _kpiValues = new();
        private readonly FlowLayoutPanel _hillPanel;
        private readonly ListBox _logList;

        public DashboardControl(
            IReportService reportService,
            IRoomService roomService,
            IRoomTypeService roomTypeService,
            IActivityNotifier notifier)
        {
            _reportService = reportService;
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            _notifier = notifier;

            BackColor = ThemeHelper.PageBg;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Üst KPI Kartları (6 adet dinamik metrik)
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12)
            };
            for (int i = 0; i < 6; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66f));

            AddKpiCard(kpiGrid, 0, "total", "Toplam Oda", ThemeHelper.PrimaryDark);
            AddKpiCard(kpiGrid, 1, "avail", "Müsait Oda", ThemeHelper.StatusAvailable);
            AddKpiCard(kpiGrid, 2, "occ", "Dolu / Rezerve", ThemeHelper.StatusOccupied);
            AddKpiCard(kpiGrid, 3, "cust", "Toplam Müşteri", ThemeHelper.PrimaryMid);
            AddKpiCard(kpiGrid, 4, "res", "Aktif Rezervasyon", ThemeHelper.StatusReserved);
            AddKpiCard(kpiGrid, 5, "today", "Bugün Giriş / Çıkış", ThemeHelper.AccentGold);

            // Alt Alan: Sol = 4 Katmanlı Tepe Oda Haritası, Sağ = Canlı Event Günlüğü
            var bottomSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            var hillBox = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0) };
            var hillTitle = ThemeHelper.CreateSectionTitle("Dream Kingdom Tepe Yerleşimi (Zirveden Eteğe Muğla Odaları)");
            hillTitle.Dock = DockStyle.Top;
            hillTitle.Height = 30;

            _hillPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 6, 0, 0)
            };
            hillBox.Controls.Add(_hillPanel);
            hillBox.Controls.Add(hillTitle);

            var logBox = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            var logTitle = ThemeHelper.CreateSectionTitle("Canlı İşlem Günlüğü (Delegate / Event)");
            logTitle.Dock = DockStyle.Top;
            logTitle.Height = 30;

            _logList = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 8.8f),
                ForeColor = ThemeHelper.TextDark,
                BackColor = Color.FromArgb(249, 251, 249),
                IntegralHeight = false
            };
            logBox.Controls.Add(_logList);
            logBox.Controls.Add(logTitle);

            bottomSplit.Controls.Add(hillBox, 0, 0);
            bottomSplit.Controls.Add(logBox, 1, 0);

            mainLayout.Controls.Add(kpiGrid, 0, 0);
            mainLayout.Controls.Add(bottomSplit, 0, 1);
            Controls.Add(mainLayout);
        }

        private void AddKpiCard(TableLayoutPanel grid, int col, string key, string title, Color stripeColor)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(col == 0 ? 0 : 6, 0, col == 5 ? 0 : 6, 0),
                Padding = new Padding(12, 10, 10, 10)
            };
            var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = stripeColor };
            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = ThemeHelper.TextMuted,
                Padding = new Padding(8, 0, 0, 0)
            };
            var lblVal = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = ThemeHelper.PrimaryDark,
                Padding = new Padding(8, 4, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            grid.Controls.Add(card, col, 0);
            _kpiValues[key] = lblVal;
        }

        public void RefreshData()
        {
            var summary = _reportService.GetDashboardSummary();
            _kpiValues["total"].Text = summary.TotalRooms.ToString();
            _kpiValues["avail"].Text = summary.AvailableRooms.ToString();
            _kpiValues["occ"].Text = $"{summary.OccupiedRooms} / {summary.ReservedRooms}";
            _kpiValues["cust"].Text = summary.TotalCustomers.ToString();
            _kpiValues["res"].Text = summary.ActiveReservations.ToString();
            _kpiValues["today"].Text = $"{summary.TodayCheckIns} / {summary.TodayCheckOuts}";

            // 4 Katmanlı Tepe Haritası
            _hillPanel.SuspendLayout();
            _hillPanel.Controls.Clear();

            var roomTypes = _roomTypeService.GetAll().ToDictionary(x => x.Id);
            var groupedByFloor = _roomService.GetAll()
                .GroupBy(r => r.FloorLevel)
                .OrderByDescending(g => g.Key);

            foreach (var floorGroup in groupedByFloor)
            {
                var firstType = roomTypes.TryGetValue(floorGroup.First().RoomTypeId, out var rt) ? rt : null;
                string tierHeader = firstType != null
                    ? $"KAT {floorGroup.Key} — {firstType.TypeName} ({firstType.ElevationDescription})"
                    : $"KAT {floorGroup.Key}";

                var floorLabel = new Label
                {
                    Text = tierHeader,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = ThemeHelper.PrimaryDark,
                    AutoSize = true,
                    Margin = new Padding(2, 8, 0, 4)
                };
                _hillPanel.Controls.Add(floorLabel);

                var rowFlow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    WrapContents = true,
                    MaximumSize = new Size(640, 0),
                    Margin = new Padding(0, 0, 0, 6)
                };

                foreach (var room in floorGroup.OrderBy(r => r.RoomNumber))
                {
                    var badgeColor = ThemeHelper.GetRoomStatusColor(room.Status);
                    var roomCard = new Panel
                    {
                        Width = 148,
                        Height = 76,
                        BackColor = Color.FromArgb(248, 250, 248),
                        Margin = new Padding(0, 0, 8, 8),
                        Padding = new Padding(8)
                    };
                    var topBar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = badgeColor };
                    var lblName = new Label
                    {
                        Text = $"{room.RoomNumber} {room.DistrictName}",
                        Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                        ForeColor = ThemeHelper.PrimaryDark,
                        Dock = DockStyle.Top,
                        Height = 22
                    };
                    var lblRate = new Label
                    {
                        Text = $"{room.NightlyRate:N0} ₺ • {room.Capacity} Kişi",
                        Font = new Font("Segoe UI", 8.2f),
                        ForeColor = ThemeHelper.TextMuted,
                        Dock = DockStyle.Top,
                        Height = 18
                    };
                    var lblStatus = new Label
                    {
                        Text = ValidationHelper.FormatRoomStatus(room.Status),
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        ForeColor = badgeColor,
                        Dock = DockStyle.Bottom,
                        Height = 18
                    };

                    roomCard.Controls.Add(lblStatus);
                    roomCard.Controls.Add(lblRate);
                    roomCard.Controls.Add(lblName);
                    roomCard.Controls.Add(topBar);
                    rowFlow.Controls.Add(roomCard);
                }

                _hillPanel.Controls.Add(rowFlow);
            }
            _hillPanel.ResumeLayout();

            // Canlı İşlem Günlüğü
            _logList.Items.Clear();
            foreach (var log in _notifier.GetRecentLogs(40))
                _logList.Items.Add(log.ToString());
        }
    }
}
