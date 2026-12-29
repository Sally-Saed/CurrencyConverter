namespace تحويل_العملات.Forms
{
    partial class HistoryForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.chartHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblMaxRate = new System.Windows.Forms.Label();
            this.lblMaxTitle = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblMinRate = new System.Windows.Forms.Label();
            this.lblMinTitle = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblDaysCount = new System.Windows.Forms.Label();
            this.lblDaysTitle = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblAverageRate = new System.Windows.Forms.Label();
            this.lblAverageTitle = new System.Windows.Forms.Label();
            this.pnlFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(30, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(650, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحليل التاريخي لأسعار العملات";
            // 
            // pnlFilters
            // 
            this.pnlFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilters.Controls.Add(this.btnAnalyze);
            this.pnlFilters.Controls.Add(this.cmbCurrency);
            this.pnlFilters.Controls.Add(this.lblCurrency);
            this.pnlFilters.Controls.Add(this.dtpToDate);
            this.pnlFilters.Controls.Add(this.lblToDate);
            this.pnlFilters.Controls.Add(this.dtpFromDate);
            this.pnlFilters.Controls.Add(this.lblFromDate);
            this.pnlFilters.Location = new System.Drawing.Point(30, 78);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(730, 125);
            this.pnlFilters.TabIndex = 1;
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAnalyze.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalyze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyze.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalyze.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAnalyze.Location = new System.Drawing.Point(135, 65);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(197, 37);
            this.btnAnalyze.TabIndex = 6;
            this.btnAnalyze.Text = "عرض الرسم";
            this.btnAnalyze.UseVisualStyleBackColor = false;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(135, 19);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(121, 24);
            this.cmbCurrency.TabIndex = 5;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrency.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblCurrency.Location = new System.Drawing.Point(275, 20);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(61, 24);
            this.lblCurrency.TabIndex = 4;
            this.lblCurrency.Text = "العملة";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(421, 78);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(200, 24);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblToDate.Location = new System.Drawing.Point(627, 77);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(86, 24);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "إلى تاريخ";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(421, 20);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(200, 24);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFromDate.Location = new System.Drawing.Point(627, 19);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(80, 24);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "من تاريخ";
            // 
            // chartHistory
            // 
            this.chartHistory.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chartHistory.BorderlineColor = System.Drawing.Color.MidnightBlue;
            this.chartHistory.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.Name = "ChartArea1";
            this.chartHistory.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartHistory.Legends.Add(legend2);
            this.chartHistory.Location = new System.Drawing.Point(30, 209);
            this.chartHistory.Name = "chartHistory";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartHistory.Series.Add(series2);
            this.chartHistory.Size = new System.Drawing.Size(730, 253);
            this.chartHistory.TabIndex = 2;
            this.chartHistory.Text = "chart1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblMaxRate);
            this.panel1.Controls.Add(this.lblMaxTitle);
            this.panel1.Location = new System.Drawing.Point(30, 468);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 59);
            this.panel1.TabIndex = 3;
            // 
            // lblMaxRate
            // 
            this.lblMaxRate.AutoSize = true;
            this.lblMaxRate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxRate.Location = new System.Drawing.Point(70, 31);
            this.lblMaxRate.Name = "lblMaxRate";
            this.lblMaxRate.Size = new System.Drawing.Size(0, 21);
            this.lblMaxRate.TabIndex = 1;
            this.lblMaxRate.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblMaxTitle
            // 
            this.lblMaxTitle.AutoSize = true;
            this.lblMaxTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMaxTitle.Location = new System.Drawing.Point(41, 5);
            this.lblMaxTitle.Name = "lblMaxTitle";
            this.lblMaxTitle.Size = new System.Drawing.Size(84, 21);
            this.lblMaxTitle.TabIndex = 0;
            this.lblMaxTitle.Text = "أعلى سعر";
            this.lblMaxTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblMinRate);
            this.panel2.Controls.Add(this.lblMinTitle);
            this.panel2.Location = new System.Drawing.Point(206, 468);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(170, 59);
            this.panel2.TabIndex = 4;
            // 
            // lblMinRate
            // 
            this.lblMinRate.AutoSize = true;
            this.lblMinRate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinRate.Location = new System.Drawing.Point(76, 31);
            this.lblMinRate.Name = "lblMinRate";
            this.lblMinRate.Size = new System.Drawing.Size(0, 21);
            this.lblMinRate.TabIndex = 2;
            this.lblMinRate.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblMinTitle
            // 
            this.lblMinTitle.AutoSize = true;
            this.lblMinTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMinTitle.Location = new System.Drawing.Point(48, 5);
            this.lblMinTitle.Name = "lblMinTitle";
            this.lblMinTitle.Size = new System.Drawing.Size(70, 21);
            this.lblMinTitle.TabIndex = 0;
            this.lblMinTitle.Text = "أقل سعر";
            this.lblMinTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblDaysCount);
            this.panel3.Controls.Add(this.lblDaysTitle);
            this.panel3.Location = new System.Drawing.Point(382, 468);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(170, 59);
            this.panel3.TabIndex = 5;
            // 
            // lblDaysCount
            // 
            this.lblDaysCount.AutoSize = true;
            this.lblDaysCount.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaysCount.Location = new System.Drawing.Point(76, 32);
            this.lblDaysCount.Name = "lblDaysCount";
            this.lblDaysCount.Size = new System.Drawing.Size(0, 21);
            this.lblDaysCount.TabIndex = 3;
            this.lblDaysCount.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblDaysTitle
            // 
            this.lblDaysTitle.AutoSize = true;
            this.lblDaysTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaysTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDaysTitle.Location = new System.Drawing.Point(51, 5);
            this.lblDaysTitle.Name = "lblDaysTitle";
            this.lblDaysTitle.Size = new System.Drawing.Size(76, 21);
            this.lblDaysTitle.TabIndex = 0;
            this.lblDaysTitle.Text = "عدد الأيام";
            this.lblDaysTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblAverageRate);
            this.panel4.Controls.Add(this.lblAverageTitle);
            this.panel4.Location = new System.Drawing.Point(558, 468);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(170, 59);
            this.panel4.TabIndex = 6;
            // 
            // lblAverageRate
            // 
            this.lblAverageRate.AutoSize = true;
            this.lblAverageRate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageRate.Location = new System.Drawing.Point(76, 31);
            this.lblAverageRate.Name = "lblAverageRate";
            this.lblAverageRate.Size = new System.Drawing.Size(0, 21);
            this.lblAverageRate.TabIndex = 4;
            this.lblAverageRate.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblAverageTitle
            // 
            this.lblAverageTitle.AutoSize = true;
            this.lblAverageTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblAverageTitle.Location = new System.Drawing.Point(31, 5);
            this.lblAverageTitle.Name = "lblAverageTitle";
            this.lblAverageTitle.Size = new System.Drawing.Size(109, 21);
            this.lblAverageTitle.TabIndex = 0;
            this.lblAverageTitle.Text = "متوسط السعر";
            this.lblAverageTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // HistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.lblTitle);
            this.Name = "HistoryForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "التحليل التاريخي لأسعار العملات";
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistory;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblMaxTitle;
        private System.Windows.Forms.Label lblMinTitle;
        private System.Windows.Forms.Label lblDaysTitle;
        private System.Windows.Forms.Label lblAverageTitle;
        private System.Windows.Forms.Label lblMaxRate;
        private System.Windows.Forms.Label lblMinRate;
        private System.Windows.Forms.Label lblDaysCount;
        private System.Windows.Forms.Label lblAverageRate;
    }
}