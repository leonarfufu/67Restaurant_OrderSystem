namespace Project_OrderSystem
{
    partial class FormCart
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
            this.label1 = new System.Windows.Forms.Label();
            this.flpOrderedItem = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnSubmitOrder = new System.Windows.Forms.Button();
            this.btnBackToLastPage = new System.Windows.Forms.Button();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 28.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 48);
            this.label1.TabIndex = 0;
            this.label1.Text = "購物車";
            // 
            // flpOrderedItem
            // 
            this.flpOrderedItem.AutoScroll = true;
            this.flpOrderedItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpOrderedItem.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpOrderedItem.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.flpOrderedItem.Location = new System.Drawing.Point(0, 48);
            this.flpOrderedItem.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.flpOrderedItem.Name = "flpOrderedItem";
            this.flpOrderedItem.Size = new System.Drawing.Size(888, 482);
            this.flpOrderedItem.TabIndex = 2;
            this.flpOrderedItem.WrapContents = false;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("微軟正黑體", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTotalPrice.Location = new System.Drawing.Point(49, 30);
            this.lblTotalPrice.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(123, 35);
            this.lblTotalPrice.TabIndex = 4;
            this.lblTotalPrice.Text = "總金額：";
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.btnSubmitOrder);
            this.panelControls.Controls.Add(this.btnBackToLastPage);
            this.panelControls.Controls.Add(this.lblTotalPrice);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Location = new System.Drawing.Point(0, 430);
            this.panelControls.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(888, 100);
            this.panelControls.TabIndex = 5;
            // 
            // btnSubmitOrder
            // 
            this.btnSubmitOrder.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSubmitOrder.Location = new System.Drawing.Point(685, 9);
            this.btnSubmitOrder.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnSubmitOrder.Name = "btnSubmitOrder";
            this.btnSubmitOrder.Size = new System.Drawing.Size(146, 76);
            this.btnSubmitOrder.TabIndex = 5;
            this.btnSubmitOrder.Text = "送出訂單";
            this.btnSubmitOrder.UseVisualStyleBackColor = true;
            this.btnSubmitOrder.Click += new System.EventHandler(this.btnSubmitOrder_Click);
            // 
            // btnBackToLastPage
            // 
            this.btnBackToLastPage.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnBackToLastPage.Location = new System.Drawing.Point(491, 9);
            this.btnBackToLastPage.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnBackToLastPage.Name = "btnBackToLastPage";
            this.btnBackToLastPage.Size = new System.Drawing.Size(146, 76);
            this.btnBackToLastPage.TabIndex = 5;
            this.btnBackToLastPage.Text = "回上一頁";
            this.btnBackToLastPage.UseVisualStyleBackColor = true;
            this.btnBackToLastPage.Click += new System.EventHandler(this.btnBackToLastPage_Click);
            // 
            // FormCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 530);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.flpOrderedItem);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "FormCart";
            this.Text = "FormCart";
            this.Load += new System.EventHandler(this.FormCart_Load);
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpOrderedItem;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnSubmitOrder;
        private System.Windows.Forms.Button btnBackToLastPage;
    }
}