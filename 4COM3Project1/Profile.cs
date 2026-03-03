using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4COM3Project1
{
    public partial class Profile : Form
    {
        string emp_id;
        public Profile(string emp_id)
        {
            InitializeComponent();
            this.emp_id = emp_id;
            label1.Text = this.emp_id;
        }

        private void Profile_Load(object sender, EventArgs e)
        {

        }
    }
}
