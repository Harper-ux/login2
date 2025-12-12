using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions; // Fix CS0618: Use Microsoft.Data.SqlClient instead of System.Data.SqlClient




namespace login
{
    public partial class Form1 : Form
    {
        // Add these declarations if they do not already exist in the designer file
        private TextBox textBox_username;
        private TextBox textBox_password;

        public Form1()
        {
            InitializeComponent();
            // Initialize the text boxes if not done in the designer
            // textBox_username = new TextBox();
            // textBox_password = new TextBox();
        }

        SqlConnection con = new SqlConnection(@"Data Source=TYLERSPC\SQLEXPRESS;Initial Catalog=userDB;Integrated Security=True;Trust Server Certificate=True");
        private void button_login_Click(object sender, EventArgs e)
        {

            using (var cmd = con.CreateCommand())
            {
                con.Open();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.userDB WHERE Username = @username AND Password = @password";
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = txt_username.Text;
                cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = txt_password.Text;
                int userCount = (int)cmd.ExecuteScalar();
                if (userCount > 0)
                {
                    MessageBox.Show("Login Successful!");
                    MessageBox.Show(Text = "Welcome " + txt_username.Text + "!");
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password.");
                }
                con.Close();
            }
        }



        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        private void button_new_Click(object sender, EventArgs e)
        {
            MenuForm form2 = new MenuForm();
            form2.Show();
        }

        private void button_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
