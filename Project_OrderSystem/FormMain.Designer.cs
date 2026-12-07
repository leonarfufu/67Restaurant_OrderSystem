namespace Project_OrderSystem
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.btnToFormMenu = new System.Windows.Forms.Button();
            this.btnToFormPOS = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnToFormMenu
            // 
            this.btnToFormMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(37)))), ((int)(((byte)(30)))));
            this.btnToFormMenu.FlatAppearance.BorderSize = 0;
            this.btnToFormMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToFormMenu.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnToFormMenu.ForeColor = System.Drawing.Color.White;
            this.btnToFormMenu.Location = new System.Drawing.Point(558, 492);
            this.btnToFormMenu.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnToFormMenu.Name = "btnToFormMenu";
            this.btnToFormMenu.Size = new System.Drawing.Size(180, 80);
            this.btnToFormMenu.TabIndex = 0;
            this.btnToFormMenu.Text = "顧客";
            this.btnToFormMenu.UseVisualStyleBackColor = false;
            this.btnToFormMenu.Click += new System.EventHandler(this.btnToFormMenu_Click);
            // 
            // btnToFormPOS
            // 
            this.btnToFormPOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(37)))), ((int)(((byte)(30)))));
            this.btnToFormPOS.FlatAppearance.BorderSize = 0;
            this.btnToFormPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToFormPOS.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnToFormPOS.ForeColor = System.Drawing.Color.White;
            this.btnToFormPOS.Location = new System.Drawing.Point(777, 492);
            this.btnToFormPOS.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnToFormPOS.Name = "btnToFormPOS";
            this.btnToFormPOS.Size = new System.Drawing.Size(180, 80);
            this.btnToFormPOS.TabIndex = 0;
            this.btnToFormPOS.Text = "店家";
            this.btnToFormPOS.UseVisualStyleBackColor = false;
            this.btnToFormPOS.Click += new System.EventHandler(this.btnToFormPOS_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 28.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(37)))), ((int)(((byte)(30)))));
            this.label1.Location = new System.Drawing.Point(620, 392);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 48);
            this.label1.TabIndex = 1;
            this.label1.Text = "自助點餐系統";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1504, 372);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(1504, 580);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnToFormPOS);
            this.Controls.Add(this.btnToFormMenu);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnToFormMenu;
        private System.Windows.Forms.Button btnToFormPOS;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}