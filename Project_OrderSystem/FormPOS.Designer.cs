namespace Project_OrderSystem
{
    partial class FormPOS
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelDataGridViewOrder = new System.Windows.Forms.Panel();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.panel1Bottom = new System.Windows.Forms.Panel();
            this.ibtnReport = new FontAwesome.Sharp.IconButton();
            this.panelQuery = new System.Windows.Forms.Panel();
            this.cboxStatus = new System.Windows.Forms.ComboBox();
            this.txtSearchBar = new System.Windows.Forms.TextBox();
            this.ibtnSearch = new FontAwesome.Sharp.IconButton();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.panelDataGridViewOrderDetails = new System.Windows.Forms.Panel();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();
            this.panel2Bottm = new System.Windows.Forms.Panel();
            this.ibtnNextStatus = new FontAwesome.Sharp.IconButton();
            this.ibtnCancel = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.panelOrderDetail = new System.Windows.Forms.Panel();
            this.lblOrderID = new System.Windows.Forms.Label();
            this.lblOrderStatus = new System.Windows.Forms.Label();
            this.lblOrderTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelDataGridViewOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.panel1Bottom.SuspendLayout();
            this.panelQuery.SuspendLayout();
            this.panelDataGridViewOrderDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.panel2Bottm.SuspendLayout();
            this.panelOrderDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panelDataGridViewOrder);
            this.splitContainer1.Panel1.Controls.Add(this.panel1Bottom);
            this.splitContainer1.Panel1.Controls.Add(this.panelQuery);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panelDataGridViewOrderDetails);
            this.splitContainer1.Panel2.Controls.Add(this.panel2Bottm);
            this.splitContainer1.Panel2.Controls.Add(this.panelOrderDetail);
            this.splitContainer1.Size = new System.Drawing.Size(1904, 1041);
            this.splitContainer1.SplitterDistance = 1004;
            this.splitContainer1.SplitterWidth = 2;
            this.splitContainer1.TabIndex = 0;
            // 
            // panelDataGridViewOrder
            // 
            this.panelDataGridViewOrder.Controls.Add(this.dgvOrders);
            this.panelDataGridViewOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDataGridViewOrder.Location = new System.Drawing.Point(0, 123);
            this.panelDataGridViewOrder.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelDataGridViewOrder.Name = "panelDataGridViewOrder";
            this.panelDataGridViewOrder.Size = new System.Drawing.Size(1004, 849);
            this.panelDataGridViewOrder.TabIndex = 9;
            // 
            // dgvOrders
            // 
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvOrders.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.RowHeadersWidth = 82;
            this.dgvOrders.RowTemplate.Height = 38;
            this.dgvOrders.Size = new System.Drawing.Size(1004, 849);
            this.dgvOrders.TabIndex = 6;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);
            // 
            // panel1Bottom
            // 
            this.panel1Bottom.Controls.Add(this.ibtnReport);
            this.panel1Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1Bottom.Location = new System.Drawing.Point(0, 972);
            this.panel1Bottom.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panel1Bottom.Name = "panel1Bottom";
            this.panel1Bottom.Size = new System.Drawing.Size(1004, 69);
            this.panel1Bottom.TabIndex = 8;
            // 
            // ibtnReport
            // 
            this.ibtnReport.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ibtnReport.IconChar = FontAwesome.Sharp.IconChar.ChartBar;
            this.ibtnReport.IconColor = System.Drawing.Color.Black;
            this.ibtnReport.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.ibtnReport.IconSize = 14;
            this.ibtnReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnReport.Location = new System.Drawing.Point(300, 18);
            this.ibtnReport.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.ibtnReport.Name = "ibtnReport";
            this.ibtnReport.Size = new System.Drawing.Size(107, 32);
            this.ibtnReport.TabIndex = 7;
            this.ibtnReport.Text = "報表統計";
            this.ibtnReport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnReport.UseVisualStyleBackColor = true;
            this.ibtnReport.Click += new System.EventHandler(this.ibtnReport_Click);
            // 
            // panelQuery
            // 
            this.panelQuery.Controls.Add(this.cboxStatus);
            this.panelQuery.Controls.Add(this.txtSearchBar);
            this.panelQuery.Controls.Add(this.ibtnSearch);
            this.panelQuery.Controls.Add(this.dtpStart);
            this.panelQuery.Controls.Add(this.label5);
            this.panelQuery.Controls.Add(this.label4);
            this.panelQuery.Controls.Add(this.lblEnd);
            this.panelQuery.Controls.Add(this.lblStart);
            this.panelQuery.Controls.Add(this.dtpEnd);
            this.panelQuery.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelQuery.Location = new System.Drawing.Point(0, 40);
            this.panelQuery.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelQuery.Name = "panelQuery";
            this.panelQuery.Size = new System.Drawing.Size(1004, 83);
            this.panelQuery.TabIndex = 6;
            // 
            // cboxStatus
            // 
            this.cboxStatus.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cboxStatus.FormattingEnabled = true;
            this.cboxStatus.Location = new System.Drawing.Point(272, 22);
            this.cboxStatus.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.cboxStatus.Name = "cboxStatus";
            this.cboxStatus.Size = new System.Drawing.Size(143, 32);
            this.cboxStatus.TabIndex = 5;
            // 
            // txtSearchBar
            // 
            this.txtSearchBar.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtSearchBar.Location = new System.Drawing.Point(92, 20);
            this.txtSearchBar.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.txtSearchBar.Name = "txtSearchBar";
            this.txtSearchBar.Size = new System.Drawing.Size(128, 32);
            this.txtSearchBar.TabIndex = 1;
            // 
            // ibtnSearch
            // 
            this.ibtnSearch.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ibtnSearch.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.ibtnSearch.IconColor = System.Drawing.Color.Black;
            this.ibtnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnSearch.IconSize = 14;
            this.ibtnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnSearch.Location = new System.Drawing.Point(913, 24);
            this.ibtnSearch.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.ibtnSearch.Name = "ibtnSearch";
            this.ibtnSearch.Size = new System.Drawing.Size(73, 30);
            this.ibtnSearch.TabIndex = 2;
            this.ibtnSearch.Text = "搜尋";
            this.ibtnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnSearch.UseVisualStyleBackColor = true;
            this.ibtnSearch.Click += new System.EventHandler(this.ibtnSearch_Click);
            // 
            // dtpStart
            // 
            this.dtpStart.CalendarFont = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dtpStart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dtpStart.Location = new System.Drawing.Point(511, 25);
            this.dtpStart.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(147, 29);
            this.dtpStart.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(222, 25);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "狀態";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(10, 23);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 24);
            this.label4.TabIndex = 4;
            this.label4.Text = "訂單ID";
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblEnd.Location = new System.Drawing.Point(660, 28);
            this.lblEnd.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(86, 24);
            this.lblEnd.TabIndex = 4;
            this.lblEnd.Text = "結束時間";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblStart.Location = new System.Drawing.Point(423, 28);
            this.lblStart.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(86, 24);
            this.lblStart.TabIndex = 4;
            this.lblStart.Text = "起始時間";
            // 
            // dtpEnd
            // 
            this.dtpEnd.CalendarFont = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dtpEnd.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dtpEnd.Location = new System.Drawing.Point(748, 25);
            this.dtpEnd.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(147, 29);
            this.dtpEnd.TabIndex = 3;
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
            this.label1.Text = "訂單總覽";
            // 
            // panelDataGridViewOrderDetails
            // 
            this.panelDataGridViewOrderDetails.Controls.Add(this.dgvOrderDetails);
            this.panelDataGridViewOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDataGridViewOrderDetails.Location = new System.Drawing.Point(0, 124);
            this.panelDataGridViewOrderDetails.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelDataGridViewOrderDetails.Name = "panelDataGridViewOrderDetails";
            this.panelDataGridViewOrderDetails.Size = new System.Drawing.Size(898, 848);
            this.panelDataGridViewOrderDetails.TabIndex = 4;
            // 
            // dgvOrderDetails
            // 
            this.dgvOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderDetails.Location = new System.Drawing.Point(0, 0);
            this.dgvOrderDetails.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.RowHeadersWidth = 82;
            this.dgvOrderDetails.RowTemplate.Height = 38;
            this.dgvOrderDetails.Size = new System.Drawing.Size(898, 848);
            this.dgvOrderDetails.TabIndex = 2;
            // 
            // panel2Bottm
            // 
            this.panel2Bottm.Controls.Add(this.ibtnNextStatus);
            this.panel2Bottm.Controls.Add(this.ibtnCancel);
            this.panel2Bottm.Controls.Add(this.iconButton1);
            this.panel2Bottm.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2Bottm.Location = new System.Drawing.Point(0, 972);
            this.panel2Bottm.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panel2Bottm.Name = "panel2Bottm";
            this.panel2Bottm.Size = new System.Drawing.Size(898, 69);
            this.panel2Bottm.TabIndex = 3;
            // 
            // ibtnNextStatus
            // 
            this.ibtnNextStatus.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ibtnNextStatus.IconChar = FontAwesome.Sharp.IconChar.ForwardStep;
            this.ibtnNextStatus.IconColor = System.Drawing.Color.Black;
            this.ibtnNextStatus.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnNextStatus.IconSize = 14;
            this.ibtnNextStatus.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnNextStatus.Location = new System.Drawing.Point(20, 18);
            this.ibtnNextStatus.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.ibtnNextStatus.Name = "ibtnNextStatus";
            this.ibtnNextStatus.Size = new System.Drawing.Size(107, 32);
            this.ibtnNextStatus.TabIndex = 2;
            this.ibtnNextStatus.Text = "推進狀態";
            this.ibtnNextStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnNextStatus.UseVisualStyleBackColor = true;
            this.ibtnNextStatus.Click += new System.EventHandler(this.ibtnNextStatus_Click);
            // 
            // ibtnCancel
            // 
            this.ibtnCancel.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ibtnCancel.IconChar = FontAwesome.Sharp.IconChar.CircleMinus;
            this.ibtnCancel.IconColor = System.Drawing.Color.Black;
            this.ibtnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibtnCancel.IconSize = 14;
            this.ibtnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibtnCancel.Location = new System.Drawing.Point(136, 18);
            this.ibtnCancel.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.ibtnCancel.Name = "ibtnCancel";
            this.ibtnCancel.Size = new System.Drawing.Size(107, 32);
            this.ibtnCancel.TabIndex = 2;
            this.ibtnCancel.Text = "取消訂單";
            this.ibtnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ibtnCancel.UseVisualStyleBackColor = true;
            this.ibtnCancel.Click += new System.EventHandler(this.ibtnCancel_Click);
            // 
            // iconButton1
            // 
            this.iconButton1.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.iconButton1.IconColor = System.Drawing.Color.Black;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 14;
            this.iconButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton1.Location = new System.Drawing.Point(258, 18);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(107, 32);
            this.iconButton1.TabIndex = 2;
            this.iconButton1.Text = "回上一頁";
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconButton1.UseVisualStyleBackColor = true;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // panelOrderDetail
            // 
            this.panelOrderDetail.Controls.Add(this.lblOrderID);
            this.panelOrderDetail.Controls.Add(this.lblOrderStatus);
            this.panelOrderDetail.Controls.Add(this.lblOrderTotal);
            this.panelOrderDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOrderDetail.Location = new System.Drawing.Point(0, 0);
            this.panelOrderDetail.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelOrderDetail.Name = "panelOrderDetail";
            this.panelOrderDetail.Size = new System.Drawing.Size(898, 124);
            this.panelOrderDetail.TabIndex = 3;
            // 
            // lblOrderID
            // 
            this.lblOrderID.AutoSize = true;
            this.lblOrderID.Font = new System.Drawing.Font("微軟正黑體", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblOrderID.Location = new System.Drawing.Point(62, 40);
            this.lblOrderID.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblOrderID.Name = "lblOrderID";
            this.lblOrderID.Size = new System.Drawing.Size(112, 28);
            this.lblOrderID.TabIndex = 0;
            this.lblOrderID.Text = "訂單編號 :";
            // 
            // lblOrderStatus
            // 
            this.lblOrderStatus.AutoSize = true;
            this.lblOrderStatus.Font = new System.Drawing.Font("微軟正黑體", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblOrderStatus.Location = new System.Drawing.Point(307, 40);
            this.lblOrderStatus.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblOrderStatus.Name = "lblOrderStatus";
            this.lblOrderStatus.Size = new System.Drawing.Size(112, 28);
            this.lblOrderStatus.TabIndex = 0;
            this.lblOrderStatus.Text = "訂單狀態 :";
            // 
            // lblOrderTotal
            // 
            this.lblOrderTotal.AutoSize = true;
            this.lblOrderTotal.Font = new System.Drawing.Font("微軟正黑體", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblOrderTotal.Location = new System.Drawing.Point(576, 40);
            this.lblOrderTotal.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblOrderTotal.Name = "lblOrderTotal";
            this.lblOrderTotal.Size = new System.Drawing.Size(112, 28);
            this.lblOrderTotal.TabIndex = 0;
            this.lblOrderTotal.Text = "訂單金額 :";
            // 
            // FormPOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "FormPOS";
            this.Text = "FormPOS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormPOS_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelDataGridViewOrder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.panel1Bottom.ResumeLayout(false);
            this.panelQuery.ResumeLayout(false);
            this.panelQuery.PerformLayout();
            this.panelDataGridViewOrderDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.panel2Bottm.ResumeLayout(false);
            this.panelOrderDetail.ResumeLayout(false);
            this.panelOrderDetail.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton ibtnSearch;
        private System.Windows.Forms.TextBox txtSearchBar;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Panel panelQuery;
        private FontAwesome.Sharp.IconButton ibtnReport;
        private System.Windows.Forms.Panel panel1Bottom;
        private System.Windows.Forms.Label lblOrderTotal;
        private System.Windows.Forms.Label lblOrderID;
        private System.Windows.Forms.ComboBox cboxStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private FontAwesome.Sharp.IconButton ibtnCancel;
        private FontAwesome.Sharp.IconButton ibtnNextStatus;
        private System.Windows.Forms.Panel panel2Bottm;
        private System.Windows.Forms.Panel panelOrderDetail;
        private FontAwesome.Sharp.IconButton iconButton1;
        private System.Windows.Forms.Label lblOrderStatus;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Panel panelDataGridViewOrder;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Panel panelDataGridViewOrderDetails;
        private System.Windows.Forms.DataGridView dgvOrderDetails;
    }
}