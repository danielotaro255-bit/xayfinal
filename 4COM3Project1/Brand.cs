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
    public partial class Brand : Form
    {

        Connection_db con = new Connection_db();
        SqlCommand command;
        string brand_id;
        public Brand()
        {
            InitializeComponent();
            TableUpdate();
            this.dataGridView1.Columns[1].Visible = false;
        }

        public object GroupBoxpainter { get; private set; }


        void TableUpdate()
        {
            try
            {
                string sql = "SELECT *FROM brand ORDER BY brand_id DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con.connectdb);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = table;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void clearForm()
        {
            brand_id = "";
            textBrand_name.Clear();
            dataGridView1.ClearSelection();
        }
        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            GroupBoxPainter.DrawRoundedGroupBox(
                             groupBox1,
                             e,
                             Color.Blue,     // ສີເສັ້ນ
                             15,            // ຄວາມໂຄ້ງ
                              1              // ຫນາເສັ້ນ
                         );
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            this.dataGridView1.Rows[e.RowIndex].Cells[0].Value = (e.RowIndex + 1).ToString();
        }

        private void Brand_Load(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            this.ActiveControl = null;
        }

        private void dataGridView1_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
            }
        }

        private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                MessageBox.Show(
                    "ເມື່ອທ່ານເລືອກຂໍ້ມູນໃນຕາຕະລາງ ຈະບໍ່ສາມາດກົດປຸ່ມເພີ່ມໄດ້\n" +
                    "ກະລຸນາເລືອກກົດປຸ່ມ ແກ້ໄຂ, ລືບ ຫຼື ຍົກເລີກ ເທົ່ານັ້ນ",
                    "ຜິດພາດ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(textBrand_name.Text))
            {
                MessageBox.Show("ກະລຸນາປ້ອນຂໍ້ມູນໃຫ້ຄົບ", "ຄ່າຫວ່າງ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBrand_name.Focus();
                return;
            }

            try
            {
                con.connectdb.Open();
                string sql = "INSERT INTO brand (brand_name) VALUES(@brand_name)";
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@brand_name", textBrand_name.Text);
                if (command.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show(
                        "ຂໍ້ມູນຖືກບັນທຶກລົງໃນຖານຂໍ້ມູນ ສໍາເລັດ",
                        "ສໍາເລັດ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    con.connectdb.Close();
                    TableUpdate();
                    clearForm();

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            var hit = dataGridView1.HitTest(e.X, e.Y);

            // If user clicked on the column header or outside rows
            if (hit.Type == DataGridViewHitTestType.ColumnHeader ||
                hit.Type == DataGridViewHitTestType.None)
            {
                dataGridView1.ClearSelection();
                return;
            }
            brand_id = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBrand_name.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
        }

        private void buttonEdite_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count == 0)
            {
                MessageBox.Show(
                    "ເລືອກຂໍ້ມູນໃນຕາຕະລາງກ່ອນແກ້ໄຂດ້ວຍ",
                    "ຜິດພາດ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(textBrand_name.Text))
            {
                MessageBox.Show("ກະລຸນາປ້ອນຂໍ້ມູນໃຫ້ຄົບ", "ຄ່າຫວ່າງ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBrand_name.Focus();
                return;
            }
            //ເພີ່ມຂໍ້ມູນລົງຕາຕະລາງ
            try
            {
                con.connectdb.Open();
                string sql = "UPDATE brand SET brand_name = @brand_name WHERE brand_id=@brand_id";
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@brand_name", textBrand_name.Text);
                command.Parameters.AddWithValue("@brand_id", brand_id);
                if (command.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show(
                        "ປັບປຸງຂໍ້ມູນໃນຖານຂໍ້ມູນ ສໍາເລັດ",
                        "ສໍາເລັດ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    con.connectdb.Close();
                    TableUpdate();
                    clearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonDelet_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                MessageBox.Show(
                    "ເລືອກແມະ!!!", "ຜິດພາດ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            DialogResult r = MessageBox.Show(
                "ທ່ານຕ້ອງການລຶບຂໍ້ມູນລາຍການນີ້ແທ້ ຫຼື ບໍ່?",
                "ຢືນຢັນ",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
                );

            if (r == DialogResult.Cancel) //ຖ້າເລືອກ Cancel
            {
                clearForm();
                return;
            }

            try
            {
                con.connectdb.Open();
                string sql = "DELETE FROM brand WHERE brand_id=@brand_id";
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@brand_id", brand_id);
                if (command.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show(
                        "ລົບຂໍ້ມູນໃນຖານຂໍ້ມູນ ສໍາເລັດ",
                        "ສໍາເລັດ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    con.connectdb.Close();
                    TableUpdate();
                    clearForm();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT *FROM brand WHERE brand_name LIKE @search ORDER BY brand_id DESC";
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@search", "%" + textSearch.Text + "%");
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
}
