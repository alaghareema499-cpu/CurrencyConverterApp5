using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp5
{
    public partial class UcHistoricalAnalysis : UserControl
    {
        private SortedList<DateTime, Dictionary<string, decimal>> _archive =
            new SortedList<DateTime, Dictionary<string, decimal>>();

        private Chart _chart;
        private ComboBox _cmbCurrency;
        private DateTimePicker _dtpFrom;
        private DateTimePicker _dtpTo;
        private Button _btnShowChart;
        private Label _lblStats;
        private Label _lblTitle;
        private Label _lblFrom;
        private Label _lblTo;
        private Label _lblCurrency;

        public UcHistoricalAnalysis()
        {
            InitializeComponent();

            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.White;

            try
            {
                FindControlsSafe();
                SetupChart();
                LoadArchiveFromJsonFiles();
                LoadCurrencies();
                SetupDatePickers();
                ArrangeControls();

                if (_btnShowChart != null)
                {
                    _btnShowChart.Click -= btnShowChart_Click;
                    _btnShowChart.Click += btnShowChart_Click;
                }

                this.Resize += UcHistoricalAnalysis_Resize;
                this.Load += UcHistoricalAnalysis_Load;
            }
            catch
            {
            }
        }

        private void UcHistoricalAnalysis_Load(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        private void UcHistoricalAnalysis_Resize(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        // ================= البحث الآمن عن العناصر =================
        private void FindControlsSafe()
        {
            _chart = FindControl<Chart>("ChartHistory")
                     ?? FindControl<Chart>("chartHistory")
                     ?? FindFirstControl<Chart>();

            _cmbCurrency = FindControl<ComboBox>("cmbCurrency")
                           ?? FindFirstControl<ComboBox>();

            // ترتيب أدوات التاريخ من فوق لتحت لضمان اختيار "من تاريخ" ثم "إلى تاريخ"
            var pickers = FindAllControls<DateTimePicker>()
                          .OrderBy(p => p.Top)
                          .ToList();

            if (pickers.Count >= 2)
            {
                _dtpFrom = pickers[0];
                _dtpTo = pickers[1];
            }
            else if (pickers.Count == 1)
            {
                _dtpFrom = pickers[0];
            }

            _btnShowChart = FindControl<Button>("btnShowChart")
                            ?? FindAllControls<Button>().FirstOrDefault(b => b.Text.Contains("عرض"));

            _lblStats = FindControl<Label>("lblStats")
                        ?? FindAllControls<Label>().FirstOrDefault(l => l.Text.Contains("عدد الأيام"));

            if (_lblStats == null)
            {
                _lblStats = new Label();
                _lblStats.Name = "lblStats";
                this.Controls.Add(_lblStats);
            }

            _lblTitle = FindAllControls<Label>()
                        .FirstOrDefault(l => l.Text.Contains("التحليل التاريخي"));

            _lblFrom = FindAllControls<Label>()
                       .FirstOrDefault(l => l.Text.Contains("من تاريخ"));

            _lblTo = FindAllControls<Label>()
                     .FirstOrDefault(l => l.Text.Contains("إلى تاريخ"));

            _lblCurrency = FindAllControls<Label>()
                           .FirstOrDefault(l => l.Text.Trim() == "العملة");
        }

        private T FindControl<T>(string name) where T : Control
        {
            return FindControlRecursive<T>(this, name);
        }

        private T FindControlRecursive<T>(Control parent, string name) where T : Control
        {
            foreach (Control c in parent.Controls)
            {
                if (c is T typed && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
                    return typed;

                T found = FindControlRecursive<T>(c, name);
                if (found != null) return found;
            }
            return null;
        }

        private T FindFirstControl<T>() where T : Control
        {
            return FindAllControls<T>().FirstOrDefault();
        }

        private List<T> FindAllControls<T>() where T : Control
        {
            List<T> list = new List<T>();
            CollectControls(this, list);
            return list;
        }

        private void CollectControls<T>(Control parent, List<T> list) where T : Control
        {
            foreach (Control c in parent.Controls)
            {
                if (c is T typed) list.Add(typed);
                CollectControls(c, list);
            }
        }

        // ================= ترتيب وتكبير العناصر تلقائيًا =================
        private void ArrangeControls()
        {
            int w = Math.Max(this.ClientSize.Width, 600);
            int h = Math.Max(this.ClientSize.Height, 400);

            // العنوان في الوسط فوق
            if (_lblTitle != null)
            {
                _lblTitle.AutoSize = false;
                _lblTitle.Width = w - 40;
                _lblTitle.Height = 40;
                _lblTitle.Location = new Point(20, 15);
                _lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
                _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            }

            // صفوف التاريخ والعملة فوق ناحية اليمين/النص زي الصورة
            int rightBlockX = w - 280;

            if (_lblFrom != null)
            {
                _lblFrom.AutoSize = true;
                _lblFrom.Location = new Point(w - 70, 75);
            }
            if (_dtpFrom != null)
            {
                _dtpFrom.Location = new Point(w - 230, 72);
                _dtpFrom.Size = new Size(150, 28);
            }

            if (_lblTo != null)
            {
                _lblTo.AutoSize = true;
                _lblTo.Location = new Point(w - 70, 115);
            }
            if (_dtpTo != null)
            {
                _dtpTo.Location = new Point(w - 230, 112);
                _dtpTo.Size = new Size(150, 28);
            }

            if (_lblCurrency != null)
            {
                _lblCurrency.AutoSize = true;
                _lblCurrency.Location = new Point(w - 450, 75);
            }
            if (_cmbCurrency != null)
            {
                _cmbCurrency.Location = new Point(w - 380, 72);
                _cmbCurrency.Size = new Size(120, 28);
            }

            if (_btnShowChart != null)
            {
                _btnShowChart.Location = new Point(w - 380, 110);
                _btnShowChart.Size = new Size(120, 32);
            }

            // الرسم البياني ياخد أكبر مساحة
            int chartTop = 160;
            int chartLeft = 25;
            int chartWidth = w - 50;
            int chartHeight = Math.Max(200, h - chartTop - 65);

            if (_chart != null)
            {
                _chart.Location = new Point(chartLeft, chartTop);
                _chart.Size = new Size(chartWidth, chartHeight);
            }

            // الإحصائيات تحت الرسم بعرض الرسمة بالظبط
            if (_lblStats != null)
            {
                _lblStats.AutoSize = false;
                _lblStats.Location = new Point(chartLeft, chartTop + chartHeight + 8);
                _lblStats.Size = new Size(chartWidth, 32);
                _lblStats.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                _lblStats.ForeColor = Color.FromArgb(60, 60, 60);
                _lblStats.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        // ================= إعداد الرسم البياني =================
        private void SetupChart()
        {
            if (_chart == null) return;

            _chart.RightToLeft = RightToLeft.No;
            _chart.Series.Clear();
            _chart.ChartAreas.Clear();
            _chart.Legends.Clear();
            _chart.BackColor = Color.White;
            _chart.BorderlineColor = Color.FromArgb(220, 220, 220);
            _chart.BorderlineDashStyle = ChartDashStyle.Solid;

            ChartArea area = new ChartArea("MainArea");
            area.BackColor = Color.White;
            area.BorderColor = Color.FromArgb(220, 220, 220);
            area.BorderDashStyle = ChartDashStyle.Solid;
            area.BorderWidth = 1;

            area.AxisX.Interval = 1;
            area.AxisX.IsReversed = false;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(64, 64, 64);

            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.00";
            area.AxisY.Interval = 0.02;
            area.AxisY.MajorGrid.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(64, 64, 64);

            _chart.ChartAreas.Add(area);

            Series series = new Series("RateSeries");
            series.ChartType = SeriesChartType.Line;
            series.Color = Color.FromArgb(31, 99, 155);
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;
            series.MarkerColor = Color.FromArgb(31, 99, 155);
            series.MarkerBorderColor = Color.FromArgb(31, 99, 155);
            series.IsValueShownAsLabel = false;
            series.XValueType = ChartValueType.String;

            _chart.Series.Add(series);
        }

        // ================= ضبط صيغة التواريخ dd-MM-yyyy =================
        private void SetupDatePickers()
        {
            if (_dtpFrom != null)
            {
                _dtpFrom.RightToLeft = RightToLeft.No; // مهم عشان التاريخ ما ينعكسش
                _dtpFrom.Format = DateTimePickerFormat.Custom;
                _dtpFrom.CustomFormat = "dd-MM-yyyy";
            }

            if (_dtpTo != null)
            {
                _dtpTo.RightToLeft = RightToLeft.No;
                _dtpTo.Format = DateTimePickerFormat.Custom;
                _dtpTo.CustomFormat = "dd-MM-yyyy";
            }

            if (_dtpFrom != null && _dtpTo != null)
            {
                if (_archive.Count > 0)
                {
                    _dtpFrom.Value = _archive.Keys.Min();
                    _dtpTo.Value = _archive.Keys.Max();
                }
                else
                {
                    _dtpFrom.Value = new DateTime(2026, 12, 1);
                    _dtpTo.Value = new DateTime(2026, 12, 5);
                }
            }
        }

        // ================= قراءة ملفات JSON =================
        private void LoadArchiveFromJsonFiles()
        {
            _archive.Clear();

            HashSet<string> foundFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string current = Application.StartupPath;
            for (int level = 0; level < 5 && !string.IsNullOrEmpty(current); level++)
            {
                if (Directory.Exists(current))
                {
                    foreach (string file in Directory.GetFiles(current, "*.json"))
                        foundFiles.Add(file);
                }

                DirectoryInfo parent = Directory.GetParent(current);
                current = parent != null ? parent.FullName : null;
            }

            foreach (string file in foundFiles)
            {
                try
                {
                    string content = File.ReadAllText(file);

                    Match dateMatch = Regex.Match(content, "\"date\"\\s*:\\s*\"([^\"]+)\"");
                    if (!dateMatch.Success) continue;

                    if (!DateTime.TryParseExact(dateMatch.Groups[1].Value, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fileDate))
                        continue;

                    Dictionary<string, decimal> rates =
                        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                    MatchCollection matches = Regex.Matches(
                        content, "\"([A-Za-z]{3})\"\\s*:\\s*([0-9]+(?:\\.[0-9]+)?)");

                    foreach (Match m in matches)
                    {
                        string code = m.Groups[1].Value.ToUpperInvariant();
                        if (decimal.TryParse(m.Groups[2].Value, NumberStyles.Any,
                            CultureInfo.InvariantCulture, out decimal val) && val > 0)
                        {
                            rates[code] = val;
                        }
                    }

                    if (rates.ContainsKey("USD") && rates.Count > 1)
                    {
                        _archive[fileDate.Date] = rates;
                    }
                }
                catch
                {
                }
            }
        }

        // ================= تعبئة قائمة العملات بدون USD =================
        private void LoadCurrencies()
        {
            if (_cmbCurrency == null) return;

            _cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCurrency.Items.Clear();

            HashSet<string> codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var day in _archive.Values)
            {
                foreach (string code in day.Keys)
                {
                    if (!code.Equals("USD", StringComparison.OrdinalIgnoreCase))
                        codes.Add(code.ToUpperInvariant());
                }
            }

            foreach (string code in codes.OrderBy(c => c))
                _cmbCurrency.Items.Add(code);

            if (_cmbCurrency.Items.Contains("ILS"))
                _cmbCurrency.SelectedItem = "ILS";
            else if (_cmbCurrency.Items.Count > 0)
                _cmbCurrency.SelectedIndex = 0;
        }

        // ================= زر عرض الرسم =================
        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (_dtpFrom == null || _dtpTo == null || _cmbCurrency == null || _chart == null)
                return;

            DateTime fromDate = _dtpFrom.Value.Date;
            DateTime toDate = _dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currency = _cmbCurrency.SelectedItem != null
                ? _cmbCurrency.SelectedItem.ToString()
                : "";

            if (string.IsNullOrEmpty(currency) ||
                currency.Equals("USD", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("اختر عملة متاحة (باستثناء الدولار الأمريكي).",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<KeyValuePair<DateTime, decimal>> points =
                new List<KeyValuePair<DateTime, decimal>>();

            foreach (var entry in _archive)
            {
                if (entry.Key < fromDate || entry.Key > toDate) continue;

                if (entry.Value.TryGetValue(currency, out decimal rate) && rate > 0)
                {
                    points.Add(new KeyValuePair<DateTime, decimal>(entry.Key, rate));
                }
            }

            Series series = _chart.Series["RateSeries"];
            series.Points.Clear();

            if (points.Count == 0)
            {
                if (_lblStats != null)
                    _lblStats.Text = "لا توجد بيانات متاحة في الفترة المحددة.";
                return;
            }

            points = points.OrderBy(p => p.Key).ToList();

            decimal minRate = points.Min(p => p.Value);
            decimal maxRate = points.Max(p => p.Value);
            decimal avgRate = points.Average(p => p.Value);

            foreach (var p in points)
            {
                string xLabel = p.Key.ToString("dd-MM", CultureInfo.InvariantCulture);
                series.Points.AddXY(xLabel, (double)p.Value);
            }

            ChartArea area = _chart.ChartAreas["MainArea"];

            double minY = Math.Floor((double)minRate * 50.0) / 50.0;
            double maxY = Math.Ceiling((double)maxRate * 50.0) / 50.0;

            if (maxY <= minY) maxY = minY + 0.02;

            area.AxisY.Minimum = minY;
            area.AxisY.Maximum = maxY;
            area.AxisY.Interval = 0.02;

            if (_lblStats != null)
            {
                _lblStats.Text = string.Format(CultureInfo.InvariantCulture,
                    "عدد الأيام: {0}   |   أدنى: {1:0.0000}   |   أعلى: {2:0.0000}   |   المتوسط: {3:0.0000}",
                    points.Count, minRate, maxRate, avgRate);
            }
        }
    }
}