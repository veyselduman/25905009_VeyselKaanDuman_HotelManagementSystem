using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 4: Sadeleştirilmiş Müşteri Yönetimi (Ad/Soyad sayı & noktalama engeli, VIP seçeneği, geçmiş).
    /// </summary>
    public class CustomerControl : UserControl, IRefreshableView
    {
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;

        private readonly DataGridView _gridCustomers;
        private readonly DataGridView _gridHistory;
        private readonly TextBox _txtSearch = new() { Width = 240, PlaceholderText = "Müşteri ara (Ad, Telefon, Kimlik)..." };

        private readonly TextBox _txtFirst = new() { Width = 250, MaxLength = 40, PlaceholderText = "Sadece harf giriniz" };
        private readonly TextBox _txtLast = new() { Width = 250, MaxLength = 40, PlaceholderText = "Sadece harf giriniz" };
        private readonly TextBox _txtPhone = new() { Width = 250, MaxLength = 15, PlaceholderText = "05XXXXXXXXX" };
        private readonly TextBox _txtEmail = new() { Width = 250, MaxLength = 80, PlaceholderText = "ornek@mail.com" };
        private readonly TextBox _txtIdentity = new() { Width = 250, MaxLength = 20, PlaceholderText = "TC Kimlik veya Pasaport No" };
        private readonly CheckBox _chkVip = new() { Text = "VIP Müşteri (%10 İndirim)", AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = ThemeHelper.PrimaryDark };

        private int? _selectedId;

        public CustomerControl(ICustomerService customerService, IRoomService roomService)
        {
            _customerService = customerService;
            _roomService = roomService;
            BackColor = ThemeHelper.PageBg;

            // Ad ve Soyad: Sayı ve noktalama işareti yasak
            KeyPressEventHandler onlyLetters = (_, e) =>
            {
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            _txtFirst.KeyPress += onlyLetters;
            _txtLast.KeyPress += onlyLetters;

            // Telefon: Sadece rakam
            _txtPhone.KeyPress += (_, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };

            // Kimlik/Pasaport: Sadece harf ve rakam (noktalama yok)
            _txtIdentity.KeyPress += (_, e) =>
            {
                if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            var leftSplit = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Margin = new Padding(0, 0, 12, 0) };
            leftSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 64));
            leftSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 36));

            var topLeftCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 10) };
            var searchBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38 };
            _txtSearch.TextChanged += (_, _) => LoadCustomers();
            searchBar.Controls.Add(_txtSearch);

            _gridCustomers = ThemeHelper.CreateStyledGrid();
            _gridCustomers.SelectionChanged += GridCustomers_SelectionChanged;
            topLeftCard.Controls.Add(_gridCustomers);
            topLeftCard.Controls.Add(searchBar);

            var bottomLeftCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            var histTitle = ThemeHelper.CreateSectionTitle("Müşteri Rezervasyon Geçmişi");
            histTitle.Dock = DockStyle.Top;
            histTitle.Height = 28;
            _gridHistory = ThemeHelper.CreateStyledGrid();
            bottomLeftCard.Controls.Add(_gridHistory);
            bottomLeftCard.Controls.Add(histTitle);

            leftSplit.Controls.Add(topLeftCard, 0, 0);
            leftSplit.Controls.Add(bottomLeftCard, 0, 1);

            // Sadeleştirilmiş Basic Müşteri Ekleme Kartı
            var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18) };
            var formFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };

            formFlow.Controls.Add(ThemeHelper.CreateSectionTitle("Hızlı Müşteri Kaydı"));
            AddField(formFlow, "Ad:", _txtFirst);
            AddField(formFlow, "Soyad:", _txtLast);
            AddField(formFlow, "Telefon:", _txtPhone);
            AddField(formFlow, "E-posta:", _txtEmail);
            AddField(formFlow, "Kimlik / Pasaport No:", _txtIdentity);

            _chkVip.Margin = new Padding(0, 12, 0, 10);
            formFlow.Controls.Add(_chkVip);

            var btnRow1 = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 6, 0, 4) };
            var btnAdd = ThemeHelper.CreateActionButton("Müşteri Ekle", ThemeHelper.StatusAvailable, 122, 36);
            var btnUpdate = ThemeHelper.CreateActionButton("Güncelle", ThemeHelper.PrimaryMid, 122, 36);
            btnRow1.Controls.AddRange(new Control[] { btnAdd, btnUpdate });

            var btnRow2 = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 2, 0, 0) };
            var btnDelete = ThemeHelper.CreateActionButton("Sil", ThemeHelper.StatusOccupied, 122, 34);
            var btnClear = ThemeHelper.CreateActionButton("Temizle", ThemeHelper.StatusMaintenance, 122, 34);
            btnRow2.Controls.AddRange(new Control[] { btnDelete, btnClear });

            btnAdd.Click += (_, _) => ExecuteSafe(() =>
            {
                _customerService.Add(BuildFromForm());
                ThemeHelper.ShowSuccess("Müşteri başarıyla kaydedildi.");
                ClearForm();
                LoadCustomers();
            });

            btnUpdate.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedId.HasValue) throw new BusinessRuleException("Güncellemek için tablodan bir müşteri seçiniz.");
                var customer = BuildFromForm();
                customer.Id = _selectedId.Value;
                _customerService.Update(customer);
                ThemeHelper.ShowSuccess("Müşteri bilgileri güncellendi.");
                LoadCustomers();
            });

            btnDelete.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedId.HasValue) throw new BusinessRuleException("Silmek için tablodan bir müşteri seçiniz.");
                _customerService.Delete(_selectedId.Value);
                ThemeHelper.ShowSuccess("Müşteri kaydı silindi.");
                ClearForm();
                LoadCustomers();
            });

            btnClear.Click += (_, _) => ClearForm();

            formFlow.Controls.Add(btnRow1);
            formFlow.Controls.Add(btnRow2);
            rightCard.Controls.Add(formFlow);

            split.Controls.Add(leftSplit, 0, 0);
            split.Controls.Add(rightCard, 1, 0);
            Controls.Add(split);
        }

        private void AddField(FlowLayoutPanel panel, string label, Control input)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 8, 0, 2), ForeColor = ThemeHelper.TextMuted, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
            panel.Controls.Add(input);
        }

        private Customer BuildFromForm()
        {
            if (_chkVip.Checked)
                return new VipCustomer(_txtFirst.Text, _txtLast.Text, _txtPhone.Text, _txtEmail.Text, _txtIdentity.Text);
            return new Customer(_txtFirst.Text, _txtLast.Text, _txtPhone.Text, _txtEmail.Text, _txtIdentity.Text);
        }

        private void GridCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (_gridCustomers.CurrentRow?.DataBoundItem == null) return;
            int id = (int)_gridCustomers.CurrentRow.Cells["Id"].Value;
            var customer = _customerService.GetById(id);
            if (customer == null) return;

            _selectedId = customer.Id;
            _txtFirst.Text = customer.FirstName;
            _txtLast.Text = customer.LastName;
            _txtPhone.Text = customer.Phone;
            _txtEmail.Text = customer.Email;
            _txtIdentity.Text = customer.IdentityNo;
            _chkVip.Checked = customer is VipCustomer;

            LoadHistory(customer.Id);
        }

        private void LoadHistory(int customerId)
        {
            var rooms = _roomService.GetAll().ToDictionary(r => r.Id, r => r.DisplayTitle);
            var history = _customerService.GetCustomerReservations(customerId).Select(r => new
            {
                RezNo = $"#{r.Id}",
                Oda = rooms.TryGetValue(r.RoomId, out var rn) ? rn : "-",
                Giris = r.CheckInDate.ToString("dd.MM.yyyy"),
                Cikis = r.CheckOutDate.ToString("dd.MM.yyyy"),
                Gece = r.Nights,
                Tutar = $"{r.TotalAmount:N0} ₺",
                Durum = ValidationHelper.FormatReservationStatus(r.Status)
            }).ToList();

            _gridHistory.DataSource = history;
        }

        private void ClearForm()
        {
            _selectedId = null;
            _txtFirst.Clear();
            _txtLast.Clear();
            _txtPhone.Clear();
            _txtEmail.Clear();
            _txtIdentity.Clear();
            _chkVip.Checked = false;
        }

        public void RefreshData() => LoadCustomers();

        private void LoadCustomers()
        {
            var data = _customerService.Search(_txtSearch.Text).Select(c => new
            {
                c.Id,
                AdSoyad = c.FullName,
                Segment = c.Segment.ToString(),
                Telefon = c.Phone,
                Eposta = c.Email,
                KimlikPasaport = c.IdentityNo
            }).ToList();

            _gridCustomers.DataSource = data;
            if (_gridCustomers.Columns["Id"] != null) _gridCustomers.Columns["Id"].Width = 40;
            if (_gridCustomers.Columns["Segment"] != null) _gridCustomers.Columns["Segment"].Width = 75;
        }

        private static void ExecuteSafe(Action action)
        {
            try { action(); }
            catch (BusinessRuleException ex) { ThemeHelper.ShowError(ex.Message); }
            catch (Exception ex) { ThemeHelper.ShowError($"Beklenmeyen hata: {ex.Message}"); }
        }
    }
}
