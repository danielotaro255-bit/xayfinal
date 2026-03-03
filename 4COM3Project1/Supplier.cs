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

		private void InitializeComponent()
		{
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.textSearch = new System.Windows.Forms.TextBox();
			this.button5 = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.buttonCancel = new System.Windows.Forms.Button();
			this.buttonDelet = new System.Windows.Forms.Button();
			this.buttonEdite = new System.Windows.Forms.Button();
			this.textBrand_name = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.buttonAdd = new System.Windows.Forms.Button();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dataGridView1
			// 
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ScrollBar;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.DarkOliveGreen;
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
			dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle11.Font = new System.Drawing.Font("Saysettha OT", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle11;
			this.dataGridView1.EnableHeadersVisualStyles = false;
			this.dataGridView1.GridColor = System.Drawing.Color.Cyan;
			this.dataGridView1.Location = new System.Drawing.Point(414, 88);
			this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
			this.dataGridView1.Name = "dataGridView1";
			dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle12.BackColor = System.Drawing.Color.DarkSeaGreen;
			dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
			this.dataGridView1.RowHeadersWidth = 51;
			this.dataGridView1.Size = new System.Drawing.Size(411, 280);
			this.dataGridView1.TabIndex = 5;
			this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			// 
			// textSearch
			// 
			this.textSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textSearch.Font = new System.Drawing.Font("Saysettha OT", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textSearch.Location = new System.Drawing.Point(481, 56);
			this.textSearch.Margin = new System.Windows.Forms.Padding(2);
			this.textSearch.Name = "textSearch";
			this.textSearch.Size = new System.Drawing.Size(266, 31);
			this.textSearch.TabIndex = 8;
			// 
			// button5
			// 
			this.button5.BackColor = System.Drawing.SystemColors.InactiveCaption;
			this.button5.FlatAppearance.BorderSize = 0;
			this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button5.Font = new System.Drawing.Font("Saysettha OT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button5.Location = new System.Drawing.Point(414, 56);
			this.button5.Margin = new System.Windows.Forms.Padding(2);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(63, 30);
			this.button5.TabIndex = 7;
			this.button5.Text = "ຄົ້ນຫາ";
			this.button5.UseVisualStyleBackColor = false;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.buttonCancel);
			this.groupBox1.Controls.Add(this.buttonDelet);
			this.groupBox1.Controls.Add(this.buttonEdite);
			this.groupBox1.Controls.Add(this.textBrand_name);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.buttonAdd);
			this.groupBox1.Font = new System.Drawing.Font("Saysettha OT", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.Location = new System.Drawing.Point(99, 43);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
			this.groupBox1.Size = new System.Drawing.Size(297, 325);
			this.groupBox1.TabIndex = 6;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "ຈັດການຂໍ້ມູນ";
			this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
			// 
			// buttonCancel
			// 
			this.buttonCancel.BackColor = System.Drawing.Color.SeaGreen;
			this.buttonCancel.FlatAppearance.BorderSize = 0;
			this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonCancel.Location = new System.Drawing.Point(214, 96);
			this.buttonCancel.Margin = new System.Windows.Forms.Padding(2);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.Size = new System.Drawing.Size(79, 35);
			this.buttonCancel.TabIndex = 5;
			this.buttonCancel.Text = "ຍົກເລີກ";
			this.buttonCancel.UseVisualStyleBackColor = false;
			// 
			// buttonDelet
			// 
			this.buttonDelet.BackColor = System.Drawing.Color.Crimson;
			this.buttonDelet.FlatAppearance.BorderSize = 0;
			this.buttonDelet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonDelet.Location = new System.Drawing.Point(147, 96);
			this.buttonDelet.Margin = new System.Windows.Forms.Padding(2);
			this.buttonDelet.Name = "buttonDelet";
			this.buttonDelet.Size = new System.Drawing.Size(63, 35);
			this.buttonDelet.TabIndex = 4;
			this.buttonDelet.Text = "ລົບ";
			this.buttonDelet.UseVisualStyleBackColor = false;
			// 
			// buttonEdite
			// 
			this.buttonEdite.BackColor = System.Drawing.Color.Orange;
			this.buttonEdite.FlatAppearance.BorderSize = 0;
			this.buttonEdite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonEdite.Location = new System.Drawing.Point(80, 96);
			this.buttonEdite.Margin = new System.Windows.Forms.Padding(2);
			this.buttonEdite.Name = "buttonEdite";
			this.buttonEdite.Size = new System.Drawing.Size(63, 35);
			this.buttonEdite.TabIndex = 3;
			this.buttonEdite.Text = "ແກ້ໃຂ";
			this.buttonEdite.UseVisualStyleBackColor = false;
			// 
			// textBrand_name
			// 
			this.textBrand_name.Location = new System.Drawing.Point(12, 49);
			this.textBrand_name.Margin = new System.Windows.Forms.Padding(2);
			this.textBrand_name.Name = "textBrand_name";
			this.textBrand_name.Size = new System.Drawing.Size(266, 31);
			this.textBrand_name.TabIndex = 2;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(13, 23);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(68, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "supplier";
			// 
			// buttonAdd
			// 
			this.buttonAdd.BackColor = System.Drawing.SystemColors.MenuHighlight;
			this.buttonAdd.FlatAppearance.BorderSize = 0;
			this.buttonAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonAdd.Location = new System.Drawing.Point(12, 96);
			this.buttonAdd.Margin = new System.Windows.Forms.Padding(2);
			this.buttonAdd.Name = "buttonAdd";
			this.buttonAdd.Size = new System.Drawing.Size(63, 35);
			this.buttonAdd.TabIndex = 0;
			this.buttonAdd.Text = "ເພິ່ມ";
			this.buttonAdd.UseVisualStyleBackColor = false;
			// 
			// Column1
			// 
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.Column1.DefaultCellStyle = dataGridViewCellStyle8;
			this.Column1.HeaderText = "ລໍາດັບ";
			this.Column1.MinimumWidth = 6;
			this.Column1.Name = "Column1";
			this.Column1.Width = 125;
			// 
			// Column2
			// 
			this.Column2.DataPropertyName = "brand_id";
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.Column2.DefaultCellStyle = dataGridViewCellStyle9;
			this.Column2.HeaderText = "ລະຫັດ";
			this.Column2.MinimumWidth = 6;
			this.Column2.Name = "Column2";
			this.Column2.Width = 125;
			// 
			// Column3
			// 
			this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.Column3.DataPropertyName = "brand_name";
			dataGridViewCellStyle10.Font = new System.Drawing.Font("Saysettha OT", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Column3.DefaultCellStyle = dataGridViewCellStyle10;
			this.Column3.HeaderText = "ຊື່";
			this.Column3.MinimumWidth = 6;
			this.Column3.Name = "Column3";
			// 
			// Brand
			// 
			this.ClientSize = new System.Drawing.Size(846, 410);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.textSearch);
			this.Controls.Add(this.button5);
			this.Controls.Add(this.groupBox1);
			this.Name = "Brand";
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		private DataGridView dataGridView1;
		private TextBox textSearch;
		private Button button5;
		private GroupBox groupBox1;
		private Button buttonCancel;
		private Button buttonDelet;
		private Button buttonEdite;
		private TextBox textBrand_name;
		private Label label1;
		private Button buttonAdd;

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private DataGridViewTextBoxColumn Column1;
		private DataGridViewTextBoxColumn Column2;
		private DataGridViewTextBoxColumn Column3;

		private void groupBox1_Enter(object sender, EventArgs e)
		{

		}
	}
    
}
