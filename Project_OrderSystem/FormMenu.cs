using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //連線SQL用
using System.IO; //讀取圖片用

namespace Project_OrderSystem
{
    public partial class FormMenu : Form
    {
        /*類別變數*/
        //資料庫連線建立
        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();//產生資料庫字串製造器


        //資料集合
        List<int> listID = new List<int>();//商品編號
        List<string> listProductName = new List<string>();//商品名稱
        List<int> listProductPrice = new List<int>();//商品價格
        List<int> listProductClass = new List<int>();//商品類別
        List<Image> listProductImage = new List<Image>();//商品圖片

        public FormMenu()
        {
            InitializeComponent();
        }

        //頁面載入
        private void FormMenu_Load(object sender, EventArgs e)
        {
            // ===== 外觀設定 =====
            this.BackColor = Color.FromArgb(245, 232, 231);
            label1.ForeColor = Color.FromArgb(200, 37, 30);
            label1.Font = new Font("微軟正黑體", 28, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(200, 37, 30);

            // 購物車按鈕
            btnToShoppingCart.BackColor = Color.FromArgb(200, 37, 30);
            btnToShoppingCart.ForeColor = Color.White;
            btnToShoppingCart.FlatStyle = FlatStyle.Flat;
            btnToShoppingCart.FlatAppearance.BorderSize = 0;
            btnToShoppingCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 25, 20); // Hover 變深紅

            // FlowLayoutPanel 背景
            flpProductClass01.BackColor = Color.FromArgb(245, 232, 231);
            flpProductClass02.BackColor = Color.FromArgb(245, 232, 231);
            flpProductClass03.BackColor = Color.FromArgb(245, 232, 231);
            flpProductClass04.BackColor = Color.FromArgb(245, 232, 231);

            // TabPage 背景
            tabPage1.BackColor = Color.FromArgb(245, 232, 231);
            tabPage2.BackColor = Color.FromArgb(245, 232, 231);
            tabPage3.BackColor = Color.FromArgb(245, 232, 231);
            tabPage4.BackColor = Color.FromArgb(245, 232, 231);


            //建立資料庫連線
            ///設定給scsb的字串組合資訊
            scsb.DataSource = @".";//伺服器位置為本地
            scsb.InitialCatalog = "BentoPOS"; //連到BentoPOS資料庫
            scsb.IntegratedSecurity = true;//整合驗證模式

            ///將scsb建立好的連線字串指派給GlobalVariable
            GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();
            

            //連線至資料庫讀取商品
            ///using:區塊結束(包含發生錯誤時)會自動關閉連線與 reader
            try
            {
                using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                {
                    con.Open();

                    ///下指令
                    string SQLStr = "SELECT * FROM products;";
                    using (SqlCommand cmd = new SqlCommand(SQLStr, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())//進DB取得資料,並回傳一個 SqlDataReader 物件
                    {
                        ///讀取資料
                        while (reader.Read())
                        {
                            //把取出的資料加進集合
                            listID.Add(Convert.ToInt32(reader["productID"]));
                            listProductName.Add(Convert.ToString(reader["productName"]));
                            listProductPrice.Add(Convert.ToInt32(reader["unitPrice"]));
                            listProductClass.Add(Convert.ToInt32(reader["classID"]));
                            string imageName = Convert.ToString(reader["imageName"]);//取得各資料圖檔名稱
                            listProductImage.Add(ImageHelper.LoadProductImage(imageName));//讀取圖片(找不到會回傳替代圖)
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"無法讀取菜單,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; //讀取失敗就不產生商品卡片
            }


            //產生產品按鈕
            ///pictureBox
            for (int i = 0; i < listID.Count; i++) 
            {
                //先做一個按鈕
                ///panel作為最外層容器
                Panel productPictureButton = new Panel(); //用Panel當作每個點擊元件單位
                productPictureButton.Size = new Size(250, 220);
                productPictureButton.Font = new Font("微軟正黑體", 16, FontStyle.Bold);
                ///pictrueBox 裝圖片
                PictureBox productPictureBox = new PictureBox();
                //productPictureButton.BorderStyle = BorderStyle.FixedSingle;//先加上外框線條測試
                productPictureBox.Image = listProductImage[i];
                productPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                productPictureBox.Dock = DockStyle.Top;
                productPictureBox.Height = 160;
                ///Label商品名稱
                Label productNameLabel = new Label();
                productNameLabel.Text = listProductName[i];
                productNameLabel.TextAlign = ContentAlignment.MiddleCenter;
                //把商品ID綁進
                ///Label 商品價格
                Label priceLabel = new Label();
                priceLabel.Text = $"${listProductPrice[i].ToString()}";
                priceLabel.Font = new Font("微軟正黑體", 14, FontStyle.Regular);
                priceLabel.TextAlign = ContentAlignment.MiddleCenter;

                ///把商品ID綁進panel及內部元件
                productPictureButton.Tag = listID[i];
                productPictureBox.Tag = listID[i];
                productNameLabel.Tag = listID[i];
                priceLabel.Tag = listID[i];

                //將hover事件效果加入panel
                productPictureButton.MouseEnter += productCard_MouseEnter;
                productPictureButton.MouseLeave += productCard_MouseLeave;

                //設定panel內其他元素的hover效果
                productPictureBox.MouseEnter += (s, ev) => {
                    productPictureButton.BackColor = Color.FromArgb(255, 235, 233);

                };
                productPictureBox.MouseLeave += (s, ev) => {
                    productPictureButton.BackColor = Color.White;
                };
                productNameLabel.MouseEnter += (s, ev) => {
                    productPictureButton.BackColor = Color.FromArgb(255, 235, 233);
                };
                productNameLabel.MouseLeave += (s, ev) => {
                    productPictureButton.BackColor = Color.White;
                };
                priceLabel.MouseEnter += (s, ev) => {
                    productPictureButton.BackColor = Color.FromArgb(255, 235, 233);
                };
                priceLabel.MouseLeave += (s, ev) => {
                    productPictureButton.BackColor = Color.White;
                };

                ///將點擊事件加入panel及內部元件
                //productPictureButton.Click += productCard_Click;
                productPictureBox.Click += productCard_Click;//暫時先只加在pictureBox上
                //productNameLabel.Click += productCard_Click;
                //priceLabel.Click += productCard_Click;


                ///設定兩 Label 的擺放相對位置
                priceLabel.Dock = DockStyle.Bottom;
                productNameLabel.Dock = DockStyle.Bottom;

                ///將pictureBox 與 lable 加入 panel
                productPictureButton.Controls.Add(productPictureBox);
                productPictureButton.Controls.Add(productNameLabel);
                productPictureButton.Controls.Add(priceLabel);

                // Panel 卡片
                productPictureButton.BackColor = Color.White;
                productPictureButton.Padding = new Padding(5);

                // 品名 Label
                productNameLabel.ForeColor = Color.FromArgb(61, 61, 61);

                // 價格 Label
                priceLabel.ForeColor = Color.FromArgb(200, 37, 30);   // 價格顯示紅色

                switch (listProductClass[i]) ///將panel加入FlowLayoutPanel01~04
                {
                    case 1:
                        flpProductClass01.Controls.Add(productPictureButton);
                        break;
                    case 2:
                        flpProductClass02.Controls.Add(productPictureButton);
                        break;
                    case 3:
                        flpProductClass03.Controls.Add(productPictureButton);
                        break;
                    case 4:
                        flpProductClass04.Controls.Add(productPictureButton);
                        break;
                }
            }
        }



        private void productCard_Click(object sender, EventArgs e) 
        {
            PictureBox clickPictureBox = (PictureBox)sender;
            int clickID = Convert.ToInt32(clickPictureBox.Tag);//取出Tag中的商品ID
            
            FormProductDetail formProductDetail = new FormProductDetail(clickID);
            formProductDetail.ShowDialog();//跳轉至商品客製頁面
        }


        private void productCard_MouseEnter(object sender, EventArgs e) 
        {
            Panel p = (Panel)sender;
            p.BackColor = Color.FromArgb(255, 235, 233);// 游標移入變色
        }

        private void productCard_MouseLeave(object sender, EventArgs e) 
        {
            Panel p = (Panel)sender;
            p.BackColor = Color.White ;// 游標移出還原
        }


        //跳轉至購物車
        private void btnToShoppingCart_Click(object sender, EventArgs e)
        {
            FormCart formCart = new FormCart();
            formCart.ShowDialog();
        }
    }
}
