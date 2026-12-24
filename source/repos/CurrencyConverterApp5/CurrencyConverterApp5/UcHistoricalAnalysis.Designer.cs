namespace CurrencyConverterApp5
{
    partial class UcHistoricalAnalysis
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblForm = new System.Windows.Forms.Label();
            this.dtpForm = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cmpCurrency = new System.Windows.Forms.ComboBox();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.chartHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTitle.Location = new System.Drawing.Point(471, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(214, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحليل التاريخي مقابل الدولار ";
            // 
            // lblForm
            // 
            this.lblForm.AutoSize = true;
            this.lblForm.Location = new System.Drawing.Point(573, 80);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(64, 19);
            this.lblForm.TabIndex = 1;
            this.lblForm.Text = "من تاريخ";
            // 
            // dtpForm
            // 
            this.dtpForm.CustomFormat = "dd-MM-YYYY";
            this.dtpForm.Location = new System.Drawing.Point(342, 80);
            this.dtpForm.Name = "dtpForm";
            this.dtpForm.Size = new System.Drawing.Size(200, 27);
            this.dtpForm.TabIndex = 2;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(573, 126);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(69, 19);
            this.lblTo.TabIndex = 3;
            this.lblTo.Text = "الى تاريخ";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Location = new System.Drawing.Point(342, 120);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(200, 27);
            this.dtpTo.TabIndex = 4;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Location = new System.Drawing.Point(208, 88);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(56, 19);
            this.lblCurrency.TabIndex = 5;
            this.lblCurrency.Text = "العملة ";
            // 
            // cmpCurrency
            // 
            this.cmpCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmpCurrency.FormattingEnabled = true;
            this.cmpCurrency.Location = new System.Drawing.Point(69, 80);
            this.cmpCurrency.Name = "cmpCurrency";
            this.cmpCurrency.Size = new System.Drawing.Size(121, 27);
            this.cmpCurrency.TabIndex = 6;
            // 
            // btnShowChart
            // 
            this.btnShowChart.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnShowChart.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnShowChart.Location = new System.Drawing.Point(69, 113);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(121, 34);
            this.btnShowChart.TabIndex = 7;
            this.btnShowChart.Text = "عرض الرسم ";
            this.btnShowChart.UseVisualStyleBackColor = false;
            // 
            // lblStats
            // 
            this.lblStats.Location = new System.Drawing.Point(91, 433);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(465, 23);
            this.lblStats.TabIndex = 8;
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // chartHistory
            // 
            chartArea2.Name = "ChartArea1";
            this.chartHistory.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartHistory.Legends.Add(legend2);
            this.chartHistory.Location = new System.Drawing.Point(58, 161);
            this.chartHistory.Name = "chartHistory";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartHistory.Series.Add(series2);
            this.chartHistory.Size = new System.Drawing.Size(529, 260);
            this.chartHistory.TabIndex = 9;
            this.chartHistory.Text = "اداة الرسم البياني ";
            // 
            // UcHistoricalAnalysis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnShowChart);
            this.Controls.Add(this.cmpCurrency);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpForm);
            this.Controls.Add(this.lblForm);
            this.Controls.Add(this.lblTitle);
            this.Name = "UcHistoricalAnalysis";
            this.Size = new System.Drawing.Size(717, 461);
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblForm;
        private System.Windows.Forms.DateTimePicker dtpForm;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmpCurrency;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistory;
    }
}
