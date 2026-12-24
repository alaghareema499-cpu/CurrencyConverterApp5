using System;
using System.Windows.Forms;

namespace CurrencyConverterApp5
{
    public partial class FrmFavorites1 : Form
    {
        public FrmFavorites1()
        {
            InitializeComponent();

            btnUsePair.Click += btnUsePair_Click;
            btnDelete.Click += btnDelete_Click;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;

            RefreshGrid();
        }

        public void RefreshGrid()
        {
            dgvFavorites.Rows.Clear();

            foreach (var pair in FrmConverter.Favorites)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private DataGridViewRow GetCurrentRow()
        {
            if (dgvFavorites.CurrentRow != null)
                return dgvFavorites.CurrentRow;

            if (dgvFavorites.SelectedRows.Count > 0)
                return dgvFavorites.SelectedRows[0];

            if (dgvFavorites.SelectedCells.Count > 0)
                return dgvFavorites.SelectedCells[0].OwningRow;

            return null;
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // تجاهل رؤوس الأعمدة

            var row = dgvFavorites.Rows[e.RowIndex];
            UsePairFromRow(row);
        }

        private void UseSelectedPair()
        {
            var row = GetCurrentRow();
            if (row == null)
            {
                MessageBox.Show("اختر صفاً أولاً.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            UsePairFromRow(row);
        }

        private void UsePairFromRow(DataGridViewRow row)
        {
            string from = row.Cells[0].Value?.ToString();
            string to = row.Cells[1].Value?.ToString();

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return;

            var converter = new FrmConverter();
            converter.SelectPair(from, to);
            converter.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var row = GetCurrentRow();
            if (row == null)
            {
                MessageBox.Show("اختر صفاً للحذف.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string from = row.Cells[0].Value?.ToString();
            string to = row.Cells[1].Value?.ToString();

            var item = FrmConverter.Favorites.Find(f =>
                string.Equals(f.Item1, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(f.Item2, to, StringComparison.OrdinalIgnoreCase));

            if (item != null)
                FrmConverter.Favorites.Remove(item);

            RefreshGrid();
        }
    }
} 