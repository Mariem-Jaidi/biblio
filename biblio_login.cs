using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace biblio
{
    public partial class biblio_login : Form
    {
        public biblio_login()
        {
            InitializeComponent();
        }

        private void biblio_login_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox_biblio_Click(object sender, EventArgs e)
        {
            string email = email_bibliotextbox.Text;
            string password = password_bibliotextbox.Text;

            if (ValidateUser(email, password))
            {
                MessageBox.Show("Login successful!");
            }
            else
            {
                MessageBox.Show("Invalid email or password.");
            }
        }

        private bool ValidateUser(string email, string password)
        {
            string connectionString = "Server=ML0105\\MSSQLSERVER_LAST;Database=bibiothèque;Trusted_Connection=True";
            string query = "SELECT COUNT(1) FROM Users WHERE Email=@Email AND Password=@Password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count == 1;
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            _1st_interface_biblio_or_student form = new _1st_interface_biblio_or_student();
            form.Show();
            this.Hide();
        }
    }
}
