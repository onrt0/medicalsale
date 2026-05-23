using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace medicalsale
{
    internal class class1
    {
        SqlConnection sc;//数据库连接对象
        public SqlConnection connect() {
            //
            string str = @"Data Source=.;Initial Catalog=Medicalsale;Integrated Security=True";
            sc = new SqlConnection(str);
            sc.Open();
            return sc;
        }
        public SqlCommand command(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, connect());
            return cmd;
        }
        
        public int Execute(string sql)
        {
            return command(sql) .ExecuteNonQuery();
        }

        public SqlDataReader read(string sql)
        {
            return command(sql).ExecuteReader();
        }

        public void DaoClose()
        {
            sc.Close();
        }

    }

}
