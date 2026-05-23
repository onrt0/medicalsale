using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace medicalsale
{
    public partial class sale2: Form
    {
        public sale2()
        {
            InitializeComponent();
        }

        private void q(object sender, EventArgs e)
        {
            if (name.Text.Trim() == "" ||phone.Text.Trim() == "" || num.Text.Trim() == "")
            {
                MessageBox.Show("禁止为空", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            class1 c = new class1();
            c.connect();
            try
            {
                // 检查库存
                string checkSql = $"SELECT Stock FROM Product WHERE name = '{mname.Text.Trim()}'";
                using (SqlDataReader reader1 = c.read(checkSql))
                {
                    if (!reader1.Read())
                    {
                        MessageBox.Show("未找到该产品", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int stock = int.Parse(reader1[0].ToString());
                    if (stock <= 0)
                    {
                        MessageBox.Show("库存为空，无法出售", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 检查输入的数量是否超过库存
                    int numToSell = int.Parse(num.Text);
                    if (numToSell > stock)
                    {
                        MessageBox.Show($"库存不足，当前库存为{stock}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    //更新顾客表
                    string sql0 = $"select CustomerID from Customer where name='{name.Text.Trim()}' and phone='{phone.Text.Trim()}'";
                    using (SqlDataReader reader2 = c.read(sql0))
                    {
                        if (!reader2.Read())
                        {
                            string sql = "select Max(CustomerID) from Customer";
                            SqlDataReader reader3 = c.read(sql);
                            reader3.Read();
                            int id = (int.Parse(reader3[0].ToString())) + 1;//注册的账号
                            string insertsql = $"insert into customer values('{id}','{name.Text}','{phone.Text}')";
                            c.Execute(insertsql);
                        }
                    }
                        //更新销售表
                    string sql1 = "select Max(purchaseid) from purchase";
                    SqlDataReader reader = c.read(sql1);
                    reader.Read();
                    int pid = (int.Parse(reader[0].ToString())) + 1;//注册的账号
                    DateTime time = dateTimePicker1.Value;
                    string formattedDate = time.ToString("yyyy-MM-dd"); // 将 DateTime 转换为 DATE 格式
                    string addpur = $"select productid,saleprice from product where name='{mname.Text.Trim()}'";
                    reader = c.read(addpur);
                    reader.Read();
                    int productid = int.Parse(reader[0].ToString());
                    int price = int.Parse(reader[1].ToString());
                    string cus = $"select customerid from customer where name='{name.Text.Trim()}' and phone='{phone.Text.Trim()}'";
                    reader = c.read(cus);
                    reader.Read();
                    int customerid = int.Parse(reader[0].ToString());
                    string pur= $"insert into purchase values('{pid}','{productid}','{customerid}','{formattedDate}','{float.Parse(label6.Text)}','{int.Parse(num.Text)}','{textBox1.Text}')";
                    if (c.Execute(pur) > 0)
                    {
                        // 更新库存
                        string updateSql = $"UPDATE Product SET Stock = Stock - {numToSell} WHERE name = '{mname.Text.Trim()}'";
                        c.Execute(updateSql);
                        MessageBox.Show("已售出！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        num.Text= null;
                        mname.Text= null;
                        c.DaoClose();
                        reader.Close();
                    }
                    else
                    {
                        MessageBox.Show("售出异常！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sale2_Load(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void mname_TextChanged(object sender, EventArgs e)
        {
            class1 c = new class1();
            c.connect();
            string sql = $"SELECT saleprice FROM Product WHERE name = '{mname.Text.Trim()}'";
            SqlDataReader reader = c.read(sql);
            if(reader.Read())
            {
                string saleprice = reader[0].ToString();
                label6.Text = saleprice;
                c.DaoClose();
            }
            else
            {
                label6.Text = "0(请确认商品名)";
                c.DaoClose();
            }
            
        }

        private void num_TextChanged(object sender, EventArgs e)
        {
            class1 c = new class1();
            c.connect();
            try
            {
                string sql = $"SELECT saleprice FROM Product WHERE name = '{mname.Text.Trim()}'";
                SqlDataReader reader = c.read(sql);
                if (reader.Read())
                {
                    float saleprice = float.Parse(reader[0].ToString());
                    label10.Text = (saleprice * int.Parse(num.Text.Trim())).ToString();
                    c.DaoClose();
                }
                else
                {
                    label6.Text = "0";
                    c.DaoClose();
                }
            }
            catch
            {

            }
            
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
