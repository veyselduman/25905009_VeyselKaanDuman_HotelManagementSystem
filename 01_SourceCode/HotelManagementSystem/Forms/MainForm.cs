using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Forms
{
    public class MainForm : Form
    {
        private readonly IActivityNotifier _notifier;
        private readonly Panel _contentPanel;
        private readonly Label _headerTitle;
        private readonly Label _statusBarLabel;
        private readonly Dictionary<string, (Button NavButton, UserControl View, string Title)> _modules = new();
        private string _activeKey;

        public MainForm(
            IRoomTypeService roomTypeService,
            IRoomService roomService,
            ICustomerService customerService,
            IReservationService reservationService,
            IStayService stayService,
            IPaymentService paymentService,
            IReportService reportService,
            IActivityNotifier notifier)
        {
            _notifier = notifier;

            Text = "Dream Kingdom Resort Boutique Hotel — Otel Rezervasyon ve Yönetim Sistemi";
            Size = new Size(1340, 820);
            MinimumSize = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeHelper.PageBg;
            Font = new Font("Segoe UI", 9.5f);

            // Sol Navigasyon Paneli
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = ThemeHelper.PrimaryDark
            };

            var brandPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 104,
                BackColor = Color.FromArgb(14, 38, 33),
                Padding = new Padding(16, 16, 12, 12)
            };

            var lblBrand = new Label
            {
                Text = "DREAM KINGDOM",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = ThemeHelper.AccentGold,
                Dock = DockStyle.Top,
                Height = 28
            };
            var lblSub = new Label
            {
                Text = "Resort Boutique Hotel\nMuğla • Doğa & Tepe Konsepti",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(205, 220, 214),
                Dock = DockStyle.Fill
            };
            brandPanel.Controls.Add(lblSub);
            brandPanel.Controls.Add(lblBrand);

            var navContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 12, 0, 12),
                AutoScroll = true
            };

            var footerLbl = new Label
            {
                Text = "BGY203 / YBS223 OOP Final\nVeysel Kaan Düman • 25905009",
                Dock = DockStyle.Bottom,
                Height = 46,
                ForeColor = Color.FromArgb(150, 175, 166),
                Font = new Font("Segoe UI", 8f),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(14, 38, 33)
            };

            sidebar.Controls.Add(navContainer);
            sidebar.Controls.Add(brandPanel);
            sidebar.Controls.Add(footerLbl);

            // Üst Başlık Barı
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                Padding = new Padding(22, 0, 22, 0)
            };
            var headerBorder = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = ThemeHelper.AccentGold };
            _headerTitle = new Label
            {
                Text = "Ana Sayfa (Dashboard)",
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                ForeColor = ThemeHelper.PrimaryDark,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 14, 0, 0)
            };
            _statusBarLabel = new Label
            {
                Text = "Sistem hazır • 13 Muğla ilçe odası aktif",
                Font = new Font("Segoe UI", 9f),
                ForeColor = ThemeHelper.TextMuted,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 18, 0, 0)
            };
            headerPanel.Controls.Add(_headerTitle);
            headerPanel.Controls.Add(_statusBarLabel);
            headerPanel.Controls.Add(headerBorder);

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                BackColor = ThemeHelper.PageBg
            };

            Controls.Add(_contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(sidebar);

            // 8 Modül Kaydı
            RegisterModule("dashboard", "  1. Ana Sayfa (Dashboard)", "Ana Sayfa — Tepe Konumlu Genel Bakış",
                new DashboardControl(reportService, roomService, roomTypeService, notifier), navContainer);
            RegisterModule("roomtypes", "  2. Oda Türü Yönetimi", "Oda Türü Yönetimi (4 Tepe Katmanı)",
                new RoomTypeControl(roomTypeService), navContainer);
            RegisterModule("rooms", "  3. Oda Yönetimi", "Oda Yönetimi (Muğla İlçeleri)",
                new RoomControl(roomService, roomTypeService), navContainer);
            RegisterModule("customers", "  4. Müşteri Yönetimi", "Müşteri Yönetimi (Standart & VIP)",
                new CustomerControl(customerService, roomService), navContainer);
            RegisterModule("reservations", "  5. Rezervasyon Yönetimi", "Rezervasyon ve Müsaitlik Yönetimi",
                new ReservationControl(reservationService, customerService, roomService, roomTypeService), navContainer);
            RegisterModule("checkinout", "  6. Check-in / Check-out", "Konaklama Giriş ve Çıkış İşlemleri",
                new CheckInOutControl(stayService, reservationService, customerService, roomService, roomTypeService, paymentService), navContainer);
            RegisterModule("payments", "  7. Ödeme / Ücret Takibi", "Ödeme ve Tahsilat Takibi",
                new PaymentControl(paymentService), navContainer);
            RegisterModule("reports", "  8. Raporlama", "Raporlama ve HTML Özet Çıktısı",
                new ReportControl(reportService, customerService, roomService), navContainer);

            // Özel Delegate/Event aboneliği
            _notifier.ActivityOccurred += OnHotelActivityOccurred;

            SwitchModule("dashboard");
        }

        private void RegisterModule(string key, string buttonText, string headerText, UserControl view, FlowLayoutPanel navContainer)
        {
            var btn = new Button
            {
                Text = buttonText,
                Width = 235,
                Height = 46,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeHelper.PrimaryDark,
                ForeColor = Color.FromArgb(230, 238, 234),
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Padding = new Padding(12, 0, 0, 0),
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = ThemeHelper.PrimaryMid }
            };
            btn.Click += (_, _) => SwitchModule(key);
            navContainer.Controls.Add(btn);

            view.Dock = DockStyle.Fill;
            _modules[key] = (btn, view, headerText);
        }

        private void SwitchModule(string key)
        {
            if (!_modules.TryGetValue(key, out var target)) return;

            _activeKey = key;
            foreach (var kv in _modules)
            {
                bool active = kv.Key == key;
                kv.Value.NavButton.BackColor = active ? ThemeHelper.PrimaryMid : ThemeHelper.PrimaryDark;
                kv.Value.NavButton.ForeColor = active ? ThemeHelper.AccentGold : Color.FromArgb(230, 238, 234);
                kv.Value.NavButton.Font = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);
            }

            _headerTitle.Text = target.Title;
            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(target.View);

            if (target.View is IRefreshableView refreshable)
                refreshable.RefreshData();
        }

        private void OnHotelActivityOccurred(object sender, ActivityEventArgs e)
        {
            if (IsDisposed) return;
            _statusBarLabel.Text = $"Son İşlem: {e.Entry}";
            if (_activeKey == "dashboard" && _modules["dashboard"].View is IRefreshableView dash)
                dash.RefreshData();
        }
    }
}
