using _4COM3Project1.connect_database;
using _4COM3Project1.includeClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4COM3Project1
{
    public partial class Login : Form
    {
        Connection_db con = new Connection_db();
        SqlCommand command;

        public Login()
        {
            InitializeComponent();

            //ທົດສອບເຊື່ອມຕໍ່ຖານຂໍ້ມູນ
            try
            {
                con.connectdb.Open();
                //MessageBox.Show("ເຊື່ອມຕໍ່ຖານຂໍ້ມູນສໍາເລັດ");
                con.connectdb.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.ActiveControl = label1;

            textUsername.Text = "ບັນຊີເຂົ້າໃຊ້";
            textUsername.ForeColor = Color.Silver;
            textPassword.Text = "ລະຫັດຜ່ານ";
            textPassword.ForeColor = Color.Silver;

        }

        private void textUsername_Enter(object sender, EventArgs e)
        {
            if (textUsername.Text == "ບັນຊີເຂົ້າໃຊ້")
            {
                textUsername.Clear();
                textUsername.ForeColor = Color.Gold;
            }
        }

        private void textUsername_Leave(object sender, EventArgs e)
        {
            if (textUsername.Text == "")
            {
                textUsername.Text = "ບັນຊີເຂົ້າໃຊ້";
                textUsername.ForeColor = Color.Silver;
            }
        }

        private void textPassword_Enter(object sender, EventArgs e)
        {
            if (textPassword.Text == "ລະຫັດຜ່ານ")
            {
                textPassword.Clear();
                textPassword.ForeColor = Color.Gold;
                textPassword.PasswordChar = '*';
            }
        }

        private void textPassword_Leave(object sender, EventArgs e)
        {
            if (textPassword.Text == "")
            {
                textPassword.Text = "ລະຫັດຜ່ານ";
                textPassword.ForeColor = Color.Silver;
                textPassword.PasswordChar = '\0';
            }
        }

        private void showPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (showPassword.Checked)
            {
                textPassword.PasswordChar = '\0';
            }
            else
            {
                textPassword.PasswordChar = '*';
            }
        }

        private void labelClear_Click(object sender, EventArgs e)
        {
            label1.Focus();
            textUsername.Text = "ບັນຊີເຂົ້າໃຊ້";
            textUsername.ForeColor = Color.Silver;
            textPassword.Text = "ລະຫັດຜ່ານ";
            textPassword.ForeColor = Color.Silver;
            textPassword.PasswordChar = '\0';
        }

        private void textUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textPassword.Focus();
            }
        }

        private void textPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonLogin.PerformClick();
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (textUsername.Text.Equals("ບັນຊີເຂົ້າໃຊ້"))
            {
                MessageBox.Show("ກະລຸນາປ້ອນບັນຊີເຂົ້າໃຊ້ດ້ວຍ", "ຫວ່າງເປົ່າ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textUsername.Focus();
                return;
            }
            else if (textPassword.Text.Equals("ລະຫັດຜ່ານ"))
            {
                MessageBox.Show("ກະລຸນາປ້ອນລະຫັດຜ່ານດ້ວຍ", "ຫວ່າງເປົ່າ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textPassword.Focus();
                return;
            }
            try
            {
                con.connectdb.Open(); //ເປີດການເຊື່ອມຕໍ່ຖານຂໍ້ມູນ

                string sql = "SELECT emp_id, CONCAT(emp_name, ' ', emp_lname), status FROM employee WHERE username=@username AND password=@password";

                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@username", textUsername.Text.Trim());
                command.Parameters.AddWithValue("@password", Encryptor.MD5Hash(textPassword.Text.Trim()));

                SqlDataReader rd = command.ExecuteReader();

                if (rd.Read())
                {
                    //ສ້າງ ອ໊ອບເຈັກຈາກຄລາດ MainForm
                    MainForm mf = new MainForm(rd.GetString(0), rd.GetString(1), rd.GetString(2));
                    this.Hide();
                    mf.ShowDialog();
                    Close();
                }
                else
                {
                    MessageBox.Show("ບັນຊີເຂົ້າໃຊ້ ແລະ ລະຫັດຜ່ານບໍ່ຖືກຕ້ອງ!", "ຜິດພາດ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            finally 
            {
                con.connectdb.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void textUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}