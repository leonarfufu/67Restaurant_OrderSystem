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
using System.Windows.Forms.DataVisualization.Charting;//Chart圖表使用

namespace Project_OrderSystem
{
    public partial class FormReport : Form
    {
        /*類別變數*/
        //資料庫連線字串建立器
        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();

        //只有「已取餐」(交易完成)的訂單才計入營業額
        int countedStatus = (int)OrderStatus.已取餐;

        //營收趨勢圖的分組單位
        enum GroupUnit
        {
            小時,
            日,
            週
        }

        //配色
        Color mainRed = Color.FromArgb(200, 37, 30);
        Color bgPink = Color.FromArgb(245, 232, 231);
        Color textGray = Color.FromArgb(61, 61, 61);

        //圖表的兩個區塊名稱
        const string AREA_REVENUE = "areaRevenue";//上方:營收趨勢
        const string AREA_TOP = "areaTop";        //下方:熱銷商品

        public FormReport()
        {
            InitializeComponent();
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            //===外觀設定===
            this.BackColor = bgPink;
            label1.ForeColor = mainRed;
            panelQuery.BackColor = bgPink;
            panelSummary.BackColor = Color.White;
            lblStart.ForeColor = textGray;
            lblEnd.ForeColor = textGray;
            lblTotalRevenue.ForeColor = textGray;
            lblOrderCount.ForeColor = textGray;
            lblAvgPrice.ForeColor = textGray;

            ///快速期間按鈕(次要按鈕)
            foreach (Button btn in new Button[] { btnDaily, btnWeekly, btnMonthly, btnSeasonly })
            {
                btn.BackColor = Color.White;
                btn.ForeColor = mainRed;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = mainRed;
                btn.FlatAppearance.MouseOverBackColor = bgPink;
            }

            ///查詢按鈕(主要按鈕)
            btnQuery.BackColor = mainRed;
            btnQuery.ForeColor = Color.White;
            btnQuery.FlatStyle = FlatStyle.Flat;
            btnQuery.FlatAppearance.BorderSize = 0;
            btnQuery.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 25, 20);
            //===外觀設定===

            //建立資料庫連線字串
            scsb.DataSource = @".";
            scsb.InitialCatalog = "BentoPOS";
            scsb.IntegratedSecurity = true;
            GlobalVariable.strDBConnectionString = scsb.ConnectionString.ToString();

            //建立圖表的兩個區塊
            setupChart();

            //預設顯示日報
            btnDaily_Click(null, null);
        }

