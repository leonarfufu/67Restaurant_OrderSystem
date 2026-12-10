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
    public partial class FormProductDetail : Form
    {
        /*類別變數*/
        int productID;//把傳過來的ID存成類別變數使用

        string productName = "";
        int productPrice = 0;
        int productClass = 0;
        Image productImage;



        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();

        public FormProductDetail(int clickID)
        {
            InitializeComponent();
            productID = clickID;//把傳過來的ID存成類別變數使用
        }

        private void FormProductDetail_Load(object sender, EventArgs e)
        {
            // ===== 外觀設定 =====
            this.BackColor = Color.FromArgb(245, 232, 231);

            // 標題
            label1.ForeColor = Color.FromArgb(200, 37, 30);
            label1.Font = new Font("微軟正黑體", 24, FontStyle.Bold);

            // 商品名稱
            lblCheckProductName.ForeColor = Color.FromArgb(61, 61, 61);
            lblCheckProductName.Font = new Font("微軟正黑體", 18, FontStyle.Bold);

            // 數量標籤
            label2.ForeColor = Color.FromArgb(61, 61, 61);

            // 客製選項標籤
            lblCustomerize.ForeColor = Color.FromArgb(61, 61, 61);

            // 小計標籤
            label4.ForeColor = Color.FromArgb(61, 61, 61);
            lblSubtotal.ForeColor = Color.FromArgb(200, 37, 30);   // 小計金額顯示紅色
            lblSubtotal.Font = new Font("微軟正黑體", 16, FontStyle.Bold);

            // RadioButton 文字顏色
            rbNormalRice.ForeColor = Color.FromArgb(61, 61, 61);
            rbLessRice.ForeColor = Color.FromArgb(61, 61, 61);
            rbNoRice.ForeColor = Color.FromArgb(61, 61, 61);

            // 放入購物車(主要按鈕)
            btnPutIntoCart.BackColor = Color.FromArgb(200, 37, 30);
            btnPutIntoCart.ForeColor = Color.White;
            btnPutIntoCart.FlatStyle = FlatStyle.Flat;
            btnPutIntoCart.FlatAppearance.BorderSize = 0;
            btnPutIntoCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 25, 20);

            // 返回菜單(次要按鈕)
            btnBackToMenu.BackColor = Color.White;
            btnBackToMenu.ForeColor = Color.FromArgb(200, 37, 30);
            btnBackToMenu.FlatStyle = FlatStyle.Flat;
            btnBackToMenu.FlatAppearance.BorderSize = 1;
            btnBackToMenu.FlatAppearance.BorderColor = Color.FromArgb(200, 37, 30);
            btnBackToMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 232, 231);



            /*連線至資料庫依照ID取得指定資料*/
            //建立資料庫連線字串
            scsb.DataSource = @".";
            scsb.InitialCatalog = "BentoPOS";
            scsb.IntegratedSecurity = true;
            GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();

            //連進指定DB,依ID查詢商品
            bool isFound = false;//是否有查到這個商品
            try
            {
                using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                {
                    con.Open();

                    //下SQL指令查詢
                    string strSQL = "SELECT productName,unitPrice,classID,imageName FROM products WHERE productID = @searchID";
                    using (SqlCommand cmd = new SqlCommand(strSQL, con))
                    {
                        cmd.Parameters.AddWithValue("@searchID", productID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            //讀取資料
                            if (reader.Read())
                            {
                                isFound = true;
                                productName = reader[0].ToString();
                                productPrice = Convert.ToInt32(reader[1]);
                                productClass = Convert.ToInt32(reader[2]);
                                productImage = ImageHelper.LoadProductImage(reader[3].ToString());//讀取圖片(找不到會回傳替代圖)
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"無法讀取商品資料,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ///查詢失敗或查無商品 >> 不能放入購物車
            if (!isFound)
            {
                btnPutIntoCart.Enabled = false;
                lblCheckProductName.Text = "查無商品資料";
                return;
            }

            //把查到的資料顯示在畫面上
            ///將圖片提供給pictureBox
            checkProductPictureBox.Image = productImage;
            ///將商品名稱提供給label
            lblCheckProductName.Text = productName;
            ///將商品價格提供給label
            lblSubtotal.Text = $"{productPrice.ToString()}元";

            ///依照取得的商品類別ID決定飯量選項是否顯示
            switch (productClass)
            {
                case 1:
                case 2:
                    rbNormalRice.Visible = true;
                    rbLessRice.Visible = true;
                    rbNoRice.Visible = true;
                    break;
                case 3:
                case 4:
                    rbNormalRice.Visible = false;
                    rbLessRice.Visible = false;
                    rbNoRice.Visible = false;
                    lblCustomerize.Visible = false;
                    break;
                default: break;
            }

            showSubTotal();
        }

        private void btnPutIntoCart_Click(object sender, EventArgs e)
        {
           
            //抓取購買數量
            int quantity = Convert.ToInt32(nudProductAmountModify.Value);
            //抓取小計
            int subTotal = productPrice * quantity;
            //判斷飯量設定
            RiceAmount? riceAmount; //?>> 可以存NULL
            //若產品類別為 1 or 2 >> 就存飯量,反之存NULL
            if (productClass == 1 || productClass == 2)
            {
                if (rbNormalRice.Checked)
                {
                    riceAmount = RiceAmount.正常;
                }
                else if (rbLessRice.Checked)
                {
                    riceAmount = RiceAmount.少飯;

                }
                else
                {
                    riceAmount = RiceAmount.無飯;
                }
            }
            else 
            { 
                riceAmount = null; 
            }

            //將產品放置於CartItem
            CartItem cartItem = new CartItem();
            ///將客製化資訊存入屬性
            cartItem.productID = productID;
            cartItem.productName = productName;
            cartItem.unitPrice = productPrice;
            cartItem.quantity = quantity;
            cartItem.subTotal = subTotal;
            cartItem.classID = productClass; 
            cartItem.riceAmount = riceAmount;

            //將CartItem物件存入cart list內存放
            GlobalVariable.cart.Add(cartItem);

            MessageBox.Show($"已將餐點 \"{cartItem.productName}\" 放入購物車,明細如下:\n數量: {cartItem.quantity}個\n客製: {cartItem.riceAmount}\n小計: {cartItem.subTotal}元\n購物車內總計: {GlobalVariable.cart.Count}項餐點");

            
            this.Close();
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void nudProductAmountModify_ValueChanged(object sender, EventArgs e)
        {
            showSubTotal();
        }

        //方法
        void showSubTotal()
        {
            //數量調整時,小計重新計算
            int amount = Convert.ToInt32(nudProductAmountModify.Value);
            lblSubtotal.Text = $"{amount * productPrice}元";
        }











        private void rbNormalRice_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void rbLessRice_CheckedChanged(object sender, EventArgs e)
        {
        }


        private void rbNoRice_CheckedChanged(object sender, EventArgs e)
        {
        }
    }

}

