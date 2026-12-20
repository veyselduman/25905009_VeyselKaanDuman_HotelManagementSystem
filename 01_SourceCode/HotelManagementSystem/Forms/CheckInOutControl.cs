using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 6: Check-in / Check-out ve Ek Hizmet (Kahvaltı/Spa vb.) Yönetimi.
    /// </summary>
    public class CheckInOutControl : UserControl, IRefreshableView
    {
        private readonly IStayService _stayService;
        private readonly IReservationService _reservationService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly IPaymentService _paymentService;

        private readonly DataGridView _gridPending;
        private readonly DataGridView _gridActiveStays;
        private readonly NumericUpDown _numExtra = new() { Width = 120, Minimum = 50, Maximum = 50000, Increment = 100, Value = 450 };
        private readonly TextBox _txtExtraNote = new() { Width = 180, Text = "Odaya Kahvaltı" };
        private readonly ComboBox _cmbPostStatus = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label _lblStayDetail = new() { AutoSize = true, ForeColor = ThemeHelper.PrimaryDark, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };

        public CheckInOutControl(
            IStayService stayService,
            IReservationService reservationService,
            ICustomerService customerService,
            IRoomService roomService,
            IRoomTypeService roomTypeService,
            IPaymentService paymentService)
        {
            _stayService = stayService;
            _reservationService = reservationService;
            _customerService = customerService;
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            _paymentService = paymentService;
            BackColor = ThemeHelper.PageBg;

            _cmbPostStatus.Items.Add(RoomStatus.Musait);
            _cmbPostStatus.Items.Add(RoomStatus.Bakimda);
            _cmbPostStatus.SelectedIndex = 0;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 54));

            // Üst Kart: Check-In Bekleyen Rezervasyonlar
            var topCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 12) };
            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            var btnCheckIn = ThemeHelper.CreateActionButton("Seçili Rezervasyona Check-In Yap", ThemeHelper.StatusAvailable, 250, 32);
            btnCheckIn.Click += (_, _) => ExecuteSafe(() =>
            {
                if (_gridPending.CurrentRow?.DataBoundItem == null)
                    throw new BusinessRuleException("Check-in için onaylı bir rezervasyon seçiniz.");
                int resId = (int)_gridPending.CurrentRow.Cells["RezId"].Value;
                _stayService.CheckIn(resId);
                ThemeHelper.ShowSuccess($"Rezervasyon #{resId} için check-in tamamlandı. Oda 'Dolu' durumuna alındı.");
                RefreshData();
            });
            topBar.Controls.Add(ThemeHelper.CreateSectionTitle("Check-In Bekleyen Onaylı Rezervasyonlar"));
            topBar.Controls.Add(btnCheckIn);

            _gridPending = ThemeHelper.CreateStyledGrid();
            topCard.Controls.Add(_gridPending);
            topCard.Controls.Add(topBar);

            // Alt Kart: Aktif Konaklamalar + Ek Ücret + Check-Out
            var bottomCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            var bottomTop = new Panel { Dock = DockStyle.Top, Height = 76 };

            var titleRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 32 };
            titleRow.Controls.Add(ThemeHelper.CreateSectionTitle("Aktif Konaklamalar & Check-Out"));
            titleRow.Controls.Add(_lblStayDetail);

            var actionRow = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            var btnAddExtra = ThemeHelper.CreateActionButton("Ek Ücret Ekle", ThemeHelper.AccentGold, 120, 32);
            btnAddExtra.Click += (_, _) => ExecuteSafe(() =>
            {
                if (_gridActiveStays.CurrentRow?.DataBoundItem == null)
                    throw new BusinessRuleException("Ek ücret eklemek için aktif bir konaklama seçiniz.");
                int stayId = (int)_gridActiveStays.CurrentRow.Cells["StayId"].Value;
                _stayService.AddExtraCharge(stayId, _numExtra.Value, _txtExtraNote.Text);
                ThemeHelper.ShowSuccess("Ek hizmet ücreti konaklamaya eklendi.");
                RefreshData();
            });

            var btnCheckOut = ThemeHelper.CreateActionButton("Check-Out Tamamla", ThemeHelper.StatusOccupied, 160, 32);
            btnCheckOut.Click += (_, _) => ExecuteSafe(() =>
            {
                if (_gridActiveStays.CurrentRow?.DataBoundItem == null)
                    throw new BusinessRuleException("Check-out için aktif bir konaklama seçiniz.");
                int stayId = (int)_gridActiveStays.CurrentRow.Cells["StayId"].Value;
                int resId = (int)_gridActiveStays.CurrentRow.Cells["RezId"].Value;
                var summary = _paymentService.GetPaymentSummary(resId);
                var targetStatus = (RoomStatus)_cmbPostStatus.SelectedItem;

                _stayService.CheckOut(stayId, targetStatus);
                ThemeHelper.ShowSuccess(
                    $"Check-Out tamamlandı!\n" +
                    $"Toplam Tutar (Ek Ücret Dahil): {summary.GrandTotal:N2} ₺\n" +
                    $"Ödenen: {summary.PaidAmount:N2} ₺ | Kalan: {summary.RemainingAmount:N2} ₺\n" +
                    $"Oda Durumu: {ValidationHelper.FormatRoomStatus(targetStatus)}");
                RefreshData();
            });

            actionRow.Controls.Add(new Label { Text = "Ek Ücret (₺):", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
            actionRow.Controls.Add(_numExtra);
            actionRow.Controls.Add(new Label { Text = "Açıklama:", AutoSize = true, Padding = new Padding(6, 7, 0, 0) });
            actionRow.Controls.Add(_txtExtraNote);
            actionRow.Controls.Add(btnAddExtra);
            actionRow.Controls.Add(new Label { Text = "Çıkış Sonrası Oda:", AutoSize = true, Padding = new Padding(12, 7, 0, 0) });
            actionRow.Controls.Add(_cmbPostStatus);
            actionRow.Controls.Add(btnCheckOut);

            bottomTop.Controls.Add(titleRow);
            bottomTop.Controls.Add(actionRow);

            _gridActiveStays = ThemeHelper.CreateStyledGrid();
            _gridActiveStays.SelectionChanged += (_, _) => UpdateSelectedStayInfo();

            bottomCard.Controls.Add(_gridActiveStays);
            bottomCard.Controls.Add(bottomTop);

            layout.Controls.Add(topCard, 0, 0);
            layout.Controls.Add(bottomCard, 0, 1);
            Controls.Add(layout);
        }

        private void UpdateSelectedStayInfo()
        {
            if (_gridActiveStays.CurrentRow?.DataBoundItem == null)
            {
                _lblStayDetail.Text = "";
                return;
            }
            int resId = (int)_gridActiveStays.CurrentRow.Cells["RezId"].Value;
            var summary = _paymentService.GetPaymentSummary(resId);
            _lblStayDetail.Text = $"  |  Seçili Toplam: {summary.GrandTotal:N0} ₺ (Ödenen: {summary.PaidAmount:N0} ₺, Kalan: {summary.RemainingAmount:N0} ₺)";
        }

        public void RefreshData()
        {
            var customers = _customerService.GetAll().ToDictionary(c => c.Id, c => c.FullName);
            var rooms = _roomService.GetAll().ToDictionary(r => r.Id);
            var types = _roomTypeService.GetAll().ToDictionary(t => t.Id);

            var pending = _reservationService.GetAll()
                .Where(r => r.Status == ReservationStatus.Onaylandi)
                .Select(r => new
                {
                    RezId = r.Id,
                    Musteri = customers.TryGetValue(r.CustomerId, out var cn) ? cn : "-",
                    Oda = rooms.TryGetValue(r.RoomId, out var rm) ? rm.DisplayTitle : "-",
                    Giris = r.CheckInDate.ToString("dd.MM.yyyy"),
                    Cikis = r.CheckOutDate.ToString("dd.MM.yyyy"),
                    Kisi = r.GuestCount,
                    Tutar = $"{r.TotalAmount:N0} ₺"
                }).ToList();
            _gridPending.DataSource = pending;

            var active = _stayService.GetActiveStays().Select(s =>
            {
                var summary = _paymentService.GetPaymentSummary(s.ReservationId);
                string kahvaltiNotu = "-";
                if (rooms.TryGetValue(s.RoomId, out var rm) && types.TryGetValue(rm.RoomTypeId, out var rt))
                    kahvaltiNotu = rt.HasBreakfastIncluded ? "Kahvaltı Dahil" : "Kahvaltı Hariç";

                return new
                {
                    StayId = s.Id,
                    RezId = s.ReservationId,
                    Musteri = summary.CustomerName,
                    Oda = summary.RoomDisplay,
                    OdaOzelligi = kahvaltiNotu,
                    GirisZamani = s.ActualCheckIn.ToString("dd.MM.yyyy HH:mm"),
                    EkUcret = $"{s.ExtraCharges:N0} ₺",
                    GenelToplam = $"{summary.GrandTotal:N0} ₺",
                    KalanBorc = $"{summary.RemainingAmount:N0} ₺"
                };
            }).ToList();
            _gridActiveStays.DataSource = active;
            UpdateSelectedStayInfo();
        }

        private static void ExecuteSafe(Action action)
        {
            try { action(); }
            catch (BusinessRuleException ex) { ThemeHelper.ShowError(ex.Message); }
            catch (Exception ex) { ThemeHelper.ShowError($"Beklenmeyen hata: {ex.Message}"); }
        }
    }
}
