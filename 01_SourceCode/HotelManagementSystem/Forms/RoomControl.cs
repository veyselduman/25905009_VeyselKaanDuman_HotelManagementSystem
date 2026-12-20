using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 3: Muğla İlçe Odaları Yönetimi (Kat 1-4 sınırı, Oda Türü filtresi, Sıralama, aynı isim/noktalama engeli).
    /// </summary>
    public class RoomControl : UserControl, IRefreshableView
    {
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly DataGridView _grid;

        private readonly TextBox _txtSearch = new() { Width = 135, PlaceholderText = "Oda no/ad ara..." };
        private readonly ComboBox _cmbFilterType = new() { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cmbFilterStatus = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cmbSort = new() { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };

        private readonly TextBox _txtNumber = new() { Width = 240, MaxLength = 6 };
        private readonly TextBox _txtDistrict = new() { Width = 240, MaxLength = 40 };
        private readonly ComboBox _cmbRoomType = new() { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown _numFloor = new() { Width = 240, Minimum = 1, Maximum = 4, Value = 1 };
        private readonly NumericUpDown _numCapacity = new() { Width = 240, Minimum = 1, Maximum = 10, Value = 2 };
        private readonly NumericUpDown _numRate = new() { Width = 240, Minimum = 500, Maximum = 100000, Increment = 250, Value = 3500 };
        private readonly ComboBox _cmbStatus = new() { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _txtNotes = new() { Width = 240, Multiline = true, Height = 52 };

        private int? _selectedId;
        private bool _isLoadingFilters;

        public RoomControl(IRoomService roomService, IRoomTypeService roomTypeService)
        {
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            BackColor = ThemeHelper.PageBg;

            _txtDistrict.KeyPress += (_, e) =>
            {
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            _txtNumber.KeyPress += (_, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };

            _cmbStatus.DataSource = Enum.GetValues<RoomStatus>();
            _cmbFilterStatus.Items.Add("Tüm Durumlar");
            foreach (var st in Enum.GetValues<RoomStatus>()) _cmbFilterStatus.Items.Add(st);
            _cmbFilterStatus.SelectedIndex = 0;

            _cmbSort.Items.AddRange(new object[]
            {
                "Sırala: Kat (4 → 1)",
                "Sırala: Fiyat (Artan)",
                "Sırala: Fiyat (Azalan)",
                "Sırala: Oda Adı (A-Z)"
            });
            _cmbSort.SelectedIndex = 0;

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));

            var leftCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0) };
            var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
            var btnResetFilter = ThemeHelper.CreateActionButton("Tümü", ThemeHelper.StatusMaintenance, 62, 28);
            btnResetFilter.Click += (_, _) =>
            {
                _txtSearch.Clear();
                _cmbFilterType.SelectedIndex = 0;
                _cmbFilterStatus.SelectedIndex = 0;
                _cmbSort.SelectedIndex = 0;
                LoadGrid();
            };

            _txtSearch.TextChanged += (_, _) => LoadGrid();
            _cmbFilterType.SelectedIndexChanged += (_, _) => { if (!_isLoadingFilters) LoadGrid(); };
            _cmbFilterStatus.SelectedIndexChanged += (_, _) => { if (!_isLoadingFilters) LoadGrid(); };
            _cmbSort.SelectedIndexChanged += (_, _) => { if (!_isLoadingFilters) LoadGrid(); };
            filterBar.Controls.AddRange(new Control[] { _txtSearch, _cmbFilterType, _cmbFilterStatus, _cmbSort, btnResetFilter });

            _grid = ThemeHelper.CreateStyledGrid();
            _grid.SelectionChanged += Grid_SelectionChanged;
            leftCard.Controls.Add(_grid);
            leftCard.Controls.Add(filterBar);

            var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), AutoScroll = true };
            var formFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

            formFlow.Controls.Add(ThemeHelper.CreateSectionTitle("Oda Bilgileri"));
            AddField(formFlow, "Oda Numarası (Sadece Rakam):", _txtNumber);
            AddField(formFlow, "Oda Adı (Sadece Harf, Benzersiz):", _txtDistrict);
            AddField(formFlow, "Oda Türü (Tabloyu Filtreler):", _cmbRoomType);
            AddField(formFlow, "Tepe Kat Seviyesi (En Fazla 4):", _numFloor);
            AddField(formFlow, "Kapasite (Kişi):", _numCapacity);
            AddField(formFlow, "Gecelik Ücret (₺):", _numRate);
            AddField(formFlow, "Oda Durumu:", _cmbStatus);
            AddField(formFlow, "Özel Notlar:", _txtNotes);

            _cmbRoomType.SelectionChangeCommitted += (_, _) =>
            {
                if (_cmbRoomType.SelectedItem is RoomType rt)
                {
                    _numFloor.Value = Math.Clamp((int)rt.Tier, 1, 4);
                    if (!_selectedId.HasValue)
                        _numRate.Value = Math.Clamp(rt.BaseRate, _numRate.Minimum, _numRate.Maximum);

                    for (int i = 0; i < _cmbFilterType.Items.Count; i++)
                    {
                        if (_cmbFilterType.Items[i] is RoomType filterRt && filterRt.Id == rt.Id)
                        {
                            _cmbFilterType.SelectedIndex = i;
                            break;
                        }
                    }
                }
            };

            var btnRow = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
            var btnAdd = ThemeHelper.CreateActionButton("Ekle", ThemeHelper.StatusAvailable, 82);
            var btnUpdate = ThemeHelper.CreateActionButton("Güncelle", ThemeHelper.PrimaryMid, 90);
            var btnDelete = ThemeHelper.CreateActionButton("Sil", ThemeHelper.StatusOccupied, 72);
            var btnClear = ThemeHelper.CreateActionButton("Temizle", ThemeHelper.StatusMaintenance, 80);

            btnAdd.Click += (_, _) => ExecuteSafe(() =>
            {
                _roomService.Add(BuildFromForm());
                ThemeHelper.ShowSuccess("Yeni oda başarıyla eklendi.");
                ClearForm();
                LoadGrid();
            });

            btnUpdate.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedId.HasValue) throw new BusinessRuleException("Güncellemek için tablodan bir oda seçiniz.");
                var room = BuildFromForm();
                room.Id = _selectedId.Value;
                _roomService.Update(room);
                ThemeHelper.ShowSuccess("Oda bilgileri güncellendi.");
                LoadGrid();
            });

            btnDelete.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedId.HasValue) throw new BusinessRuleException("Silmek için tablodan bir oda seçiniz.");
                _roomService.Delete(_selectedId.Value);
                ThemeHelper.ShowSuccess("Oda silindi.");
                ClearForm();
                LoadGrid();
            });

            btnClear.Click += (_, _) => ClearForm();

            btnRow.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            formFlow.Controls.Add(btnRow);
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

        private Room BuildFromForm()
        {
            if (_cmbRoomType.SelectedItem is not RoomType rt)
                throw new BusinessRuleException("Lütfen bir oda türü seçiniz.");

            return new Room(
                _txtNumber.Text,
                _txtDistrict.Text,
                rt.Id,
                (int)_numFloor.Value,
                (int)_numCapacity.Value,
                _numRate.Value,
                (RoomStatus)_cmbStatus.SelectedItem,
                _txtNotes.Text);
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem == null) return;
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            var room = _roomService.GetById(id);
            if (room == null) return;

            _selectedId = room.Id;
            _txtNumber.Text = room.RoomNumber;
            _txtDistrict.Text = room.DistrictName;
            _numFloor.Value = Math.Clamp(room.FloorLevel, 1, 4);
            _numCapacity.Value = Math.Clamp(room.Capacity, 1, 10);
            _numRate.Value = Math.Clamp(room.NightlyRate, _numRate.Minimum, _numRate.Maximum);
            _cmbStatus.SelectedItem = room.Status;
            _txtNotes.Text = room.SpecialNotes;

            for (int i = 0; i < _cmbRoomType.Items.Count; i++)
            {
                if (_cmbRoomType.Items[i] is RoomType rt && rt.Id == room.RoomTypeId)
                {
                    _cmbRoomType.SelectedIndex = i;
                    break;
                }
            }
        }

        private void ClearForm()
        {
            _selectedId = null;
            _txtNumber.Clear();
            _txtDistrict.Clear();
            _txtNotes.Clear();
            _numCapacity.Value = 2;
            _cmbStatus.SelectedItem = RoomStatus.Musait;
        }

        public void RefreshData()
        {
            _isLoadingFilters = true;
            var allTypes = _roomTypeService.GetAll();
            _cmbRoomType.DataSource = allTypes.ToList();

            var prevFilterTypeId = (_cmbFilterType.SelectedItem as RoomType)?.Id;
            _cmbFilterType.Items.Clear();
            _cmbFilterType.Items.Add("Tüm Oda Türleri");
            foreach (var t in allTypes) _cmbFilterType.Items.Add(t);

            int restoreIndex = 0;
            if (prevFilterTypeId.HasValue)
            {
                for (int i = 1; i < _cmbFilterType.Items.Count; i++)
                {
                    if (_cmbFilterType.Items[i] is RoomType rt && rt.Id == prevFilterTypeId.Value)
                    {
                        restoreIndex = i;
                        break;
                    }
                }
            }
            _cmbFilterType.SelectedIndex = restoreIndex;
            _isLoadingFilters = false;

            LoadGrid();
        }

        private void LoadGrid()
        {
            var types = _roomTypeService.GetAll().ToDictionary(x => x.Id, x => x.TypeName);
            RoomStatus? filterStatus = _cmbFilterStatus.SelectedItem is RoomStatus st ? st : null;
            int? filterTypeId = _cmbFilterType.SelectedItem is RoomType rt ? rt.Id : null;

            IEnumerable<Room> filtered = _roomService.Filter(_txtSearch.Text, filterStatus, filterTypeId);
            filtered = _cmbSort.SelectedIndex switch
            {
                1 => filtered.OrderBy(r => r.NightlyRate),
                2 => filtered.OrderByDescending(r => r.NightlyRate),
                3 => filtered.OrderBy(r => r.DistrictName),
                _ => filtered.OrderByDescending(r => r.FloorLevel).ThenBy(r => r.RoomNumber)
            };

            var data = filtered.Select(r => new
            {
                r.Id,
                OdaNo = r.RoomNumber,
                OdaAdi = r.DistrictName,
                OdaTuru = types.TryGetValue(r.RoomTypeId, out var tn) ? tn : "-",
                Kat = $"Kat {r.FloorLevel}",
                Kapasite = $"{r.Capacity} Kişi",
                GecelikUcret = $"{r.NightlyRate:N0} ₺",
                Durum = ValidationHelper.FormatRoomStatus(r.Status)
            }).ToList();

            _grid.DataSource = data;
            if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Width = 40;
            if (_grid.Columns["OdaNo"] != null) _grid.Columns["OdaNo"].Width = 62;
            if (_grid.Columns["Kat"] != null) _grid.Columns["Kat"].Width = 58;
            if (_grid.Columns["Kapasite"] != null) _grid.Columns["Kapasite"].Width = 68;
        }

        private static void ExecuteSafe(Action action)
        {
            try { action(); }
            catch (BusinessRuleException ex) { ThemeHelper.ShowError(ex.Message); }
            catch (Exception ex) { ThemeHelper.ShowError($"Beklenmeyen hata: {ex.Message}"); }
        }
    }
}
