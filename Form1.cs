using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

using System.Data.SqlClient;
namespace biblio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }





        private void emailtextbox_Leave(object sender, EventArgs e)
        {
            string email = emailtextbox.Text;
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
            {
                MessageBox.Show("Invalid email format. Please enter a valid email address.");
            }
        }

        private void passwordtextbox_Leave(object sender, EventArgs e)
        {
            string password = passwordtextbox.Text;
            string pattern = @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"; // Minimum 8 characters, at least one letter and one number
            if (!Regex.IsMatch(password, pattern))
            {
                MessageBox.Show("Invalid password format. Password must be at least 8 characters long and contain at least one letter and one number.");
            }
        }

        private void emailtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            string connectionString = "Server=ML0105\\MSSQLSERVER_LAST;Database=bibiothèque;Trusted_Connection=True";
            string email = emailtextbox.Text;
            string password = passwordtextbox.Text;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM coordonnees WHERE email = @Email AND password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());

                if (count == 1)
                {
                    MessageBox.Show("Login successful!");
                    book_inside bookInsideForm = new book_inside();
                    bookInsideForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Error: Invalid email or password.");
                }
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SignUp signUpForm = new SignUp();
            signUpForm.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            book_inside biblioInsideForm = new book_inside();
            biblioInsideForm.Show();
            this.Hide();
        }
    }
}

    