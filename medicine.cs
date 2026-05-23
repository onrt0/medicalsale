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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace medicalsale
{
    public partial class medicine: Form
    {
        public medicine()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(id.Text.Trim() == "" || name.Text.Trim()==""|| supply.Text.Trim() == "" || price.Text.Trim() == ""
                || num.Text.Trim() == "" || saleprice.Text.Trim() == "")
            {
                MessageBox.Show("禁止为空", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            class1 c = new class1();
            c.connect();

            try
            {
                string sql0 = $"select SupplierID from Supplier where Name='{supply.Text.Trim()}'";
                SqlDataReader reader0 = c.read(sql0);
                reader0.Read();
                int sid = (int.Parse(reader0[0].ToString()));//供应商编号

                string sql = "select Max(EntryID) from InventoryEntry";
                SqlDataReader reader = c.read(sql);
                reader.Read();
                int entryid = (int.Parse(reader[0].ToString())) + 1;//进货号

                string sql1 = $"insert into InventoryEntry values('{entryid}','{int.Parse(id.Text)}','{sid}'," +
                    $"'{dateTimePicker1.Value.ToString("yyyy-MM-dd")}','{float.Parse(price.Text)}','{int.Parse(num.Text)}','{text.Text}')";


            // 检查 ProductID 是否已经存在
            string checkSql = $"SELECT COUNT(*) FROM Product WHERE ProductID = {int.Parse(id.Text)}";
            string checksale = $"SELECT saleprice FROM Product WHERE ProductID = {int.Parse(id.Text)}";
            int count = 0;

            using (SqlDataReader reader1 = c.read(checkSql))
            {
                if (reader1.Read())
                {
                    count = int.Parse(reader1[0].ToString());
                }
            }

            if (count > 0)
            {
                // 如果 ProductID 已经存在，更新库存
                using (SqlDataReader reader2 = c.read(checksale))
                {
                    if (reader2.Read())
                    {
                        float yuansale = float.Parse(reader2[0].ToString());
                        // 不等于原售价就更新售价
                        if (float.Parse(price.Text) != yuansale)
                        {
                            if (DialogResult.Yes == MessageBox.Show("药品已存在，是否更改售价？", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                            {
                                string update = $"UPDATE product SET saleprice = {float.Parse(saleprice.Text)} WHERE ProductID = {int.Parse(id.Text)}";
                                c.Execute(update);
                            }
                        }
                    }
                }

                string updateSql = $"UPDATE product SET Stock = Stock + {int.Parse(num.Text)} WHERE ProductID = {int.Parse(id.Text)}";
                if (c.Execute(updateSql) > 0)
                {
                    MessageBox.Show("库存表更新成功", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("库存更新失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // 如果不存在，则执行插入操作
                string sql2 = $"INSERT INTO product VALUES ({int.Parse(id.Text)}, '{name.Text.Trim()}', {sid}, {int.Parse(num.Text)}, '{text.Text.Trim()}', {float.Parse(saleprice.Text)})";
                if (c.Execute(sql2) > 0)
                {
                    MessageBox.Show("库存表添加成功", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("库存表添加失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (c.Execute(sql1) > 0)
                {
                    c.DaoClose();
                    reader.Close();
                    reader0.Close();
                    this.Close();
                }
                else
                {
                    c.DaoClose();
                    reader.Close();
                    reader0.Close();
                    this.Close();
                }
        }
            catch(Exception ex)
            {
                MessageBox.Show($" {ex.Message}\n请检查是否已录入供应商信息", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
}

        private void medicine_Load(object sender, EventArgs e)
        {

        }
    }
}
