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
    public partial class cuandsu: Form
    {
        public cuandsu()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            return;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0 || this.textBox2.Text.Length == 0)
            {
                MessageBox.Show("禁止为空", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            class1 class1 = new class1();
            class1.connect(); // 连接并打开数据库
            if (Formadmin.info == 3)
            {
                string sql = "select Max(customerid) from customer";
                SqlDataReader reader = class1.read(sql);
                reader.Read();
                int id = (int.Parse(reader[0].ToString())) + 1; // 注册的账号
                sql = $"insert into customer values({id},'{textBox1.Text}','{textBox2.Text}')";
                if (class1.Execute(sql) > 0)
                {
                    MessageBox.Show($"新顾客添加成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("添加失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                reader.Close();
            }
            else
            {
                string sql = "select Max(supplierid) from supplier";
                SqlDataReader reader = class1.read(sql);
                reader.Read();
                int id = (int.Parse(reader[0].ToString())) + 1; // 注册的账号
                sql = $"insert into supplier values({id},'{textBox1.Text}','{textBox2.Text}')";
                if (class1.Execute(sql) > 0)
                {
                    MessageBox.Show($"新供应商添加成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("添加失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                reader.Close();
            }
            class1.DaoClose(); // 关闭数据库连接
        }
    }
}
