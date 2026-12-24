using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CurrencyConverterApp5
{
    public partial class RatesForm : Form
    {
        private readonly Dictionary<string, string> currencyNames = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        private Dictionary<DateTime, Dictionary<string, double>> allData = new Dictionary<DateTime, Dictionary<string, double>>();
        private bool isRefreshing = false;
        private bool adjusting = false;
        private bool adjustingGrid = false;

        public RatesForm()
        {
            InitializeComponent();

            this.TopLevel = false;
            this.Dock = DockStyle.Fill;

            var grid = FindControl<DataGridView>(this);
            if (grid != null)
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.ReadOnly = true;
                grid.AllowUserToOrderColumns = false;
                grid.RowHeadersVisible = false;

                // شكل الجدول زي النموذج
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 48, 82);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
                grid.ColumnHeadersHeight = 28;
                grid.DefaultCellStyle.Font = new Font("Tahoma", 9F);
                grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.BackgroundColor = Color.White;

                grid.Resize += (s, e) => AdjustGridColumns();
            }

            var cmb = FindControl<ComboBox>(this);
            if (cmb != null)
            {
                cmb.RightToLeft = RightToLeft.No; // التاريخ يظهر 05-12-2026
                cmb.Width = Math.Max(cmb.Width, 130);
                cmb.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                cmb.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            }

            var btn = FindButton(this);
            if (btn != null)
            {
                btn.Click -= btnImport_Click;
                btn.Click += btnImport_Click;
            }

            this.Shown -= RatesForm_Load;
            this.Shown += RatesForm_Load;
        }

        private static string ToEnglishDigits(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (c >= '٠' && c <= '٩') sb.Append((char)('0' + (c - '٠')));
                else if (c >= '۰' && c <= '۹') sb.Append((char)('0' + (c - '۰')));
                else if (c == '٫' || c == ',') sb.Append('.');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private T FindControl<T>(Control parent) where T : Control
        {
            foreach (Control c in parent.Controls)
            {
                if (c is T) return (T)c;
                var found = FindControl<T>(c);
                if (found != null) return found;
            }
            return null;
        }

        private Label FindLabelByText(Control parent, string textPart)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && lbl.Text != null && lbl.Text.Contains(textPart))
                    return lbl;
                var found = FindLabelByText(c, textPart);
                if (found != null) return found;
            }
            return null;
        }

        private Button FindButton(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button b && (b.Text.Contains("استيراد") || b.Text.ToUpper().Contains("JSON")))
                    return b;
                var found = FindButton(c);
                if (found != null) return found;
            }
            return FindControl<Button>(parent);
        }

        private Label GetCountLabel()
        {
            var lbl = this.Controls.Find("lblCount", true).FirstOrDefault() as Label;
            if (lbl == null) lbl = FindLabelByText(this, "عدد العملات");
            return lbl;
        }

        private void AdjustGridColumns()
        {
            if (adjustingGrid) return;
            var grid = FindControl<DataGridView>(this);
            if (grid == null || grid.Columns.Count < 3) return;

            adjustingGrid = true;
            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                int total = grid.ClientSize.Width;
                if (total < 200) total = 350;

                int col0 = 65;  // الرمز
                int col2 = 95;  // لكل دولار
                int col1 = Math.Max(100, total - col0 - col2 - 4);

                grid.Columns[0].Width = col0;
                grid.Columns[1].Width = col1;
                grid.Columns[2].Width = col2;
            }
            finally
            {
                adjustingGrid = false;
            }
        }

        // ضبط الشاشة عشان تيجي على شمال القائمة الجانبية ومتتداخلش معاها
        private void AdjustWidthToSidebar()
        {
            if (adjusting) return;
            var main = this.FindForm();
            if (main == null || this.Parent == null) return;

            var sidebar = main.Controls.Find("pnlSidebar", true).FirstOrDefault();
            if (sidebar == null) return;

            adjusting = true;
            try
            {
                int availableWidth = main.ClientSize.Width - sidebar.Width - 4;
                if (availableWidth < 350) availableWidth = 350;

                int parentWidth = this.Parent.ClientSize.Width;
                int targetWidth = Math.Min(parentWidth, availableWidth);

                this.Dock = DockStyle.None;
                int x = (this.RightToLeftLayout || main.RightToLeftLayout)
                    ? Math.Max(0, parentWidth - targetWidth)
                    : 0;

                this.Location = new Point(x, 0);
                this.Size = new Size(targetWidth, this.Parent.ClientSize.Height);
            }
            finally
            {
                adjusting = false;
            }

            AdjustGridColumns();
        }

        private void RatesForm_Load(object sender, EventArgs e)
        {
            var main = this.FindForm();
            var sidebar = main != null ? main.Controls.Find("pnlSidebar", true).FirstOrDefault() : null;

            if (main != null)
            {
                main.Resize -= Main_Resize;
                main.Resize += Main_Resize;
            }
            if (sidebar != null)
            {
                sidebar.SizeChanged -= Sidebar_SizeChanged;
                sidebar.SizeChanged += Sidebar_SizeChanged;
            }

            AdjustWidthToSidebar();

            var lbl = GetCountLabel();
            if (lbl != null)
            {
                lbl.Visible = true;
                lbl.BringToFront();
                lbl.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            }

            this.BeginInvoke(new Action(() =>
            {
                AdjustWidthToSidebar();
                LoadInitialFiles();
            }));
        }

        private void Main_Resize(object sender, EventArgs e)
        {
            AdjustWidthToSidebar();
        }

        private void Sidebar_SizeChanged(object sender, EventArgs e)
        {
            AdjustWidthToSidebar();
        }

        private void LoadInitialFiles()
        {
            string[] searchDirs = new[]
            {
                Application.StartupPath,
                Directory.GetCurrentDirectory(),
                Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\.."))
            };

            List<string> files = new List<string>();
            foreach (string dir in searchDirs)
            {
                if (Directory.Exists(dir))
                {
                    files.AddRange(Directory.GetFiles(dir, "*.json"));
                }
            }

            LoadJsonFiles(files.Distinct().ToArray());
        }

        private void LoadJsonFiles(string[] files)
        {
            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);

                    var dateMatch = Regex.Match(json, "\"date\"\\s*:\\s*\"([^\"]+)\"");
                    if (!dateMatch.Success) continue;

                    string dateStr = dateMatch.Groups[1].Value;
                    if (!DateTime.TryParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                        continue;

                    var baseMatch = Regex.Match(json, "\"base\"\\s*:\\s*\"([^\"]+)\"");
                    if (baseMatch.Success && baseMatch.Groups[1].Value != "USD")
                        continue;

                    var ratesBlock = Regex.Match(json, "\"rates\"\\s*:\\s*\\{([^}]*)\\}");
                    if (!ratesBlock.Success) continue;

                    var rates = new Dictionary<string, double>();
                    bool valid = true;

                    var pairMatches = Regex.Matches(ratesBlock.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*(-?\\d+(?:\\.\\d+)?)");
                    foreach (Match m in pairMatches)
                    {
                        string code = m.Groups[1].Value;
                        if (!double.TryParse(m.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) || val <= 0)
                        {
                            valid = false;
                            break;
                        }
                        rates[code] = val;
                    }

                    if (!valid || rates.Count == 0 || !rates.ContainsKey("USD") || Math.Abs(rates["USD"] - 1.0) > 0.0001)
                        continue;

                    allData[date] = rates;
                }
                catch
                {
                    MessageBox.Show("تعذر قراءة الملف: " + Path.GetFileName(file), "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            RefreshDatesCombo();

            if (allData.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات صالحة للعرض.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var grid = FindControl<DataGridView>(this);
                if (grid != null) grid.Rows.Clear();
                var lbl = GetCountLabel();
                if (lbl != null) lbl.Text = "عدد العملات: 0";
            }
        }

        private void RefreshDatesCombo()
        {
            var cmb = FindControl<ComboBox>(this);
            if (cmb == null) return;

            isRefreshing = true;
            cmb.Items.Clear();

            foreach (DateTime d in allData.Keys.OrderBy(x => x))
            {
                cmb.Items.Add(ToEnglishDigits(d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)));
            }

            if (cmb.Items.Count > 0)
            {
                cmb.SelectedIndex = cmb.Items.Count - 1;
            }

            isRefreshing = false;
            ShowRatesForSelectedDate();
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isRefreshing)
                ShowRatesForSelectedDate();
        }

        private void ShowRatesForSelectedDate()
        {
            var cmb = FindControl<ComboBox>(this);
            var grid = FindControl<DataGridView>(this);

            if (cmb == null || grid == null || cmb.SelectedItem == null) return;

            if (!DateTime.TryParseExact(cmb.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                return;

            if (!allData.ContainsKey(date)) return;

            var rates = allData[date];

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.Rows.Clear();

            foreach (var kv in rates)
            {
                string code = kv.Key;
                string name = currencyNames.ContainsKey(code) ? currencyNames[code] : code;
                string rateStr = ToEnglishDigits(kv.Value.ToString("0.0000", CultureInfo.InvariantCulture));
                grid.Rows.Add(code, name, rateStr);
            }

            AdjustGridColumns();

            var lbl = GetCountLabel();
            if (lbl != null)
            {
                lbl.Visible = true;
                lbl.BringToFront();
                lbl.Text = "عدد العملات: " + ToEnglishDigits(grid.Rows.Count.ToString(CultureInfo.InvariantCulture));
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadJsonFiles(ofd.FileNames);
                    MessageBox.Show("تم استيراد الملفات بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}