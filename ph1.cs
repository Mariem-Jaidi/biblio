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
    public partial class ph1 : Form
    {
        public ph1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Navigate to the next2 form when pictureBox2 is clicked
            next2 nextForm = new next2();
            nextForm.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // Navigate to the login_biblio form when pictureBox3 is clicked
           biblio_login loginForm = new biblio_login();
            loginForm.Show();
            this.Hide();
        }
    }
}
