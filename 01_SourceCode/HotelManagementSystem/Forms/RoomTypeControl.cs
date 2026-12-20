using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 2: Oda Türü Yönetimi (CRUD + Özellik bayrakları).
    /// </summary>
    public class RoomTypeControl : UserControl, IRefreshableView
    {
        private readonly IRoomTypeService _roomTypeService;
        private readonly DataGridView _grid;
        private readonly TextBox _txtName = new() { Width = 240 };
        private readonly ComboBox _cmbTier = new() { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _txtElevation = new() { Width = 240 };
        private readonly NumericUpDown _numBaseRate = new() { Width = 240, Minimum = 500, Maximum = 100000, Increment = 500, Value = 5000 };
        private readonly TextBox _txtDesc = new() { Width = 240, Multiline = true, Height = 56 };
        private readonly CheckBox _chkInfinity = new() { Text = "Sonsuzluk Havuzu", AutoSize = true };
        private readonly CheckBox _chkPool = new() { Text = "Havuz", AutoSize = true };
        private readonly CheckBox _chkJacuzzi = new() { Text = "Jakuzi", AutoSize = true };
        private readonly CheckBox _chkAc = new() { Text = "Klima", AutoSize = true, Checked = true };
        private readonly CheckBox _chkView = new() { Text = "Panoramik Manzara", AutoSize = true };
        private readonly CheckBox _chkBreakfast = new() { Text = "Odaya Kahvaltı Dahil", AutoSize = true };

        private int? _selectedId;

        public RoomTypeControl(IRoomTypeService roomTypeService)
        {
            _roomTypeService = roomTypeService;
            BackColor = ThemeHelper.PageBg;

            _cmbTier.DataSource = Enum.GetValues<RoomTier>();

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            var leftCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 12, 0) };
            _grid = ThemeHelper.CreateStyledGrid();
            _grid.SelectionChanged += Grid_SelectionChanged;
            leftCard.Controls.Add(_grid);

            var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), AutoScroll = true };
            var formFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

            formFlow.Controls.Add(ThemeHelper.CreateSectionTitle("Oda Türü Bilgileri"));
            AddField(formFlow, "Oda Türü Adı:", _txtName);
            AddField(formFlow, "Tepe Seviyesi (Tier):", _cmbTier);
            AddField(formFlow, "Tepe Konumu Açıklaması:", _txtElevation);
            AddField(formFlow, "Taban Gecelik Ücret (₺):", _numBaseRate);
            AddField(formFlow, "Açıklama:", _txtDesc);

            var chkTitle = new Label { Text = "Dahil Olan İmkanlar:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = ThemeHelper.PrimaryDark, AutoSize = true, Margin = new Padding(0, 8, 0, 4) };
            formFlow.Controls.Add(chkTitle);
            formFlow.Controls.Add(_chkInfinity);
            formFlow.Controls.Add(_chkPool);
            formFlow.Controls.Add(_chkJacuzzi);
            formFlow.Controls.Add(_chkAc);
            formFlow.Controls.Add(_chkView);
            formFlow.Controls.Add(_chkBreakfast);

            var btnRow = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 14, 0, 0) };
            var btnAdd = ThemeHelper.CreateActionButton("Ekle", ThemeHelper.StatusAvailable, 86);
            var btnUpdate = ThemeHelper.CreateActionButton("Güncelle", ThemeHelper.PrimaryMid, 92);
            var btnDelete = ThemeHelper.CreateActionButton("Sil", ThemeHelper.StatusOccupied, 76);
            var btnClear = ThemeHelper.CreateActionButton("Temizle", ThemeHelper.StatusMaintenance, 82);

            btnAdd.Click += (_, _) => ExecuteSafe(() =>
            {
                _roomTypeService.Add(BuildFromForm());
                ThemeHelper.ShowSuccess("Yeni oda türü eklendi.");
                ClearForm();
                RefreshData();
            });

            btnUpdate.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedId.HasValue) throw new BusinessRuleException("Güncellemek için tablodan bir oda türü seçiniz.");
                var rt = BuildFromForm();
                rt.Id = _selectedId.Value;
                _roomTypeService.Update(rt);
                ThemeHelper.ShowSuccess("Oda türü güncellendi.");
                RefreshData();
            });

            btnDelete.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedId.HasValue) throw new BusinessRuleException("Silmek için tablodan bir oda türü seçiniz.");
                _roomTypeService.Delete(_selectedId.Value);
                ThemeHelper.ShowSuccess("Oda türü silindi.");
                ClearForm();
                RefreshData();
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

        private RoomType BuildFromForm() => new(
            _txtName.Text,
            (RoomTier)_cmbTier.SelectedItem,
            _txtElevation.Text,
            _numBaseRate.Value,
            _txtDesc.Text,
            _chkInfinity.Checked,
            _chkPool.Checked,
            _chkJacuzzi.Checked,
            _chkAc.Checked,
            _chkView.Checked,
            _chkBreakfast.Checked);

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem == null) return;
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            var rt = _roomTypeService.GetById(id);
            if (rt == null) return;

            _selectedId = rt.Id;
            _txtName.Text = rt.TypeName;
            _cmbTier.SelectedItem = rt.Tier;
            _txtElevation.Text = rt.ElevationDescription;
            _numBaseRate.Value = Math.Clamp(rt.BaseRate, _numBaseRate.Minimum, _numBaseRate.Maximum);
            _txtDesc.Text = rt.Description;
            _chkInfinity.Checked = rt.HasInfinityPool;
            _chkPool.Checked = rt.HasStandardPool;
            _chkJacuzzi.Checked = rt.HasJacuzzi;
            _chkAc.Checked = rt.HasAirConditioning;
            _chkView.Checked = rt.HasScenicView;
            _chkBreakfast.Checked = rt.HasBreakfastIncluded;
        }

        private void ClearForm()
        {
            _selectedId = null;
            _txtName.Clear();
            _txtElevation.Clear();
            _txtDesc.Clear();
            _numBaseRate.Value = 5000;
            _chkInfinity.Checked = _chkPool.Checked = _chkJacuzzi.Checked = _chkView.Checked = _chkBreakfast.Checked = false;
            _chkAc.Checked = true;
        }

        public void RefreshData()
        {
            var data = _roomTypeService.GetAll().Select(rt => new
            {
                rt.Id,
                TurAdi = rt.TypeName,
                Kat = $"Kat {(int)rt.Tier}",
                TabanUcret = $"{rt.BaseRate:N0} ₺",
                Kahvalti = rt.HasBreakfastIncluded ? "Dahil" : "Hariç",
                Imkanlar = rt.GetAmenitiesSummary()
            }).ToList();

            _grid.DataSource = data;
            if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Width = 42;
            if (_grid.Columns["Kat"] != null) _grid.Columns["Kat"].Width = 65;
            if (_grid.Columns["TabanUcret"] != null) _grid.Columns["TabanUcret"].Width = 95;
            if (_grid.Columns["Kahvalti"] != null) _grid.Columns["Kahvalti"].Width = 75;
        }

        private static void ExecuteSafe(Action action)
        {
            try { action(); }
            catch (BusinessRuleException ex) { ThemeHelper.ShowError(ex.Message); }
            catch (Exception ex) { ThemeHelper.ShowError($"Beklenmeyen hata: {ex.Message}"); }
        }
    }
}
