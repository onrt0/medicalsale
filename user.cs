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
    
    public partial class user: Form
    {
        public user()
        {
            InitializeComponent();
            if (Form1.logman == 1)
            {
                this.label2.Text = "员工";
            }
            else
            {
                this.label2.Text = "经理";
            }
            this.label3.Text = Form1.name;
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(12, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "当前登录：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(116, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "label2";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dataGridView1.Location = new System.Drawing.Point(16, 68);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1250, 570);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Column1";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Column2";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Column3";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Column4";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Column5";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Column6";
            this.Column6.MinimumWidth = 8;
            this.Column6.Name = "Column6";
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Column7";
            this.Column7.MinimumWidth = 8;
            this.Column7.Name = "Column7";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.Location = new System.Drawing.Point(87, 661);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 47);
            this.button1.TabIndex = 4;
            this.button1.Text = "新增";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button2.Location = new System.Drawing.Point(302, 661);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(149, 47);
            this.button2.TabIndex = 5;
            this.button2.Text = "删除";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox1.Location = new System.Drawing.Point(748, 669);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(502, 35);
            this.textBox1.TabIndex = 6;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button3.Location = new System.Drawing.Point(572, 661);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(149, 47);
            this.button3.TabIndex = 7;
            this.button3.Text = "查询";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(222, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 21);
            this.label3.TabIndex = 8;
            this.label3.Text = "label3";
            // 
            // user
            // 
            this.ClientSize = new System.Drawing.Size(1286, 740);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "user";
            this.Text = "info";
            this.Load += new System.EventHandler(this.user_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void loadmanage()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from manager";
            SqlDataReader reader = c.read(sql);
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "经理号";
            dataGridView1.Columns["Column2"].HeaderText = "名字";
            dataGridView1.Columns["Column3"].HeaderText = "电话";
            dataGridView1.Columns["Column4"].HeaderText = "性别";
            dataGridView1.Columns["Column5"].HeaderText = "身份证";
            dataGridView1.Columns["Column6"].Visible = false;
            dataGridView1.Columns["Column7"].Visible = false;
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(),
                    reader[4].ToString(), reader[5].ToString());
            }
            reader.Close();
            c.DaoClose();
        }

        private void Loademp()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from employee";
            SqlDataReader reader = c.read(sql);
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "员工号";
            dataGridView1.Columns["Column2"].HeaderText = "名字";
            dataGridView1.Columns["Column3"].HeaderText = "电话";
            dataGridView1.Columns["Column4"].HeaderText = "性别";
            dataGridView1.Columns["Column5"].HeaderText = "身份证";
            dataGridView1.Columns["Column6"].Visible = false;
            dataGridView1.Columns["Column7"].Visible = false;
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(),
                    reader[4].ToString(), reader[5].ToString());
            }
            reader.Close();
            c.DaoClose();
        }

        private void loadguest()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from customer";
            SqlDataReader reader = c.read(sql);
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "客户号";
            dataGridView1.Columns["Column2"].HeaderText = "名字";
            dataGridView1.Columns["Column3"].HeaderText = "电话";
            dataGridView1.Columns["Column4"].Visible = false;
            dataGridView1.Columns["Column5"].Visible = false;
            dataGridView1.Columns["Column6"].Visible = false;
            dataGridView1.Columns["Column7"].Visible = false;
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString());
            }
            reader.Close();
            c.DaoClose();
        }

        private void loadsupply()
        {
            class1 c = new class1();
            c.connect();
            string sql = "select * from supplier";
            SqlDataReader reader = c.read(sql);
            // 动态设置列名
            dataGridView1.Columns["Column1"].HeaderText = "供应商号";
            dataGridView1.Columns["Column2"].HeaderText = "名字";
            dataGridView1.Columns["Column3"].HeaderText = "电话";
            dataGridView1.Columns["Column4"].Visible = false;
            dataGridView1.Columns["Column5"].Visible = false;
            dataGridView1.Columns["Column6"].Visible = false;
            dataGridView1.Columns["Column7"].Visible = false;
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString());
            }
            reader.Close();
            c.DaoClose();
        }
        private void user_Load(object sender, EventArgs e)
        {
            if (Formadmin.info == 1)
            {
                this.Text = "经理表";
                loadmanage();
            }
            else if (Formadmin.info == 2)
            {
                this.Text = "员工表";
                switch (Form1.logman)
                {
                    case 1:
                        button1.Visible = false;
                        button2.Visible = false;
                        break;
                    default:
                        break;
                }
                Loademp();
            }
            else if (Formadmin.info == 3)
            {
                this.Text = "客户表";
                loadguest();
            }
            else
            {
                this.Text = "供应商表";
                loadsupply();
            }
        }

        public static string id = "NULL";
        public static string name = "NULL";
        private void button1_Click(object sender, EventArgs e)
        {
            if(Formadmin.info==1)
            {
                logon logon = new logon();
                logon.ShowDialog();
                dataGridView1.Rows.Clear();
                loadmanage();
            }
            else if(Formadmin.info == 2)
            {
                logon logon = new logon();
                logon.ShowDialog();
                dataGridView1.Rows.Clear();
                Loademp();
            }
            else if (Formadmin.info == 3)
            {
                cuandsu cuandsu = new cuandsu();
                cuandsu.ShowDialog();
                dataGridView1.Rows.Clear();
                loadguest();
            }
            else
            {
                cuandsu cuandsu = new cuandsu();
                cuandsu.ShowDialog();
                dataGridView1.Rows.Clear();
                loadsupply();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                // 点击了列头或行头，不处理
                return;
            }
            
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                id = "NULL";
                name = "NULL";
            }
            else
            {
                name = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            }
            DataGridViewCell cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (cell.Value == null)
            {
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string key = textBox1.Text.Trim();
            class1 c = new class1();
            c.connect();
            switch(Formadmin.info)
            {
                case 1:
                    string sql = $"select * from manager where name like '%{key}%'or phone like '%{key}%'or idcard like '%{key}%'";
                    SqlDataReader reader = c.read(sql);
                    dataGridView1.Rows.Clear();
                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(),
                        reader[4].ToString(), reader[5].ToString());
                    }
                    reader.Close();
                    break;
                case 2:
                    string sql1 = $"select * from employee where name like '%{key}%'or phone like '%{key}%'or idcard like '%{key}%'";
                    SqlDataReader reader1 = c.read(sql1);
                    dataGridView1.Rows.Clear();
                    while (reader1.Read())
                    {
                        dataGridView1.Rows.Add(reader1[0].ToString(), reader1[1].ToString(), reader1[2].ToString(),
                        reader1[4].ToString(), reader1[5].ToString());
                    }
                    reader1.Close();
                    break;
                case 3:
                    string sql2 = $"select * from customer where name like '%{key}%'or phone like '%{key}%'";
                    SqlDataReader reader2 = c.read(sql2);
                    dataGridView1.Rows.Clear();
                    while (reader2.Read())
                    {
                        dataGridView1.Rows.Add(reader2[0].ToString(), reader2[1].ToString(), reader2[2].ToString());
                    }
                    reader2.Close();
                    break;
                case 4:
                    string sql3 = $"select * from supplier where name like '%{key}%'or phone like '%{key}%'";
                    SqlDataReader reader3 = c.read(sql3);
                    dataGridView1.Rows.Clear();
                    while (reader3.Read())
                    {
                        dataGridView1.Rows.Add(reader3[0].ToString(), reader3[1].ToString(), reader3[2].ToString());
                    }
                    reader3.Close();
                    break;
            }
            c.DaoClose();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (name == "NULL")
            {
                MessageBox.Show("未选中信息", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (DialogResult.No == MessageBox.Show("确认删除? ", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
            }
            else
            {
                class1 c = new class1();
                c.connect();
                if(Formadmin.info == 1)
                {
                    if (id == "90001")
                    {
                        MessageBox.Show("初始经理不可删除！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string sql = $"delete manager where managerid = '{id}'";
                    if (c.Execute(sql) > 0)
                    {
                        c.DaoClose();
                        dataGridView1.Rows.Clear();
                        loadmanage();
                        MessageBox.Show("已删除经理", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("删除失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        c.DaoClose();
                    }
                }
                else if (Formadmin.info == 2)
                {
                    if(id=="10000")
                    {
                        MessageBox.Show("初始员工不可删除！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string sql = $"delete employee where employeeid = '{id}'";
                    if (c.Execute(sql) > 0)
                    {
                        c.DaoClose();
                        dataGridView1.Rows.Clear();
                        Loademp();
                        MessageBox.Show("已删除员工", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("删除失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        c.DaoClose();
                    }
                }
                else if (Formadmin.info == 3)
                {
                    try {
                        string sql = $"delete customer where customerid = '{id}'";
                        if (c.Execute(sql) > 0)
                        {
                            c.DaoClose();
                            dataGridView1.Rows.Clear();
                            loadguest();
                            MessageBox.Show("已删除客户", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("删除失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            c.DaoClose();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("删除失败，请先删除该客户的相关订单", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        c.DaoClose();
                        return;
                    }
                    
                }
                else
                {
                    try {
                        string sql = $"delete supplier where supplierid = '{id}'";
                        if (c.Execute(sql) > 0)
                        {
                            c.DaoClose();
                            dataGridView1.Rows.Clear();
                            loadsupply();
                            MessageBox.Show("已删除供应商", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("删除失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            c.DaoClose();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("删除失败，请先删除该供应商的相关订单", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        c.DaoClose();
                        return;
                    }
                    
                }
            }
        }
    }
}
