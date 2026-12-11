using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using FontAwesome.Sharp;

namespace Project_OrderSystem
{
    public partial class FormCart : Form
    {
        /*類別變數*/
        List<CartItem> cart = GlobalVariable.cart;//從GlobalVariable取回購物車List
        int totalPrice = 0;//訂單總價

        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();//資料庫字串建立器

        List<Label> listAmountLabels = new List<Label>();//每一列的品項數量Label集合

        public FormCart()
        {
            InitializeComponent();
        }

        private void FormCart_Load(object sender, EventArgs e)
        {
            // ===== 外觀設定 =====
            this.BackColor = Color.FromArgb(245, 232, 231);

            // 標題
            label1.ForeColor = Color.FromArgb(200, 37, 30);

            // 底部 Panel
            panelControls.BackColor = Color.White;

            // 總金額 Label
            lblTotalPrice.ForeColor = Color.FromArgb(200, 37, 30);

            // 送出訂單(主要按鈕)
            btnSubmitOrder.BackColor = Color.FromArgb(200, 37, 30);
            btnSubmitOrder.ForeColor = Color.White;
            btnSubmitOrder.FlatStyle = FlatStyle.Flat;
            btnSubmitOrder.FlatAppearance.BorderSize = 0;
            btnSubmitOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 25, 20);

            // 回上一頁(次要按鈕)
            btnBackToLastPage.BackColor = Color.White;
            btnBackToLastPage.ForeColor = Color.FromArgb(200, 37, 30);
            btnBackToLastPage.FlatStyle = FlatStyle.Flat;
            btnBackToLastPage.FlatAppearance.BorderSize = 1;
            btnBackToLastPage.FlatAppearance.BorderColor = Color.FromArgb(200, 37, 30);
            btnBackToLastPage.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 232, 231);
            // ===== 外觀設定 =====



            // flpOrderedItem 背景
            flpOrderedItem.BackColor = Color.FromArgb(245, 232, 231);


            //設定FlowLayoutPanel的顯示方向
            flpOrderedItem.FlowDirection = FlowDirection.TopDown;//設定為由上而下

            // 取出購物車裡的每一個 CartItem,並存入一個panel容器
            for (int i = 0; i < cart.Count; i++)
            {
                TableLayoutPanel panelOrderItem = new TableLayoutPanel();//產生一個panel容器
                //取出每一個CartItem的資料
                ///名稱
                Label lblOrderItemName = new Label();
                lblOrderItemName.Text = cart[i].productName;

                ///數量
                Label lblOrderItemAmount = new Label();
                lblOrderItemAmount.Text = $"數量: {cart[i].quantity}";
                listAmountLabels.Add(lblOrderItemAmount);//將數量標籤加入類別變數的List集合

                ///飯量
                Label lblOrderItemCustomrized = new Label();
                if (cart[i].riceAmount != null)
                {
                    lblOrderItemCustomrized.Text = $"飯量: {cart[i].riceAmount.ToString()}";
                }
                else
                {
                    lblOrderItemCustomrized.Text = "-";
                }
                ///數量增減按鈕
                IconButton ibtnOrderItemAmountAdd = new IconButton();//數量增加
                ibtnOrderItemAmountAdd.IconChar = IconChar.SquarePlus;
                IconButton ibtnOrderItemAmountSubtract = new IconButton();//數量減少
                ibtnOrderItemAmountSubtract.IconChar = IconChar.SquareMinus;
                ibtnOrderItemAmountAdd.AutoSize = false;
                ibtnOrderItemAmountAdd.IconSize = 24;
                ibtnOrderItemAmountSubtract.AutoSize = false;
                ibtnOrderItemAmountSubtract.IconSize = 24;

                ///刪除該筆品項
                IconButton ibtnOrderItemDelete = new IconButton();
                ibtnOrderItemDelete.IconChar = IconChar.Trash;
                ibtnOrderItemDelete.AutoSize = false;
                ibtnOrderItemDelete.IconSize = 24;

                //設定panel外觀
                panelOrderItem.Width = flpOrderedItem.Width - 40;
                panelOrderItem.Height = 70;
                panelOrderItem.ColumnCount = 6;
                panelOrderItem.RowCount = 1;
                panelOrderItem.BackColor = Color.White;


                // 設定六欄的寬度比例(百分比,加起來 100)
                panelOrderItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));  // 品名
                panelOrderItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));  // 數量
                panelOrderItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));  // 減
                panelOrderItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));  // 加
                panelOrderItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));  // 飯量
                panelOrderItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));  // 刪除

                //設定元件排列與佔位方式
                /// 品名
                lblOrderItemName.Dock = DockStyle.Fill;
                lblOrderItemName.TextAlign = ContentAlignment.MiddleLeft;
                lblOrderItemName.Font = new Font("微軟正黑體", 16, FontStyle.Regular);
                lblOrderItemName.ForeColor = Color.FromArgb(61, 61, 61);


                /// 數量
                lblOrderItemAmount.Dock = DockStyle.Fill;
                lblOrderItemAmount.TextAlign = ContentAlignment.MiddleCenter;
                lblOrderItemAmount.Font = new Font("微軟正黑體", 16, FontStyle.Regular);
                lblOrderItemAmount.ForeColor = Color.FromArgb(61, 61, 61);

                /// 飯量
                lblOrderItemCustomrized.Dock = DockStyle.Fill;
                lblOrderItemCustomrized.TextAlign = ContentAlignment.MiddleCenter;
                lblOrderItemCustomrized.Font = new Font("微軟正黑體", 16, FontStyle.Regular);
                lblOrderItemCustomrized.ForeColor = Color.FromArgb(100, 100, 100);

                /// 減號鈕
                ibtnOrderItemAmountSubtract.Dock = DockStyle.Fill;
                ibtnOrderItemAmountSubtract.Font = new Font("微軟正黑體", 16, FontStyle.Regular);
                ibtnOrderItemAmountSubtract.IconColor = Color.FromArgb(200, 37, 30);

                /// 加號鈕
                ibtnOrderItemAmountAdd.Dock = DockStyle.Fill;
                ibtnOrderItemAmountAdd.Font = new Font("微軟正黑體", 16, FontStyle.Regular);
                ibtnOrderItemAmountAdd.IconColor = Color.FromArgb(200, 37, 30);



                /// 刪除鈕
                ibtnOrderItemDelete.Dock = DockStyle.Fill;
                ibtnOrderItemDelete.Width = 60;
                ibtnOrderItemDelete.IconColor = Color.FromArgb(200, 37, 30);

                //加入元件至panel內
                panelOrderItem.Controls.Add(lblOrderItemName, 0, 0);
                panelOrderItem.Controls.Add(lblOrderItemAmount, 1, 0);
                panelOrderItem.Controls.Add(ibtnOrderItemAmountSubtract, 2, 0);
                panelOrderItem.Controls.Add(ibtnOrderItemAmountAdd, 3, 0);
                panelOrderItem.Controls.Add(lblOrderItemCustomrized, 4, 0);
                panelOrderItem.Controls.Add(ibtnOrderItemDelete, 5, 0);

                //按鈕事件綁定
                /// 加號
                ibtnOrderItemAmountAdd.Tag = i;
                ibtnOrderItemAmountAdd.Click += ibtnAdd_Click;

                /// 減號
                ibtnOrderItemAmountSubtract.Tag = i;
                ibtnOrderItemAmountSubtract.Click += ibtnSubtract_Click;

                /// 刪除
                ibtnOrderItemDelete.Tag = i;
                ibtnOrderItemDelete.Click += ibtnDelete_Click;



                //加入flowLayoutPanel
                flpOrderedItem.Controls.Add(panelOrderItem);               
            }
            //計算當前訂單總金額
            calculateTotalPrice();
        }


        //回上一頁
        private void btnBackToLastPage_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //事件 >> 加號按鈕
        private void ibtnAdd_Click(object sender, EventArgs e) 
        {
            int i = (int)((IconButton)sender).Tag;//取出sender中的Tag值
            cart[i].quantity += 1; //記憶體中的品項數量+1
            cart[i].subTotal = cart[i].unitPrice * cart[i].quantity;//重新計算小計
            listAmountLabels[i].Text = $"數量: {cart[i].quantity}";//更新該筆餐點數量標籤
            calculateTotalPrice();//重新計算總價
        }

        //事件 >> 減號按鈕
        private void ibtnSubtract_Click(object sender, EventArgs e) 
        {
            int i = (int)((IconButton)sender).Tag;
            cart[i].quantity -= 1; //記憶體中的品項數量-1

            //若 -1 後商品數量 = 0,則刪除該筆品項,重建畫面
            if (cart[i].quantity == 0)
            {
                cart.RemoveAt(i);//刪除Tag值對應的CartItem
                // 重建畫面
                flpOrderedItem.Controls.Clear();// 清空 flp
                listAmountLabels.Clear();// 清空 Label 參考
                FormCart_Load(null, null);// 重新跑 Load 重建
            } 
            else 
            {
                cart[i].subTotal = cart[i].unitPrice * cart[i].quantity;//重新計算小計
                listAmountLabels[i].Text = $"數量: {cart[i].quantity}";//更新該筆餐點數量標籤
                calculateTotalPrice();//重新計算總價
            }            
        }

        //事件 >> 刪除按鈕
        private void ibtnDelete_Click(object sender, EventArgs e) 
        {
            int i = (int)((IconButton)sender).Tag;
            cart.RemoveAt(i);//刪除Tag值對應的CartItem

            // 重建畫面
            flpOrderedItem.Controls.Clear();// 清空 flp
            listAmountLabels.Clear();// 清空 Label 參考
            FormCart_Load(null, null);// 重新跑 Load 重建
        }


        //事件 >> 送出訂單
        private void btnSubmitOrder_Click(object sender, EventArgs e)
        {
            if (cart.Count > 0)
            {
                /*將目前購物車資料寫入*/
                //建立資料庫連線
                scsb.DataSource = @".";
                scsb.InitialCatalog = "BentoPOS";
                scsb.IntegratedSecurity = true;
                //建立資料庫連線字串
                GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();
                int orderID = 0;//新訂單編號
                try
                {
                    //連線至資料庫(using 區塊結束會自動關閉連線)
                    using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                    {
                        con.Open();

                        //開始交易(Transaction):訂單與所有明細要嘛全部寫入,要嘛全部不寫入
                        ///中途任何一句SQL失敗 >> 還沒Commit就離開using,交易會自動Rollback(撤銷已寫入的部分)
                        using (SqlTransaction tran = con.BeginTransaction())
                        {
                            //建立SQL語法
                            ///將資料寫入orders表,並取回orderID
                            string strSQL = "INSERT INTO orders (totalPrice,orderStatus,orderTime) VALUES (@insertPrice ,@insertStatus, GETDATE()) ; SELECT SCOPE_IDENTITY()";

                            using (SqlCommand cmd = new SqlCommand(strSQL, con, tran))//第三個參數:這句SQL屬於tran這筆交易
                            {
                                cmd.Parameters.AddWithValue("@insertPrice", totalPrice);
                                cmd.Parameters.AddWithValue("@insertStatus", Convert.ToInt32(OrderStatus.審核中));

                                ///取得傳入orders表單中的建立的orderID
                                orderID = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            ///再利用orderID把購物車各品項資料寫進orderDetails表
                            foreach (CartItem item in cart)
                            {
                                strSQL = "INSERT INTO orderDetails (orderID,productID,unitPrice,quantity,discount,subTotal,customizeDetail) VALUES (@insertOrderID,@insertProductID,@insertUnitPrice,@insertQuantity,1,@insertSubTotal,@insertCustomizeDetail);";//discount 暫時都傳1
                                using (SqlCommand detailCmd = new SqlCommand(strSQL, con, tran))
                                {
                                    detailCmd.Parameters.AddWithValue("@insertOrderID", orderID);
                                    detailCmd.Parameters.AddWithValue("@insertProductID", item.productID);
                                    detailCmd.Parameters.AddWithValue("@insertUnitPrice", item.unitPrice);
                                    detailCmd.Parameters.AddWithValue("@insertQuantity", item.quantity);
                                    detailCmd.Parameters.AddWithValue("@insertSubTotal", item.subTotal);
                                    ////飯量null處理
                                    if (item.riceAmount == null)
                                    {
                                        detailCmd.Parameters.AddWithValue("@insertCustomizeDetail", DBNull.Value);//如果客製化為null,就寫入null
                                    }
                                    else
                                    {
                                        detailCmd.Parameters.AddWithValue("@insertCustomizeDetail", (int)item.riceAmount);
                                    }

                                    detailCmd.ExecuteNonQuery();//執行SQL
                                }
                            }

                            //訂單與明細都寫入成功 >> 確認交易,正式存進資料庫
                            tran.Commit();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    //送出失敗 >> 保留購物車內容,讓顧客可以再送一次
                    MessageBox.Show($"訂單送出失敗,購物車內容已保留,請稍後再試。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //印出訂單資訊
                // 組訂單明細字串
                string orderSummary = $" 訂單送出成功！\n";
                orderSummary += $"══════════════════\n";
                orderSummary += $"訂單編號：{orderID}\n";
                orderSummary += $"══════════════════\n";

                foreach (CartItem item in cart)
                {
                    string riceText = item.riceAmount == null ? "" : $"（{item.riceAmount}）";
                    orderSummary += $"▸ {item.productName}{riceText}\n";
                    orderSummary += $"   {item.quantity}份  ${item.subTotal}元\n";
                }

                orderSummary += $"══════════════════\n";
                orderSummary += $"總金額：${totalPrice}元";

                MessageBox.Show(orderSummary, "訂單確認", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //清空購物車
                GlobalVariable.cart.Clear();

                //關閉頁面
                this.Close();
            }
            else
            {
                MessageBox.Show("您尚未選購任何商品，請至菜單選擇餐點");
                this.Close();
            }           
        }

        //方法 >> 計算訂單總價
        void calculateTotalPrice()
        {
            totalPrice = 0;//總價重新歸零計算
            foreach (CartItem item in cart)
            {
                //進入cart計算每一筆商品總價
                totalPrice += item.subTotal;
            }
            lblTotalPrice.Text = $"總金額: {totalPrice.ToString()}";
        }
    }
}
