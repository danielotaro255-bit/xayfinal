using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _4COM3Project1
{
    public partial class MainForm : Form
    {
        private string emp_id, emp_name, status;

        private void toolStripMenuItemLogout_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            this.Hide();
            log.ShowDialog();
            Close();
        }

        public MainForm(string id, string name, string status)
        {
            InitializeComponent();
            this.emp_id = id;
            this.emp_name = name;
            this.status = status;

            statusUsername.Text = "ຜູ້ເຂົ້າໃຊ້: " + this.emp_name;
            statusDate.Text = DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToLongTimeString();

            if (!this.status.Equals("Admin"))
            {
                // Safely hide menu items by name; avoids compile errors if a named field isn't present
                var items = menuStrip1.Items.Cast<ToolStripItem>();
                var data = items.FirstOrDefault(i => i.Name == "toolStripMenuItemData");
                if (data != null) data.Visible = false;
                var order = items.FirstOrDefault(i => i.Name == "toolStripMenuItemOrder");
                if (order != null) order.Visible = false;
                var report = items.FirstOrDefault(i => i.Name == "toolStripMenuItemReport");
                if (report != null) report.Visible = false;
            }
            //ສະແດງໜ້າ Home ກ່ອນ
            Display(new Home());
        }
        //ສ້າງເມັດທອດສະແດງແຕ່ລະໜ້າ
        private void Display(Form frm)
        {
            panel1.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panel1.Controls.Add(frm);
            frm.Show();
        }
    
        private void ເມນດານເທງToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuStrip1.Dock = DockStyle.Top;
            
        }

        private void ເມນດານຊາຍToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuStrip1.Dock = DockStyle.Left;

        }

        private void ເມນດານລມToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuStrip1.Dock = DockStyle.Bottom;

        }

        private void ເມນດານຂວາToolStripMenuItem_Click(object sender, EventArgs e)
        {
        
            menuStrip1.Dock = DockStyle.Right;
        }

        private void toolStripMenuItemHome_Click(object sender, EventArgs e)
        {
            Display(new Home());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ToolStripMenuItemCategory_Click(object sender, EventArgs e)
        {
            //ddddddddddddddddddddddddddddddddd
            Display(new Category());
        }

        private void ToolStripMenuItemProduct_Click(object sender, EventArgs e)
        {
            Display(new Product());
        }

		private void pictureBox1_Click(object sender, EventArgs e)
		{

		}

		private void toolStripMenuItemProfile_Click(object sender, EventArgs e)
        {
            Display(new Profile(this.emp_id));
        }
        private void ToolStripMenuItemBrand_Click(object sender, EventArgs e)
        {
            Display(new Brand());
        }
    }
}
