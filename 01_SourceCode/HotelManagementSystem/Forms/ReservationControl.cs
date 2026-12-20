using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 5: Rezervasyon Yönetimi (Müsaitlik kontrolü, çakışma engeli, polimorfik ücret hesabı, iptal).
    /// </summary>
    public class ReservationControl : UserControl, IRefreshableView
    {
        private readonly IReservationService _reservationService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;

        private readonly DataGridView _grid;
        private readonly TextBox _txtSearch = new() { Width = 200, PlaceholderText = "Müşteri, oda veya #ID ara..." };
        private readonly ComboBox _cmbCustomer = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker _dtCheckIn = new() { Width = 260, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        private readonly DateTimePicker _dtCheckOut = new() { Width = 260, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(2) };
        private readonly NumericUpDown _numGuests = new() { Width = 260, Minimum = 1, Maximum = 10, Value = 2 };
        private readonly ComboBox _cmbAvailableRooms = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label _lblPricePreview = new()
        {
            Width = 260,
            Height = 86,
            BackColor = Color.FromArgb(245, 249, 246),
            ForeColor = ThemeHelper.PrimaryDark,
            Font = new Font("Segoe UI", 9f),
            Padding = new Padding(8),
            Text = "Uygun oda seçildiğinde ücret hesaplanır."
        };

        public ReservationControl(
            IReservationService reservationService,
            ICustomerService customerService,
            IRoomService roomService,
            IRoomTypeService roomTypeService)
        {
            _reservationService = reservationService;
            _customerService = customerService;
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            BackColor = ThemeHelper.PageBg;

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));

            var leftCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0) };
            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            var btnCancel = ThemeHelper.CreateActionButton("Seçili Rezervasyonu İptal Et", ThemeHelper.StatusOccupied, 210, 32);
            btnCancel.Click += (_, _) => ExecuteSafe(() =>
            {
                if (_grid.CurrentRow?.DataBoundItem == null)
                    throw new BusinessRuleException("İptal etmek için tablodan bir rezervasyon seçiniz.");
                int id = (int)_grid.CurrentRow.Cells["Id"].Value;
                _reservationService.CancelReservation(id);
                ThemeHelper.ShowSuccess($"Rezervasyon #{id} iptal edildi.");
                RefreshData();
            });
            _txtSearch.TextChanged += (_, _) => LoadGrid();
            topBar.Controls.AddRange(new Control[] { _txtSearch, btnCancel });

            _grid = ThemeHelper.CreateStyledGrid();
            leftCard.Controls.Add(_grid);
            leftCard.Controls.Add(topBar);

            var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), AutoScroll = true };
            var formFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

            formFlow.Controls.Add(ThemeHelper.CreateSectionTitle("Yeni Rezervasyon Oluştur"));
            AddField(formFlow, "1. Müşteri Seçimi:", _cmbCustomer);
            AddField(formFlow, "2. Giriş Tarihi:", _dtCheckIn);
            AddField(formFlow, "3. Çıkış Tarihi:", _dtCheckOut);
            AddField(formFlow, "4. Konuk Sayısı:", _numGuests);

            var btnFindRooms = ThemeHelper.CreateActionButton("Müsait Odaları Getir", ThemeHelper.PrimaryMid, 260, 34);
            btnFindRooms.Margin = new Padding(0, 10, 0, 4);
            btnFindRooms.Click += (_, _) => ExecuteSafe(LoadAvailableRooms);
            formFlow.Controls.Add(btnFindRooms);

            AddField(formFlow, "5. Uygun Odalar (Tarih & Kapasiteye Göre):", _cmbAvailableRooms);
            _lblPricePreview.Margin = new Padding(0, 10, 0, 10);
            formFlow.Controls.Add(_lblPricePreview);

            var btnCreate = ThemeHelper.CreateActionButton("Rezervasyonu Onayla", ThemeHelper.StatusAvailable, 260, 38);
            btnCreate.Click += (_, _) => ExecuteSafe(() =>
            {
                if (_cmbCustomer.SelectedItem is not Customer customer)
                    throw new BusinessRuleException("Lütfen bir müşteri seçiniz.");
                if (_cmbAvailableRooms.SelectedItem is not Room room)
                    throw new BusinessRuleException("Lütfen önce 'Müsait Odaları Getir' ile uygun bir oda seçiniz.");

                var created = _reservationService.CreateReservation(
                    customer.Id,
                    room.Id,
                    _dtCheckIn.Value.Date,
                    _dtCheckOut.Value.Date,
                    (int)_numGuests.Value);

                ThemeHelper.ShowSuccess($"Rezervasyon #{created.Id} onaylandı!\nOda: {room.DisplayTitle}\nToplam: {created.TotalAmount:N2} ₺");
                RefreshData();
            });
            formFlow.Controls.Add(btnCreate);

            _cmbCustomer.SelectedIndexChanged += (_, _) => UpdatePricePreview();
            _cmbAvailableRooms.SelectedIndexChanged += (_, _) => UpdatePricePreview();
            _dtCheckIn.ValueChanged += (_, _) => UpdatePricePreview();
            _dtCheckOut.ValueChanged += (_, _) => UpdatePricePreview();

            rightCard.Controls.Add(formFlow);
            split.Controls.Add(leftCard, 0, 0);
            split.Controls.Add(rightCard, 1, 0);
            Controls.Add(split);
        }

        private void AddField(FlowLayoutPanel panel, string label, Control input)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 0, 2), ForeColor = ThemeHelper.TextMuted });
            panel.Controls.Add(input);
        }

        private void LoadAvailableRooms()
        {
            var rooms = _reservationService.GetAvailableRooms(_dtCheckIn.Value.Date, _dtCheckOut.Value.Date, (int)_numGuests.Value);
            _cmbAvailableRooms.DataSource = null;
            _cmbAvailableRooms.DataSource = rooms;
            if (!rooms.Any())
                _lblPricePreview.Text = "Seçilen tarih ve konuk sayısı için uygun oda bulunamadı.";
            else
                UpdatePricePreview();
        }

        private void UpdatePricePreview()
        {
            if (_cmbAvailableRooms.SelectedItem is not Room room || _cmbCustomer.SelectedItem is not Customer customer)
                return;

            if (_dtCheckOut.Value.Date <= _dtCheckIn.Value.Date)
            {
                _lblPricePreview.Text = "Uyarı: Çıkış tarihi giriş tarihinden sonra olmalıdır.";
                return;
            }

            try
            {
                decimal total = _reservationService.PreviewPrice(
                    room.Id, customer.Id, _dtCheckIn.Value.Date, _dtCheckOut.Value.Date,
                    out decimal baseAmount, out decimal discount, out string strategyName);

                var rt = _roomTypeService.GetById(room.RoomTypeId);
                int nights = (_dtCheckOut.Value.Date - _dtCheckIn.Value.Date).Days;
                string kahvalti = rt != null && rt.HasBreakfastIncluded ? "Odaya Kahvaltı Dahil" : "Kahvaltı Hariç (Ek Ücretli)";

                _lblPricePreview.Text =
                    $"Tarife: {strategyName}\n" +
                    $"{nights} gece × {room.NightlyRate:N0} ₺ = {baseAmount:N0} ₺ | İndirim: -{discount:N0} ₺\n" +
                    $"NET TOPLAM: {total:N2} ₺  ({kahvalti})";
            }
            catch (Exception ex)
            {
                _lblPricePreview.Text = ex.Message;
            }
        }

        public void RefreshData()
        {
            _cmbCustomer.DataSource = _customerService.GetAll();
            _cmbCustomer.DisplayMember = "FullName";
            LoadGrid();
            try { LoadAvailableRooms(); } catch { }
        }

        private void LoadGrid()
        {
            var customers = _customerService.GetAll().ToDictionary(c => c.Id, c => c.FullName);
            var rooms = _roomService.GetAll().ToDictionary(r => r.Id, r => r.DisplayTitle);

            var data = _reservationService.Filter(null, null, null, _txtSearch.Text).Select(r => new
            {
                r.Id,
                Musteri = customers.TryGetValue(r.CustomerId, out var cn) ? cn : "-",
                Oda = rooms.TryGetValue(r.RoomId, out var rn) ? rn : "-",
                Giris = r.CheckInDate.ToString("dd.MM.yyyy"),
                Cikis = r.CheckOutDate.ToString("dd.MM.yyyy"),
                Kisi = r.GuestCount,
                Tarife = r.PricingStrategyName,
                Toplam = $"{r.TotalAmount:N0} ₺",
                Durum = ValidationHelper.FormatReservationStatus(r.Status)
            }).ToList();

            _grid.DataSource = data;
            if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Width = 40;
            if (_grid.Columns["Kisi"] != null) _grid.Columns["Kisi"].Width = 48;
        }

        private static void ExecuteSafe(Action action)
        {
            try { action(); }
            catch (BusinessRuleException ex) { ThemeHelper.ShowError(ex.Message); }
            catch (Exception ex) { ThemeHelper.ShowError($"Beklenmeyen hata: {ex.Message}"); }
        }
    }
}
