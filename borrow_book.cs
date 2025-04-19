using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace biblio
{
    public partial class borrow_book : Form
    {
        private string ISBN_A; // Store the ISBN_A passed from the previou

        public borrow_book()
        {
        }

        public borrow_book(string isbn)
        {
            InitializeComponent();
            ISBN_A = isbn; // Save the ISBN_A for later use
        }

        private void borrowbtn_Click(object sender, EventArgs e)
        {
            // Validate that the required fields are not empty
            if (string.IsNullOrWhiteSpace(prenomtxt.Text) ||
                string.IsNullOrWhiteSpace(nomtxt.Text) ||
                string.IsNullOrWhiteSpace(CINtxt.Text))
            {
                MessageBox.Show("Please fill in all the required fields (First Name, Last Name, and CIN).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate the selected date
            DateTime selectedDate = dateretour.Value; // Assuming borrowDatePicker is the DateTimePicker control
            DateTime maxAllowedDate = DateTime.Now.AddDays(21);

            if (selectedDate > maxAllowedDate)
            {
                MessageBox.Show("The selected date should not exceed 21 days from today.", "Date Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update the database to mark the book as borrowed
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection("Data Source=ML0105\\MSSQLSERVER_LAST;Initial Catalog=bibiothèque;Integrated Security=True;Trust Server Certificate=True"))
                {
                    connection.Open();
                    string query = "UPDATE Books SET etat = 'non disponible' WHERE ISBN_A = @ISBN_A"; // Assuming you have a BookID to identify the book
                    using (var command = new System.Data.SqlClient.SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ISBN_A", ISBN_A); // Replace selectedBookID with the actual variable holding the book ID
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("You have successfully borrowed the book.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to update the book status. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
