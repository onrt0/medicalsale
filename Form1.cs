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
    public partial class Form1: Form
    {
        public static int logman;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public static int id;
        public static string name;
        private void button1_Click(object sender, EventArgs e)
        {
            if(rbuser.Checked != true&& rbadmin.Checked != true)
            {
                MessageBox.Show("请选择登录角色！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (rbuser.Checked==true)//员工登录
            {
                logman = 1; // 1表示员工登录
                try
                {
                    int id = int.Parse(textid.Text);
                    string psw = textpassword.Text;
                    class1 dao = new class1();
                    dao.connect();
                    string sql = $"select * from Employee where EmployeeID ='{id}' and psw = '{psw}'";
                    SqlDataReader reader = dao.read(sql);
                    if (reader.Read() == true)
                    {    //表里面有该用户的消息
                        Form1.id = id;
                        sql = $"select Name from Employee where EmployeeID = {id}";
                        reader = dao.read(sql);
                        reader.Read();
                        Form1.name = reader[0].ToString();
                        reader.Close();
                        dao.DaoClose();
                        Formadmin form = new Formadmin();
                        this.Hide();
                        form.ShowDialog();
                        this.Show();
                        textpassword.Text = null;
                    }
                    else
                    {
                        MessageBox.Show("密码或账号输入错误或为空！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        reader.Close();
                        dao.DaoClose();
                        return;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("密码或账号输入错误或为空！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if(rbadmin.Checked==true)//经理登陆
            {
                logman = 2; // 2表示经理登录
                try
                {
                    int id = int.Parse(textid.Text);
                    string psw = textpassword.Text;
                    class1 dao = new class1();
                    dao.connect();
                    string sql = $"select * from Manager where ManagerID ='{id}' and psw = '{psw}'";
                    SqlDataReader reader = dao.read(sql);
                    if (reader.Read() == true)
                    {    //表里面有该用户的消息
                        Form1.id = id;
                        sql = $"select Name from Manager where ManagerID = {id}";
                        reader = dao.read(sql);
                        reader.Read();
                        Form1.name = reader[0].ToString();
                        reader.Close();
                        dao.DaoClose();
                        Formadmin form = new Formadmin();
                        this.Hide();
                        form.ShowDialog();
                        this.Show();
                        textpassword.Text = null;
                    }
                    else
                    {
                        MessageBox.Show("密码或账号输入错误或为空！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        reader.Close();
                        dao.DaoClose();
                        return;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("密码或账号输入错误或为空！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        private void logon_Click(object sender, EventArgs e)
        {
            logon form = new logon();
            form.ShowDialog();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
