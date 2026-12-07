namespace Project_OrderSystem
{
    partial class FormProductDetail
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
            this.checkProductPictureBox = new System.Windows.Forms.PictureBox();
            this.lblCheckProductName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudProductAmountModify = new System.Windows.Forms.NumericUpDown();
            this.lblCustomerize = new System.Windows.Forms.Label();
            this.rbNormalRice = new System.Windows.Forms.RadioButton();
            this.rbLessRice = new System.Windows.Forms.RadioButton();
            this.rbNoRice = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.btnPutIntoCart = new System.Windows.Forms.Button();
            this.btnBackToMenu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.checkProductPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductAmountModify)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(69, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "餐點確認";
            // 
            // checkProductPictureBox
            // 
            this.checkProductPictureBox.Location = new System.Drawing.Point(74, 82);
            this.checkProductPictureBox.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.checkProductPictureBox.Name = "checkProductPictureBox";
            this.checkProductPictureBox.Size = new System.Drawing.Size(251, 268);
            this.checkProductPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.checkProductPictureBox.TabIndex = 1;
            this.checkProductPictureBox.TabStop = false;
            // 
            // lblCheckProductName
            // 
            this.lblCheckProductName.AutoSize = true;
            this.lblCheckProductName.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCheckProductName.Location = new System.Drawing.Point(378, 82);
            this.lblCheckProductName.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblCheckProductName.Name = "lblCheckProductName";
            this.lblCheckProductName.Size = new System.Drawing.Size(86, 24);
            this.lblCheckProductName.TabIndex = 0;
            this.lblCheckProductName.Text = "產品名稱";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(378, 129);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "數量：";
            // 
            // nudProductAmountModify
            // 
            this.nudProductAmountModify.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.nudProductAmountModify.Location = new System.Drawing.Point(455, 124);
            this.nudProductAmountModify.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.nudProductAmountModify.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudProductAmountModify.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudProductAmountModify.Name = "nudProductAmountModify";
            this.nudProductAmountModify.Size = new System.Drawing.Size(81, 32);
            this.nudProductAmountModify.TabIndex = 2;
            this.nudProductAmountModify.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudProductAmountModify.ValueChanged += new System.EventHandler(this.nudProductAmountModify_ValueChanged);
            // 
            // lblCustomerize
            // 
            this.lblCustomerize.AutoSize = true;
            this.lblCustomerize.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCustomerize.Location = new System.Drawing.Point(378, 174);
            this.lblCustomerize.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblCustomerize.Name = "lblCustomerize";
            this.lblCustomerize.Size = new System.Drawing.Size(86, 24);
            this.lblCustomerize.TabIndex = 0;
            this.lblCustomerize.Text = "客製選項";
            // 
            // rbNormalRice
            // 
            this.rbNormalRice.AutoSize = true;
            this.rbNormalRice.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rbNormalRice.Location = new System.Drawing.Point(382, 216);
            this.rbNormalRice.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rbNormalRice.Name = "rbNormalRice";
            this.rbNormalRice.Size = new System.Drawing.Size(91, 24);
            this.rbNormalRice.TabIndex = 3;
            this.rbNormalRice.TabStop = true;
            this.rbNormalRice.Text = "飯量正常";
            this.rbNormalRice.UseVisualStyleBackColor = true;
            this.rbNormalRice.CheckedChanged += new System.EventHandler(this.rbNormalRice_CheckedChanged);
            // 
            // rbLessRice
            // 
            this.rbLessRice.AutoSize = true;
            this.rbLessRice.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rbLessRice.Location = new System.Drawing.Point(488, 216);
            this.rbLessRice.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rbLessRice.Name = "rbLessRice";
            this.rbLessRice.Size = new System.Drawing.Size(59, 24);
            this.rbLessRice.TabIndex = 3;
            this.rbLessRice.TabStop = true;
            this.rbLessRice.Text = "少飯";
            this.rbLessRice.UseVisualStyleBackColor = true;
            this.rbLessRice.CheckedChanged += new System.EventHandler(this.rbLessRice_CheckedChanged);
            // 
            // rbNoRice
            // 
            this.rbNoRice.AutoSize = true;
            this.rbNoRice.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rbNoRice.Location = new System.Drawing.Point(591, 216);
            this.rbNoRice.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rbNoRice.Name = "rbNoRice";
            this.rbNoRice.Size = new System.Drawing.Size(59, 24);
            this.rbNoRice.TabIndex = 3;
            this.rbNoRice.TabStop = true;
            this.rbNoRice.Text = "無飯";
            this.rbNoRice.UseVisualStyleBackColor = true;
            this.rbNoRice.CheckedChanged += new System.EventHandler(this.rbNoRice_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(378, 258);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "小計：";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("微軟正黑體", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblSubtotal.Location = new System.Drawing.Point(441, 258);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(48, 24);
            this.lblSubtotal.TabIndex = 0;
            this.lblSubtotal.Text = "小計";
            // 
            // btnPutIntoCart
            // 
            this.btnPutIntoCart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPutIntoCart.Location = new System.Drawing.Point(382, 305);
            this.btnPutIntoCart.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnPutIntoCart.Name = "btnPutIntoCart";
            this.btnPutIntoCart.Size = new System.Drawing.Size(121, 45);
            this.btnPutIntoCart.TabIndex = 4;
            this.btnPutIntoCart.Text = "放入購物車";
            this.btnPutIntoCart.UseVisualStyleBackColor = true;
            this.btnPutIntoCart.Click += new System.EventHandler(this.btnPutIntoCart_Click);
            // 
            // btnBackToMenu
            // 
            this.btnBackToMenu.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnBackToMenu.Location = new System.Drawing.Point(528, 305);
            this.btnBackToMenu.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnBackToMenu.Name = "btnBackToMenu";
            this.btnBackToMenu.Size = new System.Drawing.Size(121, 45);
            this.btnBackToMenu.TabIndex = 4;
            this.btnBackToMenu.Text = "返回菜單";
            this.btnBackToMenu.UseVisualStyleBackColor = true;
            this.btnBackToMenu.Click += new System.EventHandler(this.btnBackToMenu_Click);
            // 
            // FormProductDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 436);
            this.Controls.Add(this.btnBackToMenu);
            this.Controls.Add(this.btnPutIntoCart);
            this.Controls.Add(this.rbNoRice);
            this.Controls.Add(this.rbLessRice);
            this.Controls.Add(this.rbNormalRice);
            this.Controls.Add(this.nudProductAmountModify);
            this.Controls.Add(this.checkProductPictureBox);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblCustomerize);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblCheckProductName);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "FormProductDetail";
            this.Text = "FormProductDetail";
            this.Load += new System.EventHandler(this.FormProductDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.checkProductPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductAmountModify)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox checkProductPictureBox;
        private System.Windows.Forms.Label lblCheckProductName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudProductAmountModify;
        private System.Windows.Forms.Label lblCustomerize;
        private System.Windows.Forms.RadioButton rbNormalRice;
        private System.Windows.Forms.RadioButton rbLessRice;
        private System.Windows.Forms.RadioButton rbNoRice;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Button btnPutIntoCart;
        private System.Windows.Forms.Button btnBackToMenu;
    }
}