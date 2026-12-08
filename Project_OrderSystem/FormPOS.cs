using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;//ADO.NET使用

namespace Project_OrderSystem
{
    public partial class FormPOS : Form
    {
        /*類別變數*/
        //資料庫連線字串建立器
        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();

        //從資料庫撈取訂單資訊 >> from orders table
        int selID = 0; //訂單ID
        int orderTotal = 0; //訂單總價
        string orderStatus = ""; //訂單狀態

        //comboBox選擇項目對應整數 >> Dictionary
        Dictionary<string,int> statusMap = new Dictionary<string, int> 
        {
           {"審核中", 0}, {"製作中", 1}, {"待取餐", 2}, {"已取餐", 3}, {"已取消", 10}
        };
        
        public FormPOS()
        {
            InitializeComponent();
        }
        private void FormPOS_Load(object sender, EventArgs e)
        {
            //===外觀設定===
            this.BackColor = Color.FromArgb(245, 232, 231);
            splitContainer1.BackColor = Color.FromArgb(245, 232, 231);

            // 左半標題
            label1.ForeColor = Color.FromArgb(200, 37, 30);

            // 查詢區 Panel
            panelQuery.BackColor = Color.FromArgb(245, 232, 231);
            label4.ForeColor = Color.FromArgb(61, 61, 61);   // 訂單ID
            label5.ForeColor = Color.FromArgb(61, 61, 61);   // 狀態
            lblStart.ForeColor = Color.FromArgb(61, 61, 61);
            lblEnd.ForeColor = Color.FromArgb(61, 61, 61);

            // 搜尋按鈕
            ibtnSearch.BackColor = Color.FromArgb(200, 37, 30);
            ibtnSearch.ForeColor = Color.White;
            ibtnSearch.IconColor = Color.White;
            ibtnSearch.FlatStyle = FlatStyle.Flat;
            ibtnSearch.FlatAppearance.BorderSize = 0;

            // 報表統計按鈕
            ibtnReport.BackColor = Color.White;
            ibtnReport.ForeColor = Color.FromArgb(200, 37, 30);
            ibtnReport.IconColor = Color.FromArgb(200, 37, 30);
            ibtnReport.FlatStyle = FlatStyle.Flat;
            ibtnReport.FlatAppearance.BorderSize = 1;
            ibtnReport.FlatAppearance.BorderColor = Color.FromArgb(200, 37, 30);

            // 底部 Panel 左半
            panel1Bottom.BackColor = Color.White;

            // ── DataGridView 訂單列表(最重要的視覺改動) ──
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.GridColor = Color.FromArgb(220, 200, 199);
            dgvOrders.EnableHeadersVisualStyles = false;   // 必須設 false 才能改標題列顏色
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(200, 37, 30);
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("微軟正黑體", 12, FontStyle.Bold);
            dgvOrders.RowsDefaultCellStyle.BackColor = Color.White;
            dgvOrders.RowsDefaultCellStyle.ForeColor = Color.FromArgb(61, 61, 61);
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 248);  // 偶數列淡紅,增加可讀性
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;   // 選取整列
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.MultiSelect = false;                 // 一次只能選一筆訂單

            // ── 兩個 DataGridView 都只供檢視,禁止在表格上修改/新增/刪除 ──
            ///(訂單操作一律透過下方按鈕,避免改到畫面上的訂單編號而取消到錯誤的訂單)
            foreach (DataGridView dgv in new DataGridView[] { dgvOrders, dgvOrderDetails })
            {
                dgv.ReadOnly = true;                       // 不能編輯儲存格
                dgv.AllowUserToAddRows = false;            // 不顯示最下方的空白新增列
                dgv.AllowUserToDeleteRows = false;         // 按 Delete 鍵不會刪除列
                dgv.AllowUserToResizeRows = false;         // 不能拖曳改變列高
                dgv.EditMode = DataGridViewEditMode.EditProgrammatically; // 點兩下也不會進入編輯
            }

            // 右半訂單資訊 Panel
            panelOrderDetail.BackColor = Color.White;
            lblOrderID.ForeColor = Color.FromArgb(61, 61, 61);
            lblOrderStatus.ForeColor = Color.FromArgb(61, 61, 61);
            lblOrderTotal.ForeColor = Color.FromArgb(61, 61, 61);
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ── DataGridView 明細(同樣設定) ──
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.BorderStyle = BorderStyle.None;
            dgvOrderDetails.GridColor = Color.FromArgb(220, 200, 199);
            dgvOrderDetails.EnableHeadersVisualStyles = false;
            dgvOrderDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(200, 37, 30);
            dgvOrderDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrderDetails.ColumnHeadersDefaultCellStyle.Font = new Font("微軟正黑體", 12, FontStyle.Bold);
            dgvOrderDetails.RowsDefaultCellStyle.BackColor = Color.White;
            dgvOrderDetails.RowsDefaultCellStyle.ForeColor = Color.FromArgb(61, 61, 61);
            dgvOrderDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 248);
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 底部 Panel 右半
            panel2Bottm.BackColor = Color.White;

            // 推進狀態(主要按鈕)
            ibtnNextStatus.BackColor = Color.FromArgb(200, 37, 30);
            ibtnNextStatus.ForeColor = Color.White;
            ibtnNextStatus.IconColor = Color.White;
            ibtnNextStatus.FlatStyle = FlatStyle.Flat;
            ibtnNextStatus.FlatAppearance.BorderSize = 0;

            // 取消訂單(次要按鈕)
            ibtnCancel.BackColor = Color.White;
            ibtnCancel.ForeColor = Color.FromArgb(200, 37, 30);
            ibtnCancel.IconColor = Color.FromArgb(200, 37, 30);
            ibtnCancel.FlatStyle = FlatStyle.Flat;
            ibtnCancel.FlatAppearance.BorderSize = 1;
            ibtnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 37, 30);

            // 回上一頁(次要按鈕)
            iconButton1.BackColor = Color.White;
            iconButton1.ForeColor = Color.FromArgb(61, 61, 61);
            iconButton1.IconColor = Color.FromArgb(61, 61, 61);
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.FlatAppearance.BorderSize = 1;
            iconButton1.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

            //===外觀設定===


            //表單預設值設定
            cboxStatus.Items.Add("全部");
            cboxStatus.Items.Add("審核中");
            cboxStatus.Items.Add("製作中");
            cboxStatus.Items.Add("待取餐");
            cboxStatus.Items.Add("已取餐");
            cboxStatus.Items.Add("已取消");

            cboxStatus.SelectedIndex = 0; //預設選擇第0項


            //讓dataGridView讀取所有訂單資料
            ///連線資料庫
            ///建立資料庫連線字串
            scsb.DataSource = @".";
            scsb.InitialCatalog = "BentoPOS";
            scsb.IntegratedSecurity = true;


            loadOrders();//加載出 orders 表內容
        }


        //事件 >> 搜尋訂單
        private void ibtnSearch_Click(object sender, EventArgs e)
        {
            /*搜尋規則
              1. 有填訂單ID >> 只用ID查(訂單編號唯一,不受日期/狀態限制)
              2. 沒填ID    >> 用日期區間(含起訖當天) + 狀態查詢 */

            //先驗證輸入,驗證失敗就不執行SQL
            string inputID = txtSearchBar.Text.Trim();//去除前後空白
            int searchOrderID = 0;
            bool isSearchByID = (inputID != "");
            if (isSearchByID)
            {
                if (!Int32.TryParse(inputID, out searchOrderID))
                {
                    MessageBox.Show("訂單ID只能輸入數字");
                    return;   // 直接跳出,不執行查詢
                }
            }
            else if (dtpStart.Value.Date > dtpEnd.Value.Date)
            {
                MessageBox.Show("起始日期不能晚於結束日期");
                return;   // 直接跳出
            }

            //連線至指定資料庫
            GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();
            SqlConnection con  = new SqlConnection(GlobalVariable.strDBConnectionString);
            con.Open();

            //組合SQL語法      ID搜尋/處理狀態搜尋/時間區段搜尋
            string strSQL = @"SELECT orderID 訂單編號,totalPrice 訂單總價, FORMAT(orderTime,'yyyy/MM/dd HH:mm') 訂購時間,
                CASE orderStatus
                WHEN 0 THEN '審核中'
                WHEN 1 THEN '製作中'
                WHEN 2 THEN '待取餐'
                WHEN 3 THEN '已取餐'
                WHEN 10 THEN '已取消'
                END 處理狀態
            FROM orders ";

            ///判斷要接上去的選擇條件之SQL語法,並同時加入對應參數
            string whereClause = "WHERE 1 = 1";//後面可以無腦加上AND條件
            SqlDataAdapter sd = new SqlDataAdapter("", con);

            if (isSearchByID)  //若ID有填 >> 只用ID查
            {
                whereClause += " AND orderID = @SearchID";
                sd.SelectCommand.Parameters.AddWithValue("@SearchID", searchOrderID);
            }
            else
            {
                ///日期區間:起始日 00:00 <= orderTime < 結束日隔天 00:00 (包含結束日整天)
                whereClause += " AND orderTime >= @SearchDateStart AND orderTime < @SearchDateEnd";
                sd.SelectCommand.Parameters.AddWithValue("@SearchDateStart", dtpStart.Value.Date);
                sd.SelectCommand.Parameters.AddWithValue("@SearchDateEnd", dtpEnd.Value.Date.AddDays(1));

                ///狀態有選(第0項為"全部",不加條件)
                if (cboxStatus.SelectedIndex > 0)
                {
                    string selectedStatus = cboxStatus.SelectedItem.ToString();
                    whereClause += " AND orderStatus = @SearchStatus";
                    sd.SelectCommand.Parameters.AddWithValue("@SearchStatus", statusMap[selectedStatus]);
                }
            }

            ///strSQL接上WHERE條件與排序,再交給 SelectCommand 執行
            strSQL += whereClause + " ORDER BY orderTime DESC;";
            sd.SelectCommand.CommandText = strSQL;

            //查詢結果綁定dgvOrders
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dgvOrders.DataSource = dt;

            //關閉連線
            con.Close();            
        }

        //事件 >> 點擊dataGridViewOrders資料後顯示在dataGridViewOrderDetails
        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            /*loadOrderDetail 依賴 SelectionChanged 取得的ID去做查詢*/
            //選取 order 當前列的對應值、訂單金額、訂單狀態
            if (dgvOrders.CurrentRow == null)
            {
                //若不是選取狀態，就跳出方法
                return;
            } 
            else 
            {
                //從 orders 中取值出來
                selID = (int)dgvOrders.CurrentRow.Cells["訂單編號"].Value;
                orderTotal = (int)dgvOrders.CurrentRow.Cells["訂單總價"].Value;
                orderStatus = dgvOrders.CurrentRow.Cells["處理狀態"].Value.ToString();
            }
            //帶出 orderDetails的值
            loadOrderDetails(selID);
        }

      

        //事件 >> 訂單狀態推進按鈕
        private void ibtnNextStatus_Click(object sender, EventArgs e)
        {
            //判斷當前情況,並決定更新 orderStatus 欄位的新值(列舉)
            ///連線至資料庫
            SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString);
            con.Open();

            ///判斷要用哪一條SQL語法去修改 orderStatus 欄位資料
            string strSQL = "";
            int nextStatusSQLParameter = 0;//用處理狀態的列舉來找
            switch (orderStatus)
            {
                case "審核中":
                    strSQL = "UPDATE orders SET orderStatus = @NextStatus WHERE orderID = @SelectID ";
                    nextStatusSQLParameter = (int)OrderStatus.製作中;
                    break;

                case "製作中":
                    strSQL = "UPDATE orders SET orderStatus = @NextStatus WHERE orderID = @SelectID ";
                    nextStatusSQLParameter = (int)OrderStatus.待取餐;
                    break;

                case "待取餐":
                    strSQL = "UPDATE orders SET orderStatus = @NextStatus WHERE orderID = @SelectID ";
                    nextStatusSQLParameter = (int)OrderStatus.已取餐;
                    break;
                default:
                    con.Close();
                    return;//跳出整個方法

            }
            SqlCommand cmd = new SqlCommand(strSQL, con);
            cmd.Parameters.AddWithValue("@NextStatus", nextStatusSQLParameter);
            cmd.Parameters.AddWithValue("@SelectID", selID);
            cmd.ExecuteNonQuery();
            con.Close();

            //重新刷新 orders 表
            int keepOnSelectID = selID;
            loadOrders();

            //保持選取selID對應列
            for (int i = 0; i < dgvOrders.Rows.Count; i++)
            {
                if (dgvOrders.Rows[i].Cells["訂單編號"].Value != null && (int)dgvOrders.Rows[i].Cells["訂單編號"].Value == keepOnSelectID)
                {
                    //找到了對應列後,選中這一列
                    dgvOrders.Rows[i].Selected = true;
                    dgvOrders.CurrentCell = dgvOrders.Rows[i].Cells[0];
                    break; //找到就停,不用繼續找
                }
            }

            //重新取回keepOnSelectID
            selID = keepOnSelectID;
            orderStatus = dgvOrders.CurrentRow.Cells["處理狀態"].Value.ToString();
            orderTotal = (int)dgvOrders.CurrentRow.Cells["訂單總價"].Value;
            loadOrderDetails(keepOnSelectID);
        }
              

        
        //事件 >> 取消訂單
        private void ibtnCancel_Click(object sender, EventArgs e)
        {
            //防呆1 >> 沒有選取任何訂單(例如列表為空)就不執行
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("請先在左側列表選擇要取消的訂單");
                return;
            }

            ///以畫面上目前選取的那一列為準,重新取回訂單資訊
            ///(剛進入頁面時第一列看起來已選取,但 SelectionChanged 尚未觸發,selID 仍是 0)
            selID = (int)dgvOrders.CurrentRow.Cells["訂單編號"].Value;
            orderTotal = (int)dgvOrders.CurrentRow.Cells["訂單總價"].Value;
            orderStatus = dgvOrders.CurrentRow.Cells["處理狀態"].Value.ToString();

            //防呆2 >> 已取餐或已取消的訂單不能再取消
            if (orderStatus == "已取餐" || orderStatus == "已取消")
            {
                MessageBox.Show($"訂單 {selID} 目前狀態為「{orderStatus}」,無法取消");
                return;
            }

            //防呆3 >> 取消前再確認一次,避免誤按
            DialogResult confirm = MessageBox.Show(
                $"確定要取消訂單 {selID} 嗎?\n訂單金額:{orderTotal}元\n目前狀態:{orderStatus}\n\n取消後無法復原。",
                "取消訂單確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);//預設停在「否」,避免連按 Enter 誤取消
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            ///連線至資料庫
            SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString);
            con.Open();

            ///判斷要用哪一條SQL語法去修改 orderStatus 欄位資料
            string strSQL = "UPDATE orders SET orderStatus = @CancelStatus WHERE orderID = @SelectID;";
            int cancelStatusSQLParameter = (int)OrderStatus.已取消;

            SqlCommand cmd = new SqlCommand(strSQL, con);
            cmd.Parameters.AddWithValue("@CancelStatus", cancelStatusSQLParameter);
            cmd.Parameters.AddWithValue("@SelectID", selID);
            cmd.ExecuteNonQuery();
            con.Close();

            //重新刷新 orders 表
            int keepOnSelectID = selID;
            loadOrders();

            //保持選取selID對應列
            for (int i = 0; i < dgvOrders.Rows.Count; i++)
            {
                if (dgvOrders.Rows[i].Cells["訂單編號"].Value != null && (int)dgvOrders.Rows[i].Cells["訂單編號"].Value == keepOnSelectID)
                {
                    //找到了對應列後,選中這一列
                    dgvOrders.Rows[i].Selected = true;
                    dgvOrders.CurrentCell = dgvOrders.Rows[i].Cells[0];
                    break; //找到就停,不用繼續找
                }
            }

            //重新取回keepOnSelectID
            selID = keepOnSelectID;
            orderStatus = dgvOrders.CurrentRow.Cells["處理狀態"].Value.ToString();
            orderTotal = (int)dgvOrders.CurrentRow.Cells["訂單總價"].Value;
            //刷新 orderDetails 
            loadOrderDetails(keepOnSelectID);
        }

        //方法 >> 讀取orders
        void loadOrders()
        {
            //先解除 Selection_Changed 的事件綁定
            dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;

            ///連線到指定資料庫
            GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();
            SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString);
            con.Open();

            ///下SQL指令
            string strSQL = @"SELECT orderID 訂單編號,totalPrice 訂單總價, FORMAT(orderTime,'yyyy/MM/dd HH:mm') 訂購時間, 
            CASE orderStatus 
                WHEN 0 THEN '審核中' 
                WHEN 1 THEN '製作中'
                WHEN 2 THEN '待取餐'
                WHEN 3 THEN '已取餐'
                WHEN 10 THEN '已取消'
            END 處理狀態 
            FROM orders
            WHERE CAST(orderTime AS DATE) = CAST(GETDATE() AS DATE)";
            SqlDataAdapter sd = new SqlDataAdapter(strSQL, con);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dgvOrders.DataSource = dt; //此時不會觸發 Selection_Changed 事件
            con.Close();

            //再掛回
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        }



        //方法 >> 重新刷新訂單明細
        void loadOrderDetails(int inputOrderID)
        {
            //憑selID去DB取回對應OrderDetail資料
            ///連線至資料庫
            SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString);
            con.Open();

            string strSQL = @"SELECT products.productName 品項, orderDetails.quantity 數量, orderDetails.customizeDetail 客製 ,orderDetails.subTotal 小計 FROM  orderDetails JOIN products ON orderDetails.productID = products.productID WHERE orderDetails.orderID = @SearchID";
            SqlDataAdapter sd = new SqlDataAdapter(strSQL, con);
            sd.SelectCommand.Parameters.AddWithValue("@SearchID", inputOrderID);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            ///dgv顯示
            dgvOrderDetails.DataSource = dt;
            ///訂單編號label
            lblOrderID.Text = $"訂單編號 : {inputOrderID}";
            ///訂單總價
            lblOrderTotal.Text = $"訂單總價 : {orderTotal}";
            ///處理狀態
            lblOrderStatus.Text = $"處理狀態 : {orderStatus}";

            //關閉資料庫連線
            con.Close();


            // 狀態推進按鈕文字更新(下一階段為何)
            ///依現在狀態 判斷 下一階段 文字
            string nextStatus = "";
            switch (orderStatus)
            {
                case "審核中":
                    nextStatus = "製作中";
                    break;

                case "製作中":
                    nextStatus = "待取餐";
                    break;

                case "待取餐":
                    nextStatus = "已取餐";
                    break;

                case "已取餐":
                    break;

                case "已取消":
                    break;
            }
            ///將nextStatus文字更新進 ibtnNextStatus , 若訂單當前狀態為"已取餐"&"已取消"則不開放狀態推進按鈕
            if (nextStatus != "")
            {
                ibtnNextStatus.Text = nextStatus;
                ibtnNextStatus.Enabled = true;
            }
            else
            {
                ibtnNextStatus.Enabled = false;
            }

            //若該筆訂單狀態已經為"已取消",則取消訂單案件失效
            if (orderStatus == "已取消" || orderStatus == "已取餐")
            {
                ibtnCancel.Enabled = false;
            }
            else 
            {
                ibtnCancel.Enabled = true;
            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

