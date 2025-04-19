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
    public partial class _1ere_biblio_conncted : Form
    {
        public _1ere_biblio_conncted()
        {
            InitializeComponent();
        }

        private void searchtxtbox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void _1ere_biblio_conncted_Load(object sender, EventArgs e)
        {

            // Load data into the DataGridView
            this._1BI_gestion_de_bibliothéque_2024_2025TableAdapter.Fill(this.bibiothèqueDataSet._1BI_gestion_de_bibliothéque_2024_2025);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {   
            // Ensure the click is on a valid row and not the header
            if (e.RowIndex >= 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Retrieve the 'etat' value from the selected row
                string etat = selectedRow.Cells["etat"].Value?.ToString();

                // Check the value of 'etat'
                if (etat == "disponible")
                {
                    // Open the borrow_book form
                    borrow_book borrowForm = new borrow_book();
                    borrowForm.ShowDialog();
                }
                else if (etat == "non disponible")
                {
                    // Show a message box indicating the book is unavailable
                    MessageBox.Show("Ce livre n'est pas disponible pour emprunter.", "Indisponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void OpenBorrowBookForm()
        {
            string selectedISBN = "123456"; // Replace this with the actual logic to get the ISBN
            borrow_book borrowForm = new borrow_book(selectedISBN);
            borrowForm.ShowDialog(); // Open the borrow_book form
        }
    }
        }
    

