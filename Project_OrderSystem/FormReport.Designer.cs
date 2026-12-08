namespace Project_OrderSystem
{
    partial class FormReport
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDaily = new System.Windows.Forms.Button();
            this.btnWeekly = new System.Windows.Forms.Button();
            this.btnMonthly = new System.Windows.Forms.Button();
            this.btnSeasonly = new System.Windows.Forms.Button();
            this.btnQuery = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.lblStart = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblOrderCount = new System.Windows.Forms.Label();
            this.lblAvgPrice = new System.Windows.Forms.Label();
            this.panelQuery = new System.Windows.Forms.Panel();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelQuery.SuspendLayout();
            this.panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "報表統計";
            // 
            // btnDaily
            // 
            this.btnDaily.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnDaily.Location = new System.Drawing.Point(46, 18);
            this.btnDaily.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnDaily.Name = "btnDaily";
            this.btnDaily.Size = new System.Drawing.Size(99, 37);
            this.btnDaily.TabIndex = 1;
            this.btnDaily.Text = "日報";
            this.btnDaily.UseVisualStyleBackColor = true;
            this.btnDaily.Click += new System.EventHandler(this.btnDaily_Click);
            // 
            // btnWeekly
            // 
            this.btnWeekly.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnWeekly.Location = new System.Drawing.Point(159, 18);
            this.btnWeekly.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnWeekly.Name = "btnWeekly";
            this.btnWeekly.Size = new System.Drawing.Size(99, 37);
            this.btnWeekly.TabIndex = 1;
            this.btnWeekly.Text = "周報";
            this.btnWeekly.UseVisualStyleBackColor = true;
            this.btnWeekly.Click += new System.EventHandler(this.btnWeekly_Click);
            // 
            // btnMonthly
            // 
            this.btnMonthly.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnMonthly.Location = new System.Drawing.Point(46, 59);
            this.btnMonthly.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnMonthly.Name = "btnMonthly";
            this.btnMonthly.Size = new System.Drawing.Size(99, 37);
            this.btnMonthly.TabIndex = 1;
            this.btnMonthly.Text = "月報";
            this.btnMonthly.UseVisualStyleBackColor = true;
            this.btnMonthly.Click += new System.EventHandler(this.btnMonthly_Click);
            // 
            // btnSeasonly
            // 
            this.btnSeasonly.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSeasonly.Location = new System.Drawing.Point(159, 59);
            this.btnSeasonly.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnSeasonly.Name = "btnSeasonly";
            this.btnSeasonly.Size = new System.Drawing.Size(99, 37);
            this.btnSeasonly.TabIndex = 1;
            this.btnSeasonly.Text = "季報";
            this.btnSeasonly.UseVisualStyleBackColor = true;
            this.btnSeasonly.Click += new System.EventHandler(this.btnSeasonly_Click);
            // 
            // btnQuery
            // 
            this.btnQuery.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnQuery.Location = new System.Drawing.Point(553, 21);
            this.btnQuery.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(127, 68);
            this.btnQuery.TabIndex = 1;
            this.btnQuery.Text = "查詢";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dateTimePicker1.Location = new System.Drawing.Point(382, 21);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(148, 29);
            this.dateTimePicker1.TabIndex = 2;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dateTimePicker2.Location = new System.Drawing.Point(382, 60);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(148, 29);
            this.dateTimePicker2.TabIndex = 2;
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblStart.Location = new System.Drawing.Point(282, 24);
            this.lblStart.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(86, 24);
            this.lblStart.TabIndex = 3;
            this.lblStart.Text = "起始時間";
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblEnd.Location = new System.Drawing.Point(282, 65);
            this.lblEnd.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(86, 24);
            this.lblEnd.TabIndex = 3;
            this.lblEnd.Text = "結束時間";
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTotalRevenue.Location = new System.Drawing.Point(14, 14);
            this.lblTotalRevenue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(96, 24);
            this.lblTotalRevenue.TabIndex = 3;
            this.lblTotalRevenue.Text = "總營業額 :";
            // 
            // lblOrderCount
            // 
            this.lblOrderCount.AutoSize = true;
            this.lblOrderCount.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblOrderCount.Location = new System.Drawing.Point(213, 14);
            this.lblOrderCount.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblOrderCount.Name = "lblOrderCount";
            this.lblOrderCount.Size = new System.Drawing.Size(96, 24);
            this.lblOrderCount.TabIndex = 3;
            this.lblOrderCount.Text = "訂單筆數 :";
            // 
            // lblAvgPrice
            // 
            this.lblAvgPrice.AutoSize = true;
            this.lblAvgPrice.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblAvgPrice.Location = new System.Drawing.Point(459, 14);
            this.lblAvgPrice.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblAvgPrice.Name = "lblAvgPrice";
            this.lblAvgPrice.Size = new System.Drawing.Size(115, 24);
            this.lblAvgPrice.TabIndex = 3;
            this.lblAvgPrice.Text = "平均客單價 :";
            // 
            // panelQuery
            // 
            this.panelQuery.Controls.Add(this.btnDaily);
            this.panelQuery.Controls.Add(this.btnQuery);
            this.panelQuery.Controls.Add(this.lblEnd);
            this.panelQuery.Controls.Add(this.btnWeekly);
            this.panelQuery.Controls.Add(this.btnMonthly);
            this.panelQuery.Controls.Add(this.btnSeasonly);
            this.panelQuery.Controls.Add(this.dateTimePicker1);
            this.panelQuery.Controls.Add(this.lblStart);
            this.panelQuery.Controls.Add(this.dateTimePicker2);
            this.panelQuery.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelQuery.Location = new System.Drawing.Point(0, 40);
            this.panelQuery.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelQuery.Name = "panelQuery";
            this.panelQuery.Size = new System.Drawing.Size(1904, 114);
            this.panelQuery.TabIndex = 4;
            // 
            // panelSummary
            // 
            this.panelSummary.Controls.Add(this.lblTotalRevenue);
            this.panelSummary.Controls.Add(this.lblOrderCount);
            this.panelSummary.Controls.Add(this.lblAvgPrice);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.Location = new System.Drawing.Point(0, 154);
            this.panelSummary.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(1904, 50);
            this.panelSummary.TabIndex = 4;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(0, 204);
            this.chart1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(1904, 837);
            this.chart1.TabIndex = 5;
            this.chart1.Text = "chart1";
            // 
            // FormReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelQuery);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "FormReport";
            this.Text = "報表統計";
            this.Load += new System.EventHandler(this.FormReport_Load);
            this.panelQuery.ResumeLayout(false);
            this.panelQuery.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDaily;
        private System.Windows.Forms.Button btnWeekly;
        private System.Windows.Forms.Button btnMonthly;
        private System.Windows.Forms.Button btnSeasonly;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblOrderCount;
        private System.Windows.Forms.Label lblAvgPrice;
        private System.Windows.Forms.Panel panelQuery;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}