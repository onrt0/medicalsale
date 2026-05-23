using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace medicalsale
{
    public partial class Formadmin: Form
    {
        public static int state;
        public static int info;
        public Formadmin()
        {

            InitializeComponent();
            if (Form1.logman == 1)
            {
                label1.Text = "员工";
                经理信息ToolStripMenuItem.Visible = false; // 员工登录时隐藏经理信息菜单
            }
            else
            {
                label1.Text = "经理";
            }
        }
        private void Formadmin_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=.;Initial Catalog=medicalsale;Integrated Security=True"; // 数据库连接字符串
            this.label2.Text = Form1.name;
            class1 c = new class1();
            c.connect(); // 连接并打开数据库
                         // SQL 查询
            string query = @"
SELECT TOP (100) PERCENT p.Date, 
       SUM(p.SalePrice * p.Quantity) AS TotalSalesRevenue, 
       SUM(ie.PurchasePrice * p.Quantity) AS TotalCostOfGoods, 
       SUM(p.SalePrice * p.Quantity) - SUM(ie.PurchasePrice * p.Quantity) AS Profit
FROM dbo.Purchase AS p 
INNER JOIN dbo.InventoryEntry AS ie ON p.ProductID = ie.ProductID AND p.Date >= ie.Date
GROUP BY p.Date
ORDER BY p.Date";
            // 使用 SqlDataAdapter 填充 DataSet
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "SalesData"); // 填充 DataSet 并指定表名

                // 填充 Chart 控件
                FillChart(dataSet.Tables["SalesData"]); // 使用 DataSet 中的 DataTable 填充 Chart
            }
        }

        private void FillChart(DataTable dataTable)
        {
            // 清空 Chart 控件
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            // 添加 ChartArea
            ChartArea chartArea = new ChartArea();
            chartArea.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea);

            // 添加 Series
            Series salesSeries = new Series("当日总收入（元）");
            salesSeries.ChartType = SeriesChartType.Column; // 更改为折线图
            salesSeries.XValueType = ChartValueType.DateTime;
            salesSeries.YAxisType = AxisType.Primary;
            salesSeries.BorderWidth = 3;
            salesSeries.LabelFormat = "{f2}";
            salesSeries.IsValueShownAsLabel = true;
            chart1.Series.Add(salesSeries);

            Series costSeries = new Series("当日总成本（元）");
            costSeries.ChartType = SeriesChartType.Column; // 更改为折线图
            costSeries.XValueType = ChartValueType.DateTime;
            costSeries.YAxisType = AxisType.Primary;
            costSeries.BorderWidth = 3;
            costSeries.IsValueShownAsLabel = true;
            costSeries.LabelFormat = "{F2}";
            chart1.Series.Add(costSeries);

            Series profitSeries = new Series("当日利润（元）");
            profitSeries.ChartType = SeriesChartType.Column; // 更改为折线图
            profitSeries.XValueType = ChartValueType.DateTime;
            profitSeries.YAxisType = AxisType.Primary;
            profitSeries.BorderWidth = 3;
            profitSeries.LabelFormat = "{F2}";
            profitSeries.IsValueShownAsLabel = true;
            chart1.Series.Add(profitSeries);

            // 添加数据点
            foreach (DataRow row in dataTable.Rows)
            {
                salesSeries.Points.AddXY(DateTime.Parse(row["Date"].ToString()), Convert.ToDouble(row["TotalSalesRevenue"]));
                costSeries.Points.AddXY(DateTime.Parse(row["Date"].ToString()), Convert.ToDouble(row["TotalCostOfGoods"]));
                profitSeries.Points.AddXY(DateTime.Parse(row["Date"].ToString()), Convert.ToDouble(row["Profit"]));
            }

            chartArea.BackColor = Color.WhiteSmoke; // Light gray background
            // 设置 ChartArea 的网格线颜色
            chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray; // Light gray grid lines
            chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray; // Light gray grid lines
        }

        private void Formadmin_Load1(object sender, EventArgs e)
        {
            string connectionString = "Data Source=.;Initial Catalog=medicalsale;Integrated Security=True";
            class1 c = new class1();
            c.connect(); // 连接并打开数据库

            // SQL 查询
            string query = @"
SELECT 
    FORMAT(CAST(p.Date AS DATE), 'yyyy-MM') AS Month, 
    SUM(p.SalePrice * p.Quantity) AS TotalSalesRevenue, 
    SUM(ie.PurchasePrice * p.Quantity) AS TotalCostOfGoods, 
    SUM(p.SalePrice * p.Quantity) - SUM(ie.PurchasePrice * p.Quantity) AS Profit
FROM 
    dbo.Purchase AS p 
INNER JOIN 
    dbo.InventoryEntry AS ie ON p.ProductID = ie.ProductID AND p.Date >= ie.Date
GROUP BY 
    FORMAT(CAST(p.Date AS DATE), 'yyyy-MM')
ORDER BY 
    Month;";

            // 使用 SqlDataAdapter 填充 DataSet
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "SalesData"); // 填充 DataSet 并指定表名

                // 填充 Chart 控件
                FillChart1(dataSet.Tables["SalesData"]); // 使用 DataSet 中的 DataTable 填充 Chart
            }
        }

        private void FillChart1(DataTable dataTable)
        {
            // 清空 Chart 控件
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            // 添加 ChartArea
            ChartArea chartArea = new ChartArea();
            chartArea.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea);

            // 添加 Series
            Series salesSeries = new Series("月收入（元）");
            salesSeries.ChartType = SeriesChartType.Column;
            salesSeries.XValueType = ChartValueType.DateTime; // 确保 X 轴的值类型为 DateTime
            salesSeries.YAxisType = AxisType.Primary;
            salesSeries.BorderWidth = 3;
            salesSeries.LabelFormat = "{f2}";
            salesSeries.IsValueShownAsLabel = true;
            chart1.Series.Add(salesSeries);

            Series costSeries = new Series("月成本（元）");
            costSeries.ChartType = SeriesChartType.Column;
            costSeries.XValueType = ChartValueType.DateTime; // 确保 X 轴的值类型为 DateTime
            costSeries.YAxisType = AxisType.Primary;
            costSeries.BorderWidth = 3;
            costSeries.LabelFormat = "{f2}";
            costSeries.IsValueShownAsLabel = true;
            chart1.Series.Add(costSeries);

            Series profitSeries = new Series("月利润（元）");
            profitSeries.ChartType = SeriesChartType.Column;
            profitSeries.XValueType = ChartValueType.DateTime; // 确保 X 轴的值类型为 DateTime
            profitSeries.YAxisType = AxisType.Primary;
            profitSeries.BorderWidth = 3;
            profitSeries.LabelFormat = "{f2}";
            profitSeries.IsValueShownAsLabel = true;
            chart1.Series.Add(profitSeries);

            // 设置 X轴标题
            chartArea.AxisX.Title = "日期";
            chartArea.AxisX.TitleFont = new Font("Microsoft Sans Serif", 10);

            // 设置 X轴标签格式为月/年
            chartArea.AxisX.LabelStyle.Format = "MMM/yyyy";

            // 设置 X轴标签间隔为每月一个标签
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.IntervalType = DateTimeIntervalType.Months;

            // 获取当前日期
            DateTime currentDate = DateTime.Now;

            // 添加数据点
            for (int i = 0; i < 12; i++)
            {
                DateTime month = currentDate.AddMonths(-i);
                string monthStr = month.ToString("yyyy-MM");
                DataRow[] rows = dataTable.Select("Month = '" + monthStr + "'");
                if (rows.Length > 0)
                {
                    double totalSalesRevenue = Convert.ToDouble(rows[0]["TotalSalesRevenue"]);
                    double totalCostOfGoods = Convert.ToDouble(rows[0]["TotalCostOfGoods"]);
                    double profit = Convert.ToDouble(rows[0]["Profit"]);

                    salesSeries.Points.AddXY(month, totalSalesRevenue);
                    costSeries.Points.AddXY(month, totalCostOfGoods);
                    profitSeries.Points.AddXY(month, profit);
                }
                else
                {
                    salesSeries.Points.AddXY(month, 0);
                    costSeries.Points.AddXY(month, 0);
                    profitSeries.Points.AddXY(month, 0);
                }
            }

            // 设置 X轴的最小值和最大值，确保显示十二个月
            DateTime minDate = currentDate.AddMonths(-11);
            DateTime maxDate = currentDate.AddMonths(1);
            chartArea.AxisX.Minimum = minDate.ToOADate();
            chartArea.AxisX.Maximum = maxDate.ToOADate();
            // 设置 ChartArea 的背景颜色
            chartArea.BackColor = Color.WhiteSmoke; // Light gray background

            // 设置 ChartArea 的网格线颜色
            chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray; // Light gray grid lines
            chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray; // Light gray grid lines
        }



        private void 退出登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("确认退出吗? ", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                this.Close();
                return;
            }
        }

        private void 入库登记ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void 销售登记ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            state = 2; // 2表示销售登记
            sale m = new sale();
            m.Show();
        }

        private void 退货登记ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            state = 3; // 3表示退货登记
            sale m = new sale();
            m.Show();
        }

        private void 库存盘点ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            state = 1; // 1表示库存盘点
            sale m = new sale();
            m.Show();
        }

        private void 登记ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            medicine m = new medicine();
            m.Show();
        }

        private void 入库表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                state = 4;
                sale m = new sale();
                m.Show();
            }
            catch { }
            
        }

        private void 经理信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            info = 1; // 1表示经理信息
            user m = new user();
            m.Show();
        }

        private void 员工信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            info = 2; // 2表示员工信息
            user m = new user();
            m.Show();
        }

        private void 客户信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            info = 3; // 3表示客户信息
            user m = new user();
            m.Show();
        }

        private void 供应商信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            info = 4; // 4表示供应商信息
            user m = new user();
            m.Show();
        }

        static int flag = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            if (flag == 1)
            {
                Formadmin_Load(sender, e);
                return;
            }
            else
            {
                Formadmin_Load1(sender, e);
            }
            
        }

        private void 日统计ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            flag = 1;
            Formadmin_Load(sender, e);
        }

        private void 月统计ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            flag = 0;
            Formadmin_Load1(sender, e);
        }
    }
}
