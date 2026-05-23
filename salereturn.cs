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

namespace medicalsale
{
    public partial class salereturn: Form
    {
        public salereturn()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (name.Text.Trim() == "" || phone.Text.Trim() == "" || num.Text.Trim() == "")
            {
                MessageBox.Show("禁止为空", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            class1 c = new class1();
            c.connect();
            try
            {
                string id0 = $"SELECT productid FROM product WHERE name = '{mname.Text.Trim()}'";
                SqlDataReader reader0 = c.read(id0);
                if (reader0.Read())
                {
                    int id2 = int.Parse(reader0[0].ToString());
                    string checkSql = $"SELECT SUM(Quantity) FROM purchase WHERE productid={id2} AND customerid=(SELECT customerid FROM customer WHERE name='{name.Text.Trim()}' AND phone='{phone.Text.Trim()}')";

                    using (SqlDataReader reader1 = c.read(checkSql))
                    {
                        if (!reader1.Read())
                        {
                            MessageBox.Show("未找到该产品\n请确定是否购买或药品名是否正确", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        int totalPurchased = int.Parse(reader1[0].ToString());
                        string checkReturnSql = $"SELECT SUM(Quantity) FROM salereturn WHERE productid={id2} AND customerid=(SELECT customerid FROM customer WHERE name='{name.Text.Trim()}' AND phone='{phone.Text.Trim()}')";
                        using (SqlDataReader reader2 = c.read(checkReturnSql))
                        {
                            if (!reader2.Read())
                            {
                                MessageBox.Show("该顾客似乎未购买该商品\n请重新确认顾客信息", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            int totalReturned = int.Parse(reader2[0].ToString());
                            int numToSell = int.Parse(num.Text);
                            if (numToSell > totalPurchased - totalReturned)
                            {
                                MessageBox.Show("该顾客之前并未购入此数目商品！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            //更新退货表
                            string sql1 = "SELECT MAX(returnid) FROM salereturn";
                            SqlDataReader reader = c.read(sql1);
                            reader.Read();
                            int pid = (int.Parse(reader[0].ToString())) + 1;//注册的账号
                            DateTime time = dateTimePicker1.Value;
                            string formattedDate = time.ToString("yyyy-MM-dd"); // 将 DateTime 转换为 DATE 格式
                            string addpur = $"SELECT productid,saleprice FROM product WHERE name='{mname.Text.Trim()}'";
                            reader = c.read(addpur);
                            reader.Read();
                            int productid = int.Parse(reader[0].ToString());
                            int price = int.Parse(reader[1].ToString());
                            string cus = $"SELECT customerid FROM customer WHERE name='{name.Text.Trim()}' AND phone='{phone.Text.Trim()}'";
                            reader = c.read(cus);
                            if (!reader.Read())
                            {
                                MessageBox.Show("该顾客似乎未购买该商品\n请重新确认顾客信息", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            int customerid = int.Parse(reader[0].ToString());
                            string pur = $"INSERT INTO salereturn VALUES('{pid}','{productid}','{customerid}','{formattedDate}','{float.Parse(label6.Text)}','{int.Parse(num.Text)}','{textBox1.Text}')";
                            if (c.Execute(pur) > 0)
                            {
                                // 更新库存
                                string updateSql = $"UPDATE Product SET Stock = Stock + {numToSell} WHERE name = '{mname.Text.Trim()}'";
                                c.Execute(updateSql);
                                MessageBox.Show("退货信息已保存！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);//库存表还没更新
                                num.Text = null;
                                mname.Text = null;
                                c.DaoClose();
                                reader.Close();
                            }
                            else
                            {
                                MessageBox.Show("退货异常！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("退货药品信息有误\n请重新确认所购买药品名后输入", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mname_TextChanged(object sender, EventArgs e)
        {
            class1 c = new class1();
            c.connect();
            string sql = $"SELECT saleprice FROM Product WHERE name = '{mname.Text.Trim()}'";
            SqlDataReader reader = c.read(sql);
            if (reader.Read())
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            return;
        }
    }
}
