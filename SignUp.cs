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
using System.Text.RegularExpressions;
namespace biblio
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;
            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;
            label4.Parent = pictureBox1;
            label4.BackColor = Color.Transparent;
            label5.Parent = pictureBox1;
            label5.BackColor = Color.Transparent;
            label6.Parent = pictureBox1;
            label6.BackColor = Color.Transparent;
            label7.Parent = pictureBox1;
            label7.BackColor = Color.Transparent;
            label8.Parent = pictureBox1;
            label8.BackColor = Color.Transparent;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void signupbtn_Click(object sender, EventArgs e)
        {
            Regex regex = new Regex(@"^[a-zA-Z]+$");
            string connectionString = "Server=ML0105\\MSSQLSERVER_LAST;Database=bibiothèque;Trusted_Connection=True";
            string checkQuery = "SELECT COUNT(*) FROM coordonnees WHERE Email = @Email";
            string insertQuery = "INSERT INTO coordonnees (Prenom, Nom, Age, Classe, CIN, Email, Password) VALUES (@Prenom, @Nom, @Age, @Classe, @CIN, @Email, @Password)";

            if (!Regex.IsMatch(emailtextbox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format.");
                return;
            }

            if (!Regex.IsMatch(passwordtextbox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"))
            {
                MessageBox.Show("Password must be at least 8 characters long and contain both letters and numbers.");
                return;
            }

            if (!Regex.IsMatch(cintextbox.Text, @"^\d{8}$"))
            {
                MessageBox.Show("CIN must be an 8-digit number.");
                return;
            }

            if (!Regex.IsMatch(prenomtextbox.Text, @"^[a-zA-Z]+$") || !Regex.IsMatch(nomtextbox.Text, @"^[a-zA-Z]+$"))
            {
                MessageBox.Show("Name and surname must contain only letters.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                checkCommand.Parameters.AddWithValue("@Email", emailtextbox.Text);

                try
                {
                    connection.Open();
                    int userCount = (int)checkCommand.ExecuteScalar();

                    if (userCount > 0)
                    {
                        MessageBox.Show("Email already exists. Please login.");
                    }
                    else
                    {
                        SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                        insertCommand.Parameters.AddWithValue("@Prenom", prenomtextbox.Text);
                        insertCommand.Parameters.AddWithValue("@Nom", nomtextbox.Text);
                        insertCommand.Parameters.AddWithValue("@Age", int.Parse(agetextbox.Text));
                        insertCommand.Parameters.AddWithValue("@Classe", classetextbox.Text);
                        insertCommand.Parameters.AddWithValue("@CIN", cintextbox.Text);
                        insertCommand.Parameters.AddWithValue("@Email", emailtextbox.Text);
                        insertCommand.Parameters.AddWithValue("@Password", passwordtextbox.Text);

                        insertCommand.ExecuteNonQuery();
                        MessageBox.Show("User information added successfully.");
                        book_inside bookInsideForm = new book_inside();
                        bookInsideForm.Show();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
