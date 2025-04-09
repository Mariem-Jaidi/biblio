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
    public partial class next1 : Form
    {
        public next1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Create an instance of the next2 form
            next2 nextForm = new next2();

            // Show the next2 form
            nextForm.Show();

            // Optionally hide the current form
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // Create an instance of the book_inside form
            book_inside bookForm = new book_inside();

            // Show the book_inside form
            bookForm.Show();

            // Optionally hide the current form
            this.Hide();
        }
    }
}
