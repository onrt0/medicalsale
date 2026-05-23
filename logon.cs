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
    public partial class logon: Form
    {
        public logon()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textid_TextChanged(object sender, EventArgs e)
        {

        }

        private void textpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void logon_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttoncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonlogon_Click(object sender, EventArgs e)
        {
            if(textidcard.Text==""|| textname.Text == "" || textphone.Text == "" || 
                textpsw.Text == "" || textpswcon.Text == "" )
            {
                MessageBox.Show("禁止为空", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(textpsw.Text.Trim()!= textpswcon.Text.Trim())
            {
                MessageBox.Show("两次密码输入不一致！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //注册获取数据库中账号的最大值然后加1
            class1 class1 = new class1();
            class1.connect();//连接并打开数据库
            if(Formadmin.info==1)
            {
                string sql = "select Max(managerid) from manager";
                SqlDataReader reader = class1.read(sql);
                reader.Read();
                int id = (int.Parse(reader[0].ToString())) + 1;//注册的账号
                string name = textname.Text;
                string idCard = textidcard.Text;
                string tel = textphone.Text;
                string sex = comboBoxsex.Text;
                string pwd = textpsw.Text;
                //进行添加
                sql = $"insert into manager values('{id}','{name}','{tel}','{pwd}','{sex}','{idCard}')";
                if (class1.Execute(sql) > 0)
                {
                    MessageBox.Show($"经理添加成功！您的账号为\n{id}\n请务必记住您的账号密码", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("注册失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                reader.Close();
            }
            else
            {
                string sql = "select Max(EmployeeID) from Employee";
                SqlDataReader reader = class1.read(sql);
                reader.Read();
                int id = (int.Parse(reader[0].ToString())) + 1;//注册的账号
                string name = textname.Text;
                string idCard = textidcard.Text;
                string tel = textphone.Text;
                string sex = comboBoxsex.Text;
                string pwd = textpsw.Text;
                //进行添加
                sql = $"insert into Employee values('{id}','{name}','{tel}','{pwd}','{sex}','{idCard}')";
                if (class1.Execute(sql) > 0)
                {
                    MessageBox.Show($"员工注册成功！您的账号为\n{id}\n请务必记住您的账号密码", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("注册失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                reader.Close();
            }


                class1.DaoClose();
        }
    }
}
