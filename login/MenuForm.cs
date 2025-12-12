using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace login
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(@"Data Source=TYLERSPC\SQLEXPRESS;Initial Catalog=userDB;Integrated Security=True;Trust Server Certificate=True"))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO dbo.userDB (Username, Password) VALUES (@username, @password)";
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = textBox1.Text;
                cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = textBox2.Text;
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User registered successfully.");
        }
    }
}