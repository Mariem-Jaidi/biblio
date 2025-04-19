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
    public partial class book_inside : Form
    {
        public book_inside()
        {
            InitializeComponent();
            

        }

        private void book_inside_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            // Navigate to the next1 form when pictureBox4 is clicked
            next1 nextForm = new next1();
            nextForm.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            _1st_interface_biblio_or_student firstInterfaceForm = new _1st_interface_biblio_or_student();
            firstInterfaceForm.Show();
            this.Hide();
        }
    }
}