        //事件 >> 日報:今天,依小時分組
        private void btnDaily_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            showReport(today, today, GroupUnit.小時, "日報");
        }

        //事件 >> 周報:本週一 ~ 本週日,依日分組
        private void btnWeekly_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            int daysFromMonday = ((int)today.DayOfWeek + 6) % 7;//週一=0 ... 週日=6
            DateTime monday = today.AddDays(-daysFromMonday);
            showReport(monday, monday.AddDays(6), GroupUnit.日, "周報");
        }

        //事件 >> 月報:本月1日 ~ 月底,依日分組
        private void btnMonthly_Click(object sender, EventArgs e)
        {
            DateTime firstDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            showReport(firstDay, firstDay.AddMonths(1).AddDays(-1), GroupUnit.日, "月報");
        }

        //事件 >> 季報:本季第一天 ~ 本季最後一天,依週分組
        private void btnSeasonly_Click(object sender, EventArgs e)
        {
            int firstMonth = (DateTime.Today.Month - 1) / 3 * 3 + 1;//本季第一個月:1、4、7、10
            DateTime firstDay = new DateTime(DateTime.Today.Year, firstMonth, 1);
            showReport(firstDay, firstDay.AddMonths(3).AddDays(-1), GroupUnit.週, "季報");
        }

        //事件 >> 自訂期間查詢
        private void btnQuery_Click(object sender, EventArgs e)
        {
            DateTime start = dateTimePicker1.Value.Date;
            DateTime end = dateTimePicker2.Value.Date;
            if (start > end)
            {
                MessageBox.Show("起始日期不能晚於結束日期");
                return;
            }

            ///依期間長短自動決定分組單位:單日依小時、兩個月內依日、更長依週
            int days = (end - start).Days + 1;
            GroupUnit unit;
            if (days == 1)
            {
                unit = GroupUnit.小時;
            }
            else if (days <= 62)
            {
                unit = GroupUnit.日;
            }
            else
            {
                unit = GroupUnit.週;
            }
            showReport(start, end, unit, "自訂期間");
        }

        //方法 >> 查詢指定期間(含起訖當天)的報表,並更新摘要與圖表
        void showReport(DateTime start, DateTime end, GroupUnit unit, string reportName)
        {
            //日期欄位同步顯示目前的報表期間
            dateTimePicker1.Value = start;
            dateTimePicker2.Value = end;

            ///查詢範圍:起始日 00:00 <= orderTime < 結束日隔天 00:00
            DateTime rangeEnd = end.AddDays(1);

            List<DateTime> orderTimes = new List<DateTime>();//每筆訂單的時間
            List<int> orderPrices = new List<int>();        //每筆訂單的金額
            DataTable dtTop = new DataTable();               //熱銷商品

            try
            {
                using (SqlConnection con = new SqlConnection(GlobalVariable.strDBConnectionString))
                {
                    con.Open();

                    //1. 取出期間內所有已取餐的訂單
                    string strSQL = @"SELECT orderTime, totalPrice FROM orders
                        WHERE orderStatus = @Status AND orderTime >= @Start AND orderTime < @End";
                    using (SqlCommand cmd = new SqlCommand(strSQL, con))
                    {
                        cmd.Parameters.AddWithValue("@Status", countedStatus);
                        cmd.Parameters.AddWithValue("@Start", start);
                        cmd.Parameters.AddWithValue("@End", rangeEnd);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orderTimes.Add(Convert.ToDateTime(reader["orderTime"]));
                                orderPrices.Add(Convert.ToInt32(reader["totalPrice"]));
                            }
                        }
                    }

                    //2. 熱銷商品前5名(依銷售份數)
                    strSQL = @"SELECT TOP 5 products.productName 品項, SUM(orderDetails.quantity) 份數
                        FROM orderDetails
                        JOIN orders ON orderDetails.orderID = orders.orderID
                        JOIN products ON orderDetails.productID = products.productID
                        WHERE orders.orderStatus = @Status AND orders.orderTime >= @Start AND orders.orderTime < @End
                        GROUP BY products.productID, products.productName
                        ORDER BY 份數 DESC, products.productName";
                    SqlDataAdapter sd = new SqlDataAdapter(strSQL, con);
                    sd.SelectCommand.Parameters.AddWithValue("@Status", countedStatus);
                    sd.SelectCommand.Parameters.AddWithValue("@Start", start);
                    sd.SelectCommand.Parameters.AddWithValue("@End", rangeEnd);
                    sd.Fill(dtTop);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"讀取報表資料失敗,請確認資料庫連線。\n\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //摘要:總營業額、訂單筆數、平均客單價
            long totalRevenue = orderPrices.Sum(p => (long)p);
            int orderCount = orderPrices.Count;
            long avgPrice = orderCount == 0 ? 0 : (long)Math.Round((double)totalRevenue / orderCount);
            lblTotalRevenue.Text = $"總營業額 : {totalRevenue:#,0} 元";
            lblOrderCount.Text = $"訂單筆數 : {orderCount} 筆";
            lblAvgPrice.Text = $"平均客單價 : {avgPrice:#,0} 元";
            layoutSummaryLabels();

            //圖表
            string periodText = start == end ? $"{start:yyyy/MM/dd}" : $"{start:yyyy/MM/dd} ~ {end:yyyy/MM/dd}";
            drawRevenueChart(start, end, unit, orderTimes, orderPrices, $"{reportName}  {periodText}  營收(依{unit})");
            drawTopProductsChart(dtTop);
        }

        //方法 >> 摘要的三個Label依文字長度由左往右排列,避免金額變長時互相重疊
        void layoutSummaryLabels()
        {
            int x = lblTotalRevenue.Left;
            int gap = 60;
            foreach (Label lbl in new Label[] { lblTotalRevenue, lblOrderCount, lblAvgPrice })
            {
                lbl.Left = x;
                x += lbl.Width + gap;
            }
        }

        //方法 >> 建立圖表:上方營收趨勢、下方熱銷商品
        void setupChart()
        {
            ///清掉設計工具產生的預設區塊與數列
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();
            chart1.Titles.Clear();
            chart1.BackColor = Color.White;

            Font axisFont = new Font("微軟正黑體", 10);

            ///上方區塊:營收趨勢(直條圖)
            ChartArea areaRevenue = new ChartArea(AREA_REVENUE);
            areaRevenue.Position = new ElementPosition(0, 6, 100, 52);//(x, y, 寬, 高) 單位為百分比
            areaRevenue.AxisX.MajorGrid.Enabled = false;
            areaRevenue.AxisX.LabelStyle.Font = axisFont;
            areaRevenue.AxisY.LabelStyle.Font = axisFont;
            areaRevenue.AxisY.LabelStyle.Format = "#,0";
            areaRevenue.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 220, 219);
            areaRevenue.AxisY.Title = "營業額(元)";
            areaRevenue.AxisY.TitleFont = axisFont;
            chart1.ChartAreas.Add(areaRevenue);

            Series seriesRevenue = new Series("營業額");
            seriesRevenue.ChartArea = AREA_REVENUE;
            seriesRevenue.ChartType = SeriesChartType.Column;
            seriesRevenue.Color = mainRed;
            seriesRevenue.Font = axisFont;
            chart1.Series.Add(seriesRevenue);

            ///下方區塊:熱銷商品前5名(橫條圖)
            ChartArea areaTop = new ChartArea(AREA_TOP);
            areaTop.Position = new ElementPosition(0, 64, 100, 36);
            areaTop.AxisX.MajorGrid.Enabled = false;
            areaTop.AxisX.Interval = 1;//每個商品名稱都顯示
            areaTop.AxisX.LabelStyle.Font = new Font("微軟正黑體", 11);
            areaTop.AxisY.LabelStyle.Font = axisFont;
            areaTop.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 220, 219);
            areaTop.AxisY.Title = "銷售份數";
            areaTop.AxisY.TitleFont = axisFont;
            chart1.ChartAreas.Add(areaTop);

            Series seriesTop = new Series("熱銷商品");
            seriesTop.ChartArea = AREA_TOP;
            seriesTop.ChartType = SeriesChartType.Bar;
            seriesTop.Color = Color.FromArgb(232, 120, 110);
            seriesTop.Font = axisFont;
            seriesTop.IsValueShownAsLabel = true;
            seriesTop.LabelFormat = "0 份";
            chart1.Series.Add(seriesTop);

            ///兩個區塊的標題
            Font titleFont = new Font("微軟正黑體", 14, FontStyle.Bold);
            chart1.Titles.Add(new Title("", Docking.Top, titleFont, textGray) { Name = "titleRevenue", Position = new ElementPosition(0, 0, 100, 6) });
            chart1.Titles.Add(new Title("", Docking.Top, titleFont, textGray) { Name = "titleTop", Position = new ElementPosition(0, 58, 100, 6) });
        }

        //方法 >> 畫營收趨勢:依分組單位建立每一格(沒有訂單的格子為0),再把訂單金額加進對應的格子
        void drawRevenueChart(DateTime start, DateTime end, GroupUnit unit, List<DateTime> orderTimes, List<int> orderPrices, string title)
        {
            List<string> labels = new List<string>();//X軸文字
            switch (unit)
            {
                case GroupUnit.小時:
                    for (int h = 0; h < 24; h++)
                    {
                        labels.Add($"{h:00}時");
                    }
                    break;
                case GroupUnit.日:
                    for (DateTime d = start; d <= end; d = d.AddDays(1))
                    {
                        labels.Add($"{d:MM/dd}");
                    }
                    break;
                case GroupUnit.週:
                    for (DateTime d = start; d <= end; d = d.AddDays(7))
                    {
                        DateTime weekEnd = d.AddDays(6) < end ? d.AddDays(6) : end;//最後一週不超過結束日
                        labels.Add($"{d:MM/dd}~{weekEnd:MM/dd}");
                    }
                    break;
            }

            ///把每筆訂單金額加進對應的格子
            long[] sums = new long[labels.Count];
            for (int i = 0; i < orderTimes.Count; i++)
            {
                int index;
                switch (unit)
                {
                    case GroupUnit.小時:
                        index = orderTimes[i].Hour;
                        break;
                    case GroupUnit.日:
                        index = (orderTimes[i].Date - start).Days;
                        break;
                    default://週
                        index = (orderTimes[i].Date - start).Days / 7;
                        break;
                }
                sums[index] += orderPrices[i];
            }

            ///畫到圖表上
            Series series = chart1.Series["營業額"];
            series.Points.Clear();
            for (int i = 0; i < labels.Count; i++)
            {
                int pointIndex = series.Points.AddXY(labels[i], sums[i]);
                ///只在有營業額的柱子上顯示金額,避免一排0擠在一起
                series.Points[pointIndex].Label = sums[i] > 0 ? $"{sums[i]:#,0}" : "";
            }

            ///X軸:格子少時每格都顯示文字,格子多時交給圖表自動調整
            chart1.ChartAreas[AREA_REVENUE].AxisX.Interval = labels.Count <= 31 ? 1 : 0;
            chart1.Titles["titleRevenue"].Text = title;
        }

        //方法 >> 畫熱銷商品前5名
        void drawTopProductsChart(DataTable dtTop)
        {
            Series series = chart1.Series["熱銷商品"];
            series.Points.Clear();

            ///橫條圖由下往上畫,所以從第5名開始加,第1名才會在最上面
            for (int i = dtTop.Rows.Count - 1; i >= 0; i--)
            {
                series.Points.AddXY(dtTop.Rows[i]["品項"].ToString(), Convert.ToInt32(dtTop.Rows[i]["份數"]));
            }

            chart1.Titles["titleTop"].Text = dtTop.Rows.Count > 0 ? "熱銷商品 前5名" : "熱銷商品 前5名(此期間無銷售資料)";
        }
    }
}
