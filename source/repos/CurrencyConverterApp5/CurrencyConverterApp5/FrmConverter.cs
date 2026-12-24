using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp5
{
    public partial class FrmConverter : Form
    {
        private readonly RateService _rateService;
        private DateTime _latestDate;
        private Dictionary<string, decimal> _latestRates;
        private bool _isSwapping = false;
        private Label _lblUnitRate;

        public static readonly List<Tuple<string, string>> Favorites
            = new List<Tuple<string, string>>();

        public FrmConverter() : this(new RateService())
        {
        }

        public FrmConverter(RateService rateService)
        {
            InitializeComponent();
            _rateService = rateService ?? new RateService();

            cmbFrom.SelectedIndexChanged += (s, e) => { if (!_isSwapping) UpdateConversion(); };
            cmbTo.SelectedIndexChanged += (s, e) => { if (!_isSwapping) UpdateConversion(); };
            txtAmount.TextChanged += (s, e) => UpdateConversion();
            btnConvert.Click += (s, e) => UpdateConversion();
            btnSwap.Click += btnSwap_Click;

            if (!DesignMode)
            {
                LoadRatesAndFillControls();
            }
        }

        private IEnumerable<Control> GetAllControls(Control container)
        {
            foreach (Control c in container.Controls)
            {
                yield return c;
                foreach (Control child in GetAllControls(c))
                    yield return child;
            }
        }

        private void UpdateDateLabel()
        {
            // التاريخ بصيغة yyyy-MM-dd مع علامة اتجاه عشان ما ينقلبش
            string dateText = "أحدث تاريخ للأسعار: \u200E" +
                              _latestDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "\u200E";

            var all = GetAllControls(this).ToList();

            // 1) البحث بالاسم
            Control target = all.FirstOrDefault(c => c.Name == "lblLatestDate");

            // 2) البحث بالنص (يتحمل وجود أو عدم وجود همزة)
            if (target == null)
            {
                target = all.FirstOrDefault(c =>
                    (c is Label || c is TextBox) &&
                    (c.Text.Contains("تاريخ") || c.Text.Contains("أسعار") ||
                     c.Text.Contains("اسعار") || c.Text.Contains("للأسعار") ||
                     c.Text.Contains("للاسعار")));
            }

            // 3) لو مش موجود في الفورم، ندور في الـ Parent (لو الفورم محطوط جوه Panel)
            if (target == null && this.Parent != null)
            {
                target = GetAllControls(this.Parent).FirstOrDefault(c =>
                    (c is Label || c is TextBox) &&
                    (c.Name == "lblLatestDate" || c.Text.Contains("تاريخ") ||
                     c.Text.Contains("أسعار") || c.Text.Contains("اسعار")));
            }

            if (target != null)
            {
                target.RightToLeft = RightToLeft.Yes;
                if (target is Label lbl)
                {
                    lbl.AutoSize = true;
                    lbl.Font = new Font("Tahoma", 9F);
                }
                target.Text = dateText;
                target.BringToFront();
            }
            else
            {
                // احتياطي: لو مش موجود نهائي
                var lbl = new Label
                {
                    Name = "lblLatestDate",
                    AutoSize = true,
                    Location = new Point(190, 52),
                    RightToLeft = RightToLeft.Yes,
                    Font = new Font("Tahoma", 9F),
                    Text = dateText
                };
                this.Controls.Add(lbl);
                lbl.BringToFront();
            }
        }

        private void LoadRatesAndFillControls()
        {
            try
            {
                string folder = Application.StartupPath;
                if (!Directory.GetFiles(folder, "*.json").Any())
                {
                    string current = folder;
                    for (int i = 0; i < 4; i++)
                    {
                        var parent = Directory.GetParent(current);
                        if (parent == null) break;
                        current = parent.FullName;
                        if (Directory.GetFiles(current, "*.json").Any())
                        {
                            folder = current;
                            break;
                        }
                    }
                }

                _rateService.LoadFromFolder(folder);
                _latestDate = _rateService.GetLatestDate();
                _latestRates = _rateService.GetRates(_latestDate);

                var allControls = GetAllControls(this).ToList();

                // تحديث Label التاريخ
                UpdateDateLabel();

                // إيجاد Label سعر الصرف
                foreach (var lbl in allControls.OfType<Label>())
                {
                    if (lbl.Text.Contains("=") || lbl.Text.Contains("USD"))
                    {
                        _lblUnitRate = lbl;
                        break;
                    }
                }

                // ربط زر إضافة للمفضلة
                foreach (var btn in allControls.OfType<Button>())
                {
                    if (btn.Text.Contains("مفضلة"))
                    {
                        btn.Click -= btnAddFav_Click;
                        btn.Click += btnAddFav_Click;
                    }
                }

                var currencies = _latestRates.Keys.OrderBy(c => c).ToList();

                _isSwapping = true;
                cmbFrom.Items.Clear();
                cmbTo.Items.Clear();
                cmbFrom.Items.AddRange(currencies.ToArray());
                cmbTo.Items.AddRange(currencies.ToArray());
                cmbFrom.SelectedItem = currencies.Contains("USD") ? "USD" : currencies.First();
                cmbTo.SelectedItem = currencies.Contains("ILS") ? "ILS" : currencies.First();
                _isSwapping = false;

                txtResult.ReadOnly = true;
                txtAmount.Text = "100";
                UpdateConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل أسعار العملات:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateConversion()
        {
            try
            {
                if (_latestRates == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                    return;

                string from = cmbFrom.SelectedItem.ToString();
                string to = cmbTo.SelectedItem.ToString();

                if (!decimal.TryParse(txtAmount.Text.Trim(),
                        NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) &&
                    !decimal.TryParse(txtAmount.Text.Trim(),
                        NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
                {
                    txtResult.Text = "";
                    return;
                }

                if (amount < 0)
                {
                    txtResult.Text = "";
                    return;
                }

                decimal result = _rateService.Convert(amount, from, to, _latestDate, out decimal unitRate);
                txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture) + " " + to;

                if (_lblUnitRate != null)
                {
                    _lblUnitRate.RightToLeft = RightToLeft.No;
                    _lblUnitRate.TextAlign = ContentAlignment.MiddleCenter;
                    _lblUnitRate.Text = "1 " + from + " = " +
                        unitRate.ToString("0.000000", CultureInfo.InvariantCulture) + " " + to;
                }
            }
            catch
            {
                txtResult.Text = "";
            }
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            _isSwapping = true;
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            cmbFrom.SelectedItem = to;
            cmbTo.SelectedItem = from;
            _isSwapping = false;
            UpdateConversion();
        }

        private void btnAddFav_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            bool exists = Favorites.Any(f =>
                string.Equals(f.Item1, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(f.Item2, to, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show("هذا الزوج موجود مسبقاً في المفضلة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Favorites.Add(Tuple.Create(from, to));
            MessageBox.Show("تمت إضافة الزوج إلى المفضلة.", "تم",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        } public void SelectPair(string from, string to)
            {
                if (cmbFrom.Items.Contains(from))
                    cmbFrom.SelectedItem = from;

                if (cmbTo.Items.Contains(to))
                    cmbTo.SelectedItem = to;

                UpdateConversion();
            }
        }
    }
