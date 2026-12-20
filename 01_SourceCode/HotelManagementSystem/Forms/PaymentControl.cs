using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms
{
    /// <summary>
    /// Modül 7: Ödeme ve Ücret Takibi (Kredi Kartı 16 hane + 3 hane CVV, Nakit elden, Hesaptan benzersiz hesap no).
    /// </summary>
    public class PaymentControl : UserControl, IRefreshableView
    {
        private readonly IPaymentService _paymentService;
        private readonly DataGridView _gridSummaries;
        private readonly DataGridView _gridPayments;

        private readonly Label _lblSelectedRes = new() { AutoSize = true, Font = new Font("Segoe UI", 9.8f, FontStyle.Bold), ForeColor = ThemeHelper.PrimaryDark, Text = "Tablodan bir rezervasyon seçiniz" };
        private readonly NumericUpDown _numAmount = new() { Width = 240, Minimum = 1, Maximum = 500000, Increment = 500, Value = 1000 };
        private readonly ComboBox _cmbMethod = new() { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };

        // Dinamik Ödeme Yöntemi Panelleri
        private readonly Panel _pnlCard = new() { Width = 250, AutoSize = true };
        private readonly TextBox _txtCardNo = new() { Width = 240, MaxLength = 16, PlaceholderText = "16 haneli kart numarası" };
        private readonly TextBox _txtCvv = new() { Width = 100, MaxLength = 3, PlaceholderText = "3 hane" };

        private readonly Panel _pnlCash = new() { Width = 250, Height = 44 };
        private readonly Panel _pnlBank = new() { Width = 250, AutoSize = true };
        private readonly TextBox _txtAccountNo = new() { Width = 240, MaxLength = 26, PlaceholderText = "Benzersiz hesap numarası (10-26 rakam)" };

        private readonly TextBox _txtNote = new() { Width = 240, Text = "Konaklama tahsilatı" };

        private int? _selectedResId;

        private sealed class PaymentMethodOption
        {
            public PaymentMethod Value { get; init; }
            public string Label { get; init; }
            public override string ToString() => Label;
        }

        public PaymentControl(IPaymentService paymentService)
        {
            _paymentService = paymentService;
            BackColor = ThemeHelper.PageBg;

            // Kart, CVV ve Hesap Numarası: Yalnızca rakam
            KeyPressEventHandler onlyDigits = (_, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };
            _txtCardNo.KeyPress += onlyDigits;
            _txtCvv.KeyPress += onlyDigits;
            _txtAccountNo.KeyPress += onlyDigits;

            _cmbMethod.Items.Add(new PaymentMethodOption { Value = PaymentMethod.KrediKarti, Label = "Kredi Kartı (16 Hane + CVV)" });
            _cmbMethod.Items.Add(new PaymentMethodOption { Value = PaymentMethod.Nakit, Label = "Nakit (Elden Ödeme)" });
            _cmbMethod.Items.Add(new PaymentMethodOption { Value = PaymentMethod.HavaleEFT, Label = "Hesaptan Gönderme (Havale/EFT)" });
            _cmbMethod.SelectedIndex = 0;

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            var leftSplit = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Margin = new Padding(0, 0, 12, 0) };
            leftSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            leftSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

            var topCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 10) };
            var topTitle = ThemeHelper.CreateSectionTitle("Rezervasyon / Konaklama Ödeme Durumları");
            topTitle.Dock = DockStyle.Top;
            topTitle.Height = 28;
            _gridSummaries = ThemeHelper.CreateStyledGrid();
            _gridSummaries.SelectionChanged += GridSummaries_SelectionChanged;
            topCard.Controls.Add(_gridSummaries);
            topCard.Controls.Add(topTitle);

            var bottomCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            var botTitle = ThemeHelper.CreateSectionTitle("Tahsilat Geçmişi (Tüm Ödeme Kayıtları)");
            botTitle.Dock = DockStyle.Top;
            botTitle.Height = 28;
            _gridPayments = ThemeHelper.CreateStyledGrid();
            bottomCard.Controls.Add(_gridPayments);
            bottomCard.Controls.Add(botTitle);

            leftSplit.Controls.Add(topCard, 0, 0);
            leftSplit.Controls.Add(bottomCard, 0, 1);

            // Kart paneli
            var cardFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true };
            cardFlow.Controls.Add(new Label { Text = "Kart Numarası (16 Hane, Aynı Rakam Olamaz):", AutoSize = true, ForeColor = ThemeHelper.TextMuted, Margin = new Padding(0, 4, 0, 2) });
            cardFlow.Controls.Add(_txtCardNo);
            cardFlow.Controls.Add(new Label { Text = "CVV (3 Hane):", AutoSize = true, ForeColor = ThemeHelper.TextMuted, Margin = new Padding(0, 6, 0, 2) });
            cardFlow.Controls.Add(_txtCvv);
            _pnlCard.Controls.Add(cardFlow);

            // Nakit paneli
            _pnlCash.Controls.Add(new Label
            {
                Text = "Elden nakit ödeme olarak kaydedilecektir.\nKart veya hesap bilgisi gerekmez.",
                Dock = DockStyle.Fill,
                ForeColor = ThemeHelper.StatusAvailable,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                BackColor = Color.FromArgb(242, 249, 243),
                Padding = new Padding(8, 6, 8, 6)
            });

            // Hesaptan gönderme paneli
            var bankFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true };
            bankFlow.Controls.Add(new Label { Text = "Hesap Numarası (Birbirinden Farklı Olmalıdır):", AutoSize = true, ForeColor = ThemeHelper.TextMuted, Margin = new Padding(0, 4, 0, 2) });
            bankFlow.Controls.Add(_txtAccountNo);
            _pnlBank.Controls.Add(bankFlow);

            var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), AutoScroll = true };
            var formFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            formFlow.Controls.Add(ThemeHelper.CreateSectionTitle("Ödeme Kaydı Oluştur"));
            _lblSelectedRes.Margin = new Padding(0, 10, 0, 10);
            formFlow.Controls.Add(_lblSelectedRes);

            AddField(formFlow, "Ödeme Tutarı (₺):", _numAmount);
            AddField(formFlow, "Ödeme Yöntemi:", _cmbMethod);

            formFlow.Controls.Add(_pnlCard);
            formFlow.Controls.Add(_pnlCash);
            formFlow.Controls.Add(_pnlBank);

            AddField(formFlow, "Açıklama:", _txtNote);

            var btnPay = ThemeHelper.CreateActionButton("Ödemeyi Kaydet", ThemeHelper.StatusAvailable, 240, 38);
            btnPay.Margin = new Padding(0, 14, 0, 0);
            btnPay.Click += (_, _) => ExecuteSafe(() =>
            {
                if (!_selectedResId.HasValue)
                    throw new BusinessRuleException("Ödeme almak için tablodan bir rezervasyon seçiniz.");

                var selectedMethod = ((PaymentMethodOption)_cmbMethod.SelectedItem).Value;

                _paymentService.RecordPayment(
                    _selectedResId.Value,
                    _numAmount.Value,
                    selectedMethod,
                    _txtNote.Text,
                    cardNumber: _txtCardNo.Text,
                    cvv: _txtCvv.Text,
                    accountNumber: _txtAccountNo.Text);

                ThemeHelper.ShowSuccess("Ödeme başarıyla kaydedildi.");
                _txtCardNo.Clear();
                _txtCvv.Clear();
                _txtAccountNo.Clear();
                RefreshData();
            });
            formFlow.Controls.Add(btnPay);
            rightCard.Controls.Add(formFlow);

            _cmbMethod.SelectedIndexChanged += (_, _) => UpdatePaymentMethodInputs();
            UpdatePaymentMethodInputs();

            split.Controls.Add(leftSplit, 0, 0);
            split.Controls.Add(rightCard, 1, 0);
            Controls.Add(split);
        }

        private void UpdatePaymentMethodInputs()
        {
            if (_cmbMethod.SelectedItem is not PaymentMethodOption opt) return;
            _pnlCard.Visible = opt.Value == PaymentMethod.KrediKarti;
            _pnlCash.Visible = opt.Value == PaymentMethod.Nakit;
            _pnlBank.Visible = opt.Value == PaymentMethod.HavaleEFT;
        }

        private void AddField(FlowLayoutPanel panel, string label, Control input)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 0, 2), ForeColor = ThemeHelper.TextMuted });
            panel.Controls.Add(input);
        }

        private void GridSummaries_SelectionChanged(object sender, EventArgs e)
        {
            if (_gridSummaries.CurrentRow?.DataBoundItem == null) return;
            int resId = (int)_gridSummaries.CurrentRow.Cells["RezId"].Value;
            var summary = _paymentService.GetPaymentSummary(resId);
            _selectedResId = resId;
            _lblSelectedRes.Text = $"Rez #{resId} — {summary.CustomerName}\nOda: {summary.RoomDisplay}\nKalan Borç: {summary.RemainingAmount:N2} ₺";
            if (summary.RemainingAmount > 0)
                _numAmount.Value = Math.Clamp(summary.RemainingAmount, _numAmount.Minimum, _numAmount.Maximum);
        }

        public void RefreshData()
        {
            var summaries = _paymentService.GetAllPaymentSummaries().Select(s => new
            {
                RezId = s.ReservationId,
                Musteri = s.CustomerName,
                Oda = s.RoomDisplay,
                Konaklama = $"{s.ReservationAmount:N0} ₺",
                EkUcret = $"{s.ExtraCharges:N0} ₺",
                Toplam = $"{s.GrandTotal:N0} ₺",
                Odenen = $"{s.PaidAmount:N0} ₺",
                Kalan = $"{s.RemainingAmount:N0} ₺",
                Durum = ValidationHelper.FormatPaymentStatus(s.Status)
            }).ToList();
            _gridSummaries.DataSource = summaries;

            var payments = _paymentService.GetAll().Select(p => new
            {
                p.Id,
                RezNo = $"#{p.ReservationId}",
                Tarih = p.PaymentDate.ToString("dd.MM.yyyy HH:mm"),
                Tutar = $"{p.Amount:N2} ₺",
                Yontem = ValidationHelper.FormatPaymentMethod(p.Method),
                Detay = p.PaymentDetail,
                Not = p.Notes
            }).ToList();
            _gridPayments.DataSource = payments;
        }

        private static void ExecuteSafe(Action action)
        {
            try { action(); }
            catch (BusinessRuleException ex) { ThemeHelper.ShowError(ex.Message); }
            catch (Exception ex) { ThemeHelper.ShowError($"Beklenmeyen hata: {ex.Message}"); }
        }
    }
}
