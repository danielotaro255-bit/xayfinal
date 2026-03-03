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
    public partial class Product : Form
    {
        Connection_db con = new Connection_db();
        SqlCommand command;
        BrandItem brand = new BrandItem();
        CategoryItem category = new CategoryItem();
        public Product()
        {
            InitializeComponent();
            ListBrand();
            ListCategory();
            TableUpdate();
        }

        //ກວດສອບຄ່າໃນຟອມ
        private bool CheckInput()
        {
            return string.IsNullOrWhiteSpace(textPro_id.Text)
                || string.IsNullOrWhiteSpace(textPro_name.Text)
                || string.IsNullOrWhiteSpace(textUnit.Text)
                || string.IsNullOrWhiteSpace(textQty.Text)
                || string.IsNullOrWhiteSpace(textQtyMin.Text)
                || string.IsNullOrWhiteSpace(textCost_price.Text)
                || string.IsNullOrWhiteSpace(textRetail_price.Text)
                || comboBrand.SelectedIndex == 0
                || comboCategory.SelectedIndex == 0;
        }

        //ສ້າງເມັດທອດລືບຄ່າຂໍ້ມູນໃນຟອມ
        private void ClearForm()
        {
            textPro_id.Clear();
            textPro_name.Clear();
            textUnit.Clear();
            textQty.Clear();
            textQtyMin.Clear();
            textCost_price.Clear();
            textRetail_price.Clear();
            comboBrand.SelectedIndex = 0;
            comboCategory.SelectedIndex = 0;
            comboStatus.SelectedIndex = 0;

            textPro_id.Enabled = true; //ໃຫ້ອງລະຫັດໃຊ້ງານໄດ້
            dataGridView1.ClearSelection();
        }

        private void Category()
        {
            throw new NotImplementedException();
        }
        void TableUpdate()
        {
            try
            {
                string sql = @"SELECT
                                barcode,
                                product_name,
                                unit,
                                quantity,
                                quantity_min,
                                cost_price,
                                retail_price,
                                brand_name,
                                category_name,
                                status
                            FROM product p
                            JOIN brand b ON p.brand_id = b.brand_id
                            JOIN category c ON p.category_id = c.category_id";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con.connectdb);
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

        private void ListBrand()
        {
            comboBrand.Items.Clear();
            comboBrand.Items.Add("ໃຫ້ເລືອກຍີ່ຫໍ້");
            foreach (string name in brand.GetName())
            {
                comboBrand.Items.Add(name);
            }
            comboBrand.SelectedIndex = 0;
        }
        private void ListCategory()
        {
            comboCategory.Items.Clear();
            comboCategory.Items.Add("ໃຫ້ເລືອກປະເພດ");
            foreach (string name in category.GetName())
            {
                comboCategory.Items.Add(name);
            }
            comboCategory.SelectedIndex = 0;
        }

        private void textQty_TextChanged(object sender, EventArgs e)
        {
            NumberComma.NumberFormat(textQty);
        }

        private void textQtyMin_TextChanged(object sender, EventArgs e)
        {
            NumberComma.NumberFormat(textQtyMin);
        }

        private void textCost_price_TextChanged(object sender, EventArgs e)
        {
            NumberComma.NumberFormat(textCost_price);
        }

        private void textRetail_price_TextChanged(object sender, EventArgs e)
        {
            NumberComma.NumberFormat(textRetail_price);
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
            if (CheckInput())
            {
                MessageBox.Show(
                    "ກະລຸນາປ້ອນຂໍ້ມູນໃຫ້ຄົບ",
                    "ຄ່າຫວ່າງ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
            );
                return;
            }
            try
            {
                con.connectdb.Open();
                string sql = "SELECT COUNT(*) FROM product WHERE barcode=@barcode";
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@barcode", textPro_id.Text);
                int count = Convert.ToInt32(command.ExecuteScalar());
                con.connectdb.Close();
                if (count > 0)
                {
                    MessageBox.Show(
                        "ລະຫັດສິນຄ້ານີ້ມີໃນລະລົບແລ້ວ", "ຂໍ້ມູນຊໍ້າ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                    textPro_id.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            try
            {
                con.connectdb.Open();
                string sql = @"INSERT INTO product 
                    VALUES (@barcode, @product_name, @unit, @quantity, @quantity_min, @cost_price, @retail_price, @brand_id, @category_id, @status
                       )";
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("barcode", textPro_id.Text);
                command.Parameters.AddWithValue("product_name", textPro_name.Text);
                command.Parameters.AddWithValue("unit", textUnit.Text);
                command.Parameters.AddWithValue("quantity", textQty.Text.Replace(",", ""));
                command.Parameters.AddWithValue("quantity_min", textQtyMin.Text.Replace(",", ""));
                command.Parameters.AddWithValue("cost_price", textCost_price.Text.Replace(",", ""));
                command.Parameters.AddWithValue("retail_price", textRetail_price.Text.Replace(",", ""));
                command.Parameters.AddWithValue("brand_name", brand.GetId(comboBrand.SelectedItem.ToString()));
                command.Parameters.AddWithValue("category_name", category.GetId(comboCategory.SelectedItem.ToString()));
                command.Parameters.AddWithValue("status", comboStatus.SelectedItem.ToString());
                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show(
                        "ຂໍ້ມູນຖືກບັນທຶກຂໍ້ມູນລົງໃນຖານຂໍ້ມູນ ສໍາເລັດ",
                        "ສໍາເລັດ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    con.connectdb.Close();
                    TableUpdate();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        } 
        

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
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
        }

        private void buttonEdit_Click(object sender, EventArgs e)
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
            if (CheckInput())
            {
                MessageBox.Show
                    ("ກະລຸນາປ້ອນຂໍ້ມູນໃຫ້ຄົບ",
                    "ຄ່າຫວ່າງ", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                return;


            }
            //ເພີ່ມຂໍ້ມູນລົງຕາຕະລາງ
            try
            {
                con.connectdb.Open();
                string sql = "UPDATE product SET  product_name = @product_name, unit=@unit, quantity=@quantity, quantity_min=@quantity_min, cost_price=@cost_price, retail_price=@retail_price, brand_id=@brand_id, category_id=@category_id, status=@status WHERE barcode = @barcode";
                command = new SqlCommand(sql, con.connectdb);

                command.Parameters.AddWithValue("@barcode", textPro_id.Text);
                command.Parameters.AddWithValue("@product_name", textPro_name.Text);
                command.Parameters.AddWithValue("@unit", textUnit.Text);
                command.Parameters.AddWithValue("@quantity", textQty.Text.Replace(",", ""));
                command.Parameters.AddWithValue("@quantity_min", textQtyMin.Text.Replace(",", ""));
                command.Parameters.AddWithValue("@cost_price", textCost_price.Text.Replace(",", ""));
                command.Parameters.AddWithValue("@retail_price", textRetail_price.Text.Replace(",", ""));
                command.Parameters.AddWithValue("@category_id", category.GetId(comboCategory.SelectedItem.ToString()));
                command.Parameters.AddWithValue("@brand_id", brand.GetId(comboBrand.SelectedItem.ToString()));
               // command.Parameters.AddWithValue("@status", comboStatus.SelectedItem.ToString());

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show(
                        "ຂໍ້ມູນຖືກບັນທຶກຂໍ້ມູນລົງໃນຖານຂໍ້ມູນ ສໍາເລັດ",
                        "ສໍາເລັດ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                    con.connectdb.Close();
                    TableUpdate();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

        private void dataGridView1_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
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
            
            textPro_id.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textPro_name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textUnit.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textQty.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textQtyMin.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            textCost_price.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            textRetail_price.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            comboBrand.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            comboCategory.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            comboStatus.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();

            textPro_id.Enabled = false;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
