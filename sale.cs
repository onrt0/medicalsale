using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace medicalsale
{
    public partial class sale: Form
    {
        public static string psname;
        public sale()
        {
            InitializeComponent();
            switch (Formadmin.state)
            {
                case 1:
                    salereturn.Visible = false;
                    button1.Visible = false;
                    break;
                case 2:
                    salereturn.Visible = false;
                    break;
                case 3:
                    button1.Visible = false; 
                    break;
                default:
                    salereturn.Visible = false;
                    break;
            }
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            switch (this.Text)
            { case "库存表":
                    loadbook(); break;
              case "销售表":
                    LoadSale(); break;
              case "退货表":
                    loadback(); break;
              default:
                    loadin(); break;
            }
        }
        private void loadbook()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from product";
            SqlDataReader reader = c.read(sql);
            dataGridView1.Columns["Column1"].HeaderText = "药品编号";
            dataGridView1.Columns["Column2"].HeaderText = "药品名";
            dataGridView1.Columns["Column3"].HeaderText = "供应商名";
            dataGridView1.Columns["Column4"].HeaderText = "库存";
            dataGridView1.Columns["Column5"].HeaderText = "单价(元)";
            dataGridView1.Columns["Column6"].HeaderText = "备注";
            dataGridView1.Columns["Column7"].Visible = false; // 隐藏第七列
            while (reader.Read())
            {
                string sql1 = $"select name from supplier where supplierid={int.Parse(reader[2].ToString())}";
                SqlDataReader reader1 = c.read(sql1);
                string name = "未知";
                if (reader1.Read())
                {
                    name = reader1[0].ToString();
                }
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), name,
                    reader[3].ToString(), reader[5].ToString(),reader[4].ToString());
                reader1.Close();
            }
            reader.Close();
            c.DaoClose();

        }
        private void LoadSale()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from purchase";
            SqlDataReader reader = c.read(sql);
            if (!dataGridView1.Columns["Column7"].Visible)
            {
                dataGridView1.Columns["Column7"].Visible = true; // 显示第七列
            }
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "销售单号";
            dataGridView1.Columns["Column2"].HeaderText = "产品名称";
            dataGridView1.Columns["Column3"].HeaderText = "顾客名";
            dataGridView1.Columns["Column4"].HeaderText = "日期";
            dataGridView1.Columns["Column5"].HeaderText = "售卖单价（元）";
            dataGridView1.Columns["Column6"].HeaderText = "数量";
            dataGridView1.Columns["Column7"].HeaderText = "备注";
            while (reader.Read())
            {
                string sql1 = $"select name from product where productid={int.Parse(reader[1].ToString())}";
                SqlDataReader reader1 = c.read(sql1);
                string ProductName= "未知";
                if(reader1.Read())
                {
                    ProductName = reader1[0].ToString();
                }
                string sql2 = $"select name from customer where customerid={int.Parse(reader[2].ToString())}";
                SqlDataReader reader2 = c.read(sql2);
                string CustomerName = "未知";
                if (reader2.Read())
                {
                    CustomerName = reader2[0].ToString();
                }
                dataGridView1.Rows.Add(reader[0].ToString(), ProductName, CustomerName,
                    reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());

                reader2.Close();

                reader1.Close();
            }
            reader.Close();
            c.DaoClose();
        }
        private void loadback()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from salereturn";
            SqlDataReader reader = c.read(sql);
            if (!dataGridView1.Columns["Column7"].Visible)
            {
                dataGridView1.Columns["Column7"].Visible = true; // 显示第七列
            }
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "退货单号";
            dataGridView1.Columns["Column2"].HeaderText = "产品名称";
            dataGridView1.Columns["Column3"].HeaderText = "顾客名";
            dataGridView1.Columns["Column4"].HeaderText = "日期";
            dataGridView1.Columns["Column5"].HeaderText = "售卖单价（元）";
            dataGridView1.Columns["Column6"].HeaderText = "数量";
            dataGridView1.Columns["Column7"].HeaderText = "备注";
            while (reader.Read())
            {
                string sql1 = $"select name from product where productid={int.Parse(reader[1].ToString())}";
                SqlDataReader reader1 = c.read(sql1);
                string ProductName = "未知";
                if (reader1.Read())
                {
                    ProductName = reader1[0].ToString();
                }
                string sql2 = $"select name from customer where customerid={int.Parse(reader[2].ToString())}";
                SqlDataReader reader2 = c.read(sql2);
                string CustomerName = "未知";
                if (reader2.Read())
                {
                    CustomerName = reader2[0].ToString();
                }
                dataGridView1.Rows.Add(reader[0].ToString(), ProductName, CustomerName,
                    reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
                reader2.Close();

                reader1.Close();
            }
            reader.Close();
            c.DaoClose();
        }
        private void loadin()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from InventoryEntry";
            SqlDataReader reader = c.read(sql);
            if (!dataGridView1.Columns["Column7"].Visible)
            {
                dataGridView1.Columns["Column7"].Visible = true; // 显示第七列
            }
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "进货单号";
            dataGridView1.Columns["Column2"].HeaderText = "产品名称";
            dataGridView1.Columns["Column3"].HeaderText = "供应商名称";
            dataGridView1.Columns["Column4"].HeaderText = "日期";
            dataGridView1.Columns["Column5"].HeaderText = "进价单价（元）";
            dataGridView1.Columns["Column6"].HeaderText = "数量";
            dataGridView1.Columns["Column7"].HeaderText = "备注";
            while (reader.Read())
            {
                string sql1 = $"select name from product where productid={int.Parse(reader[1].ToString())}";
                SqlDataReader reader1 = c.read(sql1);
                string ProductName = "未知";
                if (reader1.Read())
                {
                    ProductName = reader1[0].ToString();
                }
                string sql2 = $"select name from supplier where supplierid={int.Parse(reader[2].ToString())}";
                SqlDataReader reader2 = c.read(sql2);
                string suppliername = "未知";
                if (reader2.Read())
                {
                    suppliername = reader2[0].ToString();
                }
                dataGridView1.Rows.Add(reader[0].ToString(), ProductName, suppliername,
                    reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
                reader2.Close();

                reader1.Close();
            }
            reader.Close();
            c.DaoClose();
        }

        private void sale_Load(object sender, EventArgs e)
        {
            if (Formadmin.state == 1)
            {
                this.Text = "库存表";
                loadbook();
            }
            else if (Formadmin.state == 2)
            {
                this.Text = "销售表";
                LoadSale();
            }
            else if (Formadmin.state == 3)
            {
                this.Text = "退货表";
                loadback();
            }
            else
            {
                this.Text = "进货表";
                loadin();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lblid.Text == "NULL")
            {
                MessageBox.Show("未选中药品!","消息",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
                //获取到药品的编号
            class1 c = new class1(); 
            c.connect();
            switch (this.Text)
            {
                case "库存表":
                    //如果是库存表，则获取药品的简介
                    button2.Text = "查看简介";
                    string sql = $"select Remarks from product where productid = '{lblid.Text}'";
                    SqlDataReader reader = c.read(sql);
                    reader.Read();
                    string introduce = reader[0].ToString();
                    //通过对话框显示出药品的简介
                    MessageBox.Show(introduce, $"备注", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    reader.Close();
                    break;
                case "销售表":
                    //如果是销售表，则获取药品备注
                    string sql1 = $"select Remarks from purchase where purchaseid = '{lblid.Text}'";
                    SqlDataReader reader1 = c.read(sql1);
                    reader1.Read();
                    string introduce1 = reader1[0].ToString();
                    //通过对话框显示出药品的简介
                    MessageBox.Show(introduce1, $"备注", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    reader1.Close();
                    break;
                case "退货表":
                    //如果是退货表，则获取退货理由
                    button2.Text = "查看退货理由";
                    string sql2 = $"select reason from salereturn where ReturnID = '{lblid.Text}'";
                    SqlDataReader reader2 = c.read(sql2);
                    reader2.Read();
                    string introduce2 = reader2[0].ToString();
                    //通过对话框显示出药品的简介
                    MessageBox.Show(introduce2, $"退货理由", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    reader2.Close();
                    break;
                default:
                    //如果是进货表，则获取药品的简介button2.Text = "查看备注";
                    string sql3 = $"select remarks from InventoryEntry where entryid = '{lblid.Text}'";
                    SqlDataReader reader3 = c.read(sql3);
                    reader3.Read();
                    string introduce3 = reader3[0].ToString();
                    //通过对话框显示出药品的简介
                    MessageBox.Show(introduce3, $"备注", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    reader3.Close();
                    break;
            }
            c.DaoClose();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                // 点击了列头或行头，不处理
                return;
            }
            string id, name;
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                 id= "NULL";
                 name = "NULL";
            }
            else
            {
                 id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                 name = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            }
               
            lblid.Text = id;
            lblname.Text = name;
           
            DataGridViewCell cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (cell.Value == null)
            {
                return;
            }
            psname = cell.Value.ToString();
        }

        private void search_Click(object sender, EventArgs e)
        {
            string key = textBox1.Text.Trim();
            class1 c = new class1();
            c.connect();
            if(this.Text== "库存表")
            {
                string sql1 = $"select supplierid,name from supplier where name like '%{key}%'";
                SqlDataReader reader1 = c.read(sql1);
                int supplierid = 0;
                string suppliername = "未知";
                if (reader1.Read())
                {
                    supplierid = int.Parse(reader1[0].ToString());
                    suppliername = reader1[1].ToString();
                }
                string sql = $"select * from product where name like '%{key}%'or productid like '%{key}%'or supplierid={supplierid}";
                SqlDataReader reader = c.read(sql);
                dataGridView1.Rows.Clear();
                while (reader.Read())
                {
                        string sql0 = $"select name from supplier where supplierid={int.Parse(reader[2].ToString())}";
                        SqlDataReader reader0 = c.read(sql0);
                        if (reader0.Read())
                        {
                            suppliername = reader0[0].ToString();
                        }
                    dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), suppliername, reader[3].ToString(),
                    reader[4].ToString());
                }
                reader.Close();
            }
            else if (this.Text == "销售表")
            {
                string sql1 = $"select productid,name from product where name like '%{key}%'";
                SqlDataReader reader1 = c.read(sql1);
                int Productid = 0;
                string pn = "未知";
                if (reader1.Read())
                {
                    Productid = int.Parse(reader1[0].ToString());
                    pn = reader1[1].ToString();
                }
                string sql2 = $"select customerid,name from customer where name like '%{key}%'";
                SqlDataReader reader2 = c.read(sql2);
                int customerid = 0;
                string cn="未知";
                if (reader2.Read())
                {
                    customerid = int.Parse(reader2[0].ToString());
                    cn = reader2[1].ToString();
                }
                string sql = $"select * from purchase where productid={Productid} or customerid={customerid} ";
                SqlDataReader reader = c.read(sql);
                dataGridView1.Rows.Clear();
                while (reader.Read())
                {
                    string sql0 = $"select name from product where productid={int.Parse(reader[1].ToString())}";
                    SqlDataReader reader0 = c.read(sql0);
                    if (reader0.Read())
                    {
                        pn = reader0[0].ToString();
                    }
                    sql0 = $"select name from customer where customerid={int.Parse(reader[2].ToString())}";
                    reader0 = c.read(sql0);
                    if (reader0.Read())
                    {
                        cn = reader0[0].ToString();
                    }
                    dataGridView1.Rows.Add(reader[0].ToString(), pn, cn, reader[3].ToString(),
                        reader[4].ToString());
                }
                reader.Close();
                reader1.Close();
                reader2.Close();
            }
            else if (this.Text == "进货表")
            {
                string sql1 = $"select productid,name from product where name like '%{key}%'";
                SqlDataReader reader1 = c.read(sql1);
                int Productid = 0;
                string pn = "未知";
                if (reader1.Read())
                {
                    Productid = int.Parse(reader1[0].ToString());
                    pn = reader1[1].ToString();
                }
                string sql2 = $"select supplierid,name from supplier where name like '%{key}%'";
                SqlDataReader reader2 = c.read(sql2);
                int supplierid = 0;
                string sn = "未知";
                if (reader2.Read())
                {
                    supplierid = int.Parse(reader2[0].ToString());
                    sn = reader2[1].ToString();
                }
                string sql = $"select * from InventoryEntry where productid={Productid} or supplierid={supplierid} ";
                SqlDataReader reader = c.read(sql);
                dataGridView1.Rows.Clear();
                while (reader.Read())
                {
                    string sql0 = $"select name from product where productid={int.Parse(reader[1].ToString())}";
                    SqlDataReader reader0 = c.read(sql0);
                    if (reader0.Read())
                    {
                        pn = reader0[0].ToString();
                    }
                    sql0 = $"select name from supplier where supplierid={int.Parse(reader[2].ToString())}";
                    reader0 = c.read(sql0);
                    if (reader0.Read())
                    {
                        sn = reader0[0].ToString();
                    }
                    dataGridView1.Rows.Add(reader[0].ToString(), pn, sn, reader[3].ToString(),
                        reader[4].ToString());
                }
                reader.Close();
                reader1.Close();
                reader2.Close();
            }
            else
            {
                string sql1 = $"select productid,name from product where name like '%{key}%'";
                SqlDataReader reader1 = c.read(sql1);
                int Productid = 0;
                string pn = "未知";
                if (reader1.Read())
                {
                    Productid = int.Parse(reader1[0].ToString());
                    pn = reader1[1].ToString();
                }
                string sql2 = $"select customerid,name from customer where name like '%{key}%'";
                SqlDataReader reader2 = c.read(sql2);
                int customerid = 0;
                string cn = "未知";
                if (reader2.Read())
                {
                    customerid = int.Parse(reader2[0].ToString());
                    cn = reader2[1].ToString();
                }
                string sql = $"select * from salereturn where productid={Productid} or customerid={customerid} ";
                SqlDataReader reader = c.read(sql);
                dataGridView1.Rows.Clear();
                while (reader.Read())
                {
                    string sql0 = $"select name from product where productid={int.Parse(reader[1].ToString())}";
                    SqlDataReader reader0 = c.read(sql0);
                    if (reader0.Read())
                    {
                        pn = reader0[0].ToString();
                    }
                    sql0 = $"select name from customer where customerid={int.Parse(reader[2].ToString())}";
                    reader0 = c.read(sql0);
                    if (reader0.Read())
                    {
                        cn = reader0[0].ToString();
                    }
                    dataGridView1.Rows.Add(reader[0].ToString(), pn, cn, reader[3].ToString(),
                        reader[4].ToString());
                }
                reader.Close();
                reader1.Close();
                reader2.Close();
            }
            c.DaoClose();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lblid.Text == "NULL")
            {
                MessageBox.Show("未选中药品", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(DialogResult.No == MessageBox.Show("确认删除? ", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
            }
            else
            {
                class1 c = new class1();
                c.connect();
                string sql = $"delete product where productid = '{int.Parse(lblid.Text)}'";
                if (c.Execute(sql) > 0)
                {
                    lblid.Text = "NULL";
                    lblname.Text = "NULL"; loadbook();
                    c.DaoClose();
                    dataGridView1.Rows.Clear();
                    loadbook();
                    MessageBox.Show("已下架药品", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("药品下架失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    c.DaoClose();
                }
            }
                
        }

        private void button1_Click(object sender, EventArgs e)
        {
              sale2 sale = new sale2();
              sale.Show();
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void salereturn_Click(object sender, EventArgs e)
        {
            salereturn s=new salereturn();
            s.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Text = "库存表";
            salereturn.Visible = false;
            button1.Visible = false;
            dataGridView1.Rows.Clear();
            loadbook();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Text = "销售表";
            dataGridView1.Rows.Clear();
            salereturn.Visible = false;
            button1.Visible = true;
            LoadSale();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Text = "进货表";
            dataGridView1.Rows.Clear();
            salereturn.Visible = false;
            button1.Visible = false;
            loadin();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Text = "退货表";
            dataGridView1.Rows.Clear();
            salereturn.Visible = true;
            button1.Visible = false;
            loadback();
        }
    }
}
