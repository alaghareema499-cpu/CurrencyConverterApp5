namespace CurrencyConverterApp5
{
    partial class FrmConverter
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblForm = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.btnSwap = new System.Windows.Forms.Button();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.lblLatestDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTitle.Location = new System.Drawing.Point(65, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(108, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تحويل العملات ";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(65, 79);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 19);
            this.lblDate.TabIndex = 1;
            // 
            // cmbFrom
            // 
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(298, 114);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(168, 27);
            this.cmbFrom.TabIndex = 2;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(298, 164);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(168, 27);
            this.txtAmount.TabIndex = 3;
            // 
            // lblForm
            // 
            this.lblForm.AutoSize = true;
            this.lblForm.Location = new System.Drawing.Point(192, 122);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(73, 19);
            this.lblForm.TabIndex = 4;
            this.lblForm.Text = "من عملة ";
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(211, 172);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(54, 19);
            this.lblAmount.TabIndex = 5;
            this.lblAmount.Text = "المبلغ ";
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnSwap.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnSwap.Location = new System.Drawing.Point(298, 216);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(168, 36);
            this.btnSwap.TabIndex = 6;
            this.btnSwap.Text = "تبديل العملة ";
            this.btnSwap.UseVisualStyleBackColor = false;
            // 
            // cmbTo
            // 
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(298, 267);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(174, 27);
            this.cmbTo.TabIndex = 7;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(214, 275);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(78, 19);
            this.lblTo.TabIndex = 8;
            this.lblTo.Text = "الى عملة ";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(158, 316);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(134, 19);
            this.lblResult.TabIndex = 9;
            this.lblResult.Text = "المبلغ بعد التحويل ";
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(298, 308);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(174, 27);
            this.txtResult.TabIndex = 10;
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(294, 398);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(172, 19);
            this.lblRate.TabIndex = 11;
            this.lblRate.Text = "1 USD = 3.283900 ILS";
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnAddFavorite.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAddFavorite.Location = new System.Drawing.Point(258, 353);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(133, 32);
            this.btnAddFavorite.TabIndex = 12;
            this.btnAddFavorite.Text = "اضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnConvert.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnConvert.Location = new System.Drawing.Point(397, 353);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(75, 32);
            this.btnConvert.TabIndex = 13;
            this.btnConvert.Text = "تحويل ";
            this.btnConvert.UseVisualStyleBackColor = false;
            // 
            // lblLatestDate
            // 
            this.lblLatestDate.AutoSize = true;
            this.lblLatestDate.Location = new System.Drawing.Point(100, 78);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblLatestDate.Size = new System.Drawing.Size(137, 19);
            this.lblLatestDate.TabIndex = 14;
            this.lblLatestDate.Text = "احدث تاريخ للاسعار";
            // 
            // FrmConverter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 416);
            this.Controls.Add(this.lblLatestDate);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblForm);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblTitle);
            this.Name = "FrmConverter";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "FrmConverter";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblForm;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblLatestDate;
    }
}