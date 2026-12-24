using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp5
{
    public partial class MainForm : Form
    {
        private RatesForm ratesForm;
        private FrmConverter converterForm;

        public MainForm()
        {
            InitializeComponent();
            this.Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            SetRatesBounds();
        }

        // دالة لإخفاء ومسح كل الشاشات القديمة قبل فتح أي شاشة جديدة
        private void HideAllScreens()
        {
            if (converterForm != null) converterForm.Hide();
            if (ratesForm != null) ratesForm.Hide();

            // إزالة شاشة المفضلة القديمة إن وجدت
            for (int i = this.Controls.Count - 1; i >= 0; i--)
            {
                if (this.Controls[i] is FrmFavorites1)
                {
                    Control old = this.Controls[i];
                    this.Controls.Remove(old);
                    old.Dispose();
                }
            }

            // مسح وإخفاء بانل التحليل التاريخي
            if (pnlContent != null)
            {
                pnlContent.Controls.Clear();
                pnlContent.Visible = false;
            }

            // إخفاء نصوص الرئيسية
            lblTitle.Visible = false;
            lblWelcome.Visible = false;
            lblDescription.Visible = false;
            lblChoose.Visible = false;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            HideAllScreens();

            lblTitle.Visible = true;
            lblWelcome.Visible = true;
            lblDescription.Visible = true;
            lblChoose.Visible = true;

            lblTitle.BringToFront();
            lblWelcome.BringToFront();
            lblDescription.BringToFront();
            lblChoose.BringToFront();
            pnlSidebar.BringToFront();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            HideAllScreens();

            if (ratesForm == null || ratesForm.IsDisposed)
            {
                ratesForm = new RatesForm();
                ratesForm.TopLevel = false;
                ratesForm.FormBorderStyle = FormBorderStyle.None;
                this.Controls.Add(ratesForm);
            }

            SetRatesBounds();

            ratesForm.Show();
            ratesForm.BringToFront();
            pnlSidebar.BringToFront();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (pnlSidebar.Width == 200)
                pnlSidebar.Width = 60;
            else
                pnlSidebar.Width = 200;

            SetRatesBounds();
            pnlSidebar.BringToFront();
        }

        private void SetRatesBounds()
        {
            if (ratesForm == null) return;

            int w = this.ClientSize.Width - pnlSidebar.Width - 6;
            if (w < 300) w = 300;

            int x = 0;
            if (this.RightToLeftLayout)
                x = pnlSidebar.Width + 6;

            ratesForm.Bounds = new Rectangle(x, 0, w, this.ClientSize.Height);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            HideAllScreens();

            if (converterForm == null || converterForm.IsDisposed)
            {
                converterForm = new FrmConverter();
                converterForm.TopLevel = false;
                converterForm.FormBorderStyle = FormBorderStyle.None;
                this.Controls.Add(converterForm);
            }

            int w = this.ClientSize.Width - pnlSidebar.Width - 6;
            if (w < 300) w = 300;
            int x = this.RightToLeftLayout ? pnlSidebar.Width + 6 : 0;

            converterForm.Bounds = new Rectangle(x, 0, w, this.ClientSize.Height);
            converterForm.Show();
            converterForm.BringToFront();
            pnlSidebar.BringToFront();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            HideAllScreens();

            FrmFavorites1 favForm = new FrmFavorites1();
            favForm.TopLevel = false;
            favForm.FormBorderStyle = FormBorderStyle.None;
            this.Controls.Add(favForm);

            int x = this.RightToLeftLayout ? pnlSidebar.Width + 6 : 0;
            int w = this.ClientSize.Width - pnlSidebar.Width - 6;
            if (w < 300) w = 300;

            favForm.Bounds = new Rectangle(x, 0, w, this.ClientSize.Height);
            favForm.Show();
            favForm.BringToFront();
            pnlSidebar.BringToFront();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HideAllScreens();

            if (pnlContent != null)
            {
                pnlContent.Visible = true;
                pnlContent.BringToFront();

                UcHistoricalAnalysis ucHistorical = new UcHistoricalAnalysis();
                ucHistorical.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(ucHistorical);
                ucHistorical.BringToFront();
            }

            pnlSidebar.BringToFront();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // 1) إخفاء ومسح كل الشاشات المفتوحة
            HideAllScreens();

            // 2) مسح المفضلة من الذاكرة
            ClearFavorites();

            // 3) فتح شاشة الدخول
            Form1 login = new Form1();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
            this.Hide();
        }

        private void ClearFavorites()
        {
            FrmConverter.Favorites.Clear();
        }
    }
}