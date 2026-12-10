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

        //目前訂單列表的查詢條件 >> 推進狀態/取消後,用同樣條件重新查詢
        bool queryByID = false;              //true:用訂單ID查;false:用日期區間+狀態查
        int queryOrderID = 0;                //查詢的訂單ID
        DateTime queryStart = DateTime.Today;//查詢起始日(含)
        DateTime queryEnd = DateTime.Today;  //查詢結束日(含)
        int? queryStatus = null;             //查詢的處理狀態,null 代表全部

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


            //預設列出今天的全部訂單(查詢條件的預設值即為今天、全部狀態)
            loadOrders();
            selectFirstOrder();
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

            //驗證通過 >> 把畫面上的條件存成「目前查詢條件」
            queryByID = isSearchByID;
            queryOrderID = searchOrderID;
            queryStart = dtpStart.Value.Date;
            queryEnd = dtpEnd.Value.Date;
            ///狀態有選(第0項為"全部" >> null 代表不加條件)
            queryStatus = null;
            if (cboxStatus.SelectedIndex > 0)
            {
                queryStatus = statusMap[cboxStatus.SelectedItem.ToString()];
            }

            //依目前查詢條件讀取訂單,並預設選取第一筆
            loadOrders();
            selectFirstOrder();
        }

        //事件 >> 點擊dataGridViewOrders資料後顯示在dataGridViewOrderDetails
        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            //從目前選取列取回訂單編號、金額、狀態,並帶出明細
            showCurrentOrder();
        }

      

        //事件 >> 訂單狀態推進按鈕
        private void ibtnNextStatus_Click(object sender, EventArgs e)
        {
            //判斷當前情況,並決定更新 orderStatus 欄位的新值(列舉)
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
                    return;//已取餐/已取消/未選取 >> 不能推進,跳出整個方法

            }

            ///連線至資料庫並執行更新
            try
            {
                using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                using (SqlCommand cmd = new SqlCommand(strSQL, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@NextStatus", nextStatusSQLParameter);
                    cmd.Parameters.AddWithValue("@SelectID", selID);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"訂單狀態更新失敗,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //用目前查詢條件重新讀取列表,並選回剛才操作的訂單
            refreshOrdersAndReselect(selID);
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

            ///修改 orderStatus 欄位為「已取消」
            string strSQL = "UPDATE orders SET orderStatus = @CancelStatus WHERE orderID = @SelectID;";
            int cancelStatusSQLParameter = (int)OrderStatus.已取消;

            ///連線至資料庫並執行更新
            try
            {
                using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                using (SqlCommand cmd = new SqlCommand(strSQL, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@CancelStatus", cancelStatusSQLParameter);
                    cmd.Parameters.AddWithValue("@SelectID", selID);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"取消訂單失敗,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //用目前查詢條件重新讀取列表,並選回剛才操作的訂單
            refreshOrdersAndReselect(selID);
        }

        //方法 >> 依「目前查詢條件」讀取orders
        void loadOrders()
        {
            //先解除 Selection_Changed 的事件綁定
            dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;

            ///連線到指定資料庫(SqlDataAdapter.Fill 會自動開啟與關閉連線)
            GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();
            SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString);

            ///下SQL指令      ID搜尋/處理狀態搜尋/時間區段搜尋
            string strSQL = @"SELECT orderID 訂單編號,totalPrice 訂單總價, FORMAT(orderTime,'yyyy/MM/dd HH:mm') 訂購時間,
            CASE orderStatus
                WHEN 0 THEN '審核中'
                WHEN 1 THEN '製作中'
                WHEN 2 THEN '待取餐'
                WHEN 3 THEN '已取餐'
                WHEN 10 THEN '已取消'
            END 處理狀態
            FROM orders ";

            ///依查詢條件接上WHERE語法,並同時加入對應參數
            string whereClause = "WHERE 1 = 1";//後面可以無腦加上AND條件
            SqlDataAdapter sd = new SqlDataAdapter("", con);

            if (queryByID)  //用ID查 >> 只用ID
            {
                whereClause += " AND orderID = @SearchID";
                sd.SelectCommand.Parameters.AddWithValue("@SearchID", queryOrderID);
            }
            else
            {
                ///日期區間:起始日 00:00 <= orderTime < 結束日隔天 00:00 (包含結束日整天)
                whereClause += " AND orderTime >= @SearchDateStart AND orderTime < @SearchDateEnd";
                sd.SelectCommand.Parameters.AddWithValue("@SearchDateStart", queryStart);
                sd.SelectCommand.Parameters.AddWithValue("@SearchDateEnd", queryEnd.AddDays(1));

                ///有指定狀態才加條件
                if (queryStatus != null)
                {
                    whereClause += " AND orderStatus = @SearchStatus";
                    sd.SelectCommand.Parameters.AddWithValue("@SearchStatus", queryStatus.Value);
                }
            }

            ///strSQL接上WHERE條件與排序(新訂單在上),再交給 SelectCommand 執行
            sd.SelectCommand.CommandText = strSQL + whereClause + " ORDER BY orderTime DESC;";

            try
            {
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dgvOrders.DataSource = dt; //此時不會觸發 Selection_Changed 事件
            }
            catch (SqlException ex)
            {
                ///讀取失敗 >> 保留畫面上原本的列表
                MessageBox.Show($"讀取訂單失敗,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ///無論成功或失敗都釋放連線與 adapter
                sd.Dispose();
                con.Dispose();
            }

            //再掛回
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        }

        //方法 >> 選取列表第一筆訂單並顯示明細(列表為空則清空明細)
        void selectFirstOrder()
        {
            if (dgvOrders.Rows.Count > 0)
            {
                selectOrderRow(dgvOrders.Rows[0]);
            }
            else
            {
                clearOrderSelection();
            }
        }

        //方法 >> 推進狀態/取消後:用目前查詢條件重新讀取,並選回原本那筆訂單
        void refreshOrdersAndReselect(int keepOnSelectID)
        {
            loadOrders();

            //找出原本那筆訂單所在的列
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if ((int)row.Cells["訂單編號"].Value == keepOnSelectID)
                {
                    selectOrderRow(row);
                    return; //找到就選取並結束
                }
            }

            //找不到 >> 該訂單已不符合目前查詢條件(例如依狀態篩選時被推進到下一階段)
            clearOrderSelection();
        }

        //方法 >> 選取指定列,並顯示該筆訂單的明細
        void selectOrderRow(DataGridViewRow row)
        {
            ///選取時先解除事件,避免 SelectionChanged 重複讀取明細
            dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;
            dgvOrders.CurrentCell = row.Cells[0];
            row.Selected = true;
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;

            showCurrentOrder();
        }

        //方法 >> 取消列表選取,並清空右側訂單資訊、停用操作按鈕
        void clearOrderSelection()
        {
            dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;
            dgvOrders.CurrentCell = null;
            dgvOrders.ClearSelection();
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;

            ///清空目前訂單資訊
            selID = 0;
            orderTotal = 0;
            orderStatus = "";
            dgvOrderDetails.DataSource = null;
            lblOrderID.Text = "訂單編號 :";
            lblOrderTotal.Text = "訂單總價 :";
            lblOrderStatus.Text = "處理狀態 :";

            ///沒有選取訂單 >> 不能推進或取消
            ibtnNextStatus.Text = "推進狀態";
            ibtnNextStatus.Enabled = false;
            ibtnCancel.Enabled = false;
        }

        //方法 >> 從目前選取列取回訂單資訊,並帶出明細
        void showCurrentOrder()
        {
            if (dgvOrders.CurrentRow == null)
            {
                return; //沒有選取任何列
            }
            selID = (int)dgvOrders.CurrentRow.Cells["訂單編號"].Value;
            orderTotal = (int)dgvOrders.CurrentRow.Cells["訂單總價"].Value;
            orderStatus = dgvOrders.CurrentRow.Cells["處理狀態"].Value.ToString();
            loadOrderDetails(selID);
        }



        //方法 >> 重新刷新訂單明細
        void loadOrderDetails(int inputOrderID)
        {
            //憑selID去DB取回對應OrderDetail資料
            ///客製欄位存的是飯量列舉值(RiceAmount),轉成文字顯示;NULL 代表無客製(單點/小菜)
            string strSQL = @"SELECT products.productName 品項, orderDetails.quantity 數量,
                CASE orderDetails.customizeDetail
                    WHEN 1 THEN '正常'
                    WHEN 2 THEN '少飯'
                    WHEN 3 THEN '無飯'
                    ELSE '-'
                END 客製,
                orderDetails.subTotal 小計
            FROM orderDetails JOIN products ON orderDetails.productID = products.productID
            WHERE orderDetails.orderID = @SearchID";
            DataTable dt = new DataTable();
            try
            {
                ///連線至資料庫(SqlDataAdapter.Fill 會自動開啟與關閉連線)
                using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                using (SqlDataAdapter sd = new SqlDataAdapter(strSQL, con))
                {
                    sd.SelectCommand.Parameters.AddWithValue("@SearchID", inputOrderID);
                    sd.Fill(dt);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"讀取訂單明細失敗,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ///dgv顯示(讀取失敗時為空白)
            dgvOrderDetails.DataSource = dt;
            ///訂單編號label
            lblOrderID.Text = $"訂單編號 : {inputOrderID}";
            ///訂單總價
            lblOrderTotal.Text = $"訂單總價 : {orderTotal}";
            ///處理狀態
            lblOrderStatus.Text = $"處理狀態 : {orderStatus}";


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

        //事件 >> 開啟報表統計頁面
        private void ibtnReport_Click(object sender, EventArgs e)
        {
            FormReport formReport = new FormReport();
            formReport.ShowDialog();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

