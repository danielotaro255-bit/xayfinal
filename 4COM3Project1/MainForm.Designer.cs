namespace _4COM3Project1
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.statusUsername = new System.Windows.Forms.ToolStripStatusLabel();
			this.statusDate = new System.Windows.Forms.ToolStripStatusLabel();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.toolStripMenuItemHome = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItemData = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItemBrand = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItemCategory = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItemProduct = new System.Windows.Forms.ToolStripMenuItem();
			this.ຈດການຂມນພະນກງານToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ຈດການຂມນຜສະໜອງToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItemOrder = new System.Windows.Forms.ToolStripMenuItem();
			this.ຈດການຂມນສງຊສນຄາToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ຈດການຂມນນາເຂາToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
			this.ໜາຫກToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItemProfile = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItemExit = new System.Windows.Forms.ToolStripMenuItem();
			this.ເມນດານເທງToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ເມນດານຊາຍToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ເມນດານລມToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ເມນດານຂວາToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItemLogout = new System.Windows.Forms.ToolStripMenuItem();
			this.panel1 = new System.Windows.Forms.Panel();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.statusStrip1.SuspendLayout();
			this.menuStrip1.SuspendLayout();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// statusStrip1
			// 
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusUsername,
            this.statusDate});
			this.statusStrip1.Location = new System.Drawing.Point(0, 421);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
			this.statusStrip1.Size = new System.Drawing.Size(824, 27);
			this.statusStrip1.TabIndex = 4;
			this.statusStrip1.Text = "statusStrip1";
			// 
			// statusUsername
			// 
			this.statusUsername.Font = new System.Drawing.Font("Saysettha OT", 10F);
			this.statusUsername.Name = "statusUsername";
			this.statusUsername.Size = new System.Drawing.Size(145, 22);
			this.statusUsername.Text = "toolStripStatusLabel1";
			// 
			// statusDate
			// 
			this.statusDate.Font = new System.Drawing.Font("Saysettha OT", 9F);
			this.statusDate.Name = "statusDate";
			this.statusDate.Size = new System.Drawing.Size(128, 22);
			this.statusDate.Text = "toolStripStatusLabel2";
			// 
			// menuStrip1
			// 
			this.menuStrip1.BackColor = System.Drawing.SystemColors.InfoText;
			this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemProfile,
            this.toolStripMenuItemHome,
            this.toolStripMenuItemData,
            this.toolStripMenuItemOrder,
            this.toolStripMenuItem6,
            this.toolStripMenuItem5,
            this.ໜາຫກToolStripMenuItem,
            this.toolStripMenuItemExit,
            this.toolStripMenuItemLogout});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
			this.menuStrip1.Size = new System.Drawing.Size(824, 51);
			this.menuStrip1.TabIndex = 3;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// toolStripMenuItemHome
			// 
			this.toolStripMenuItemHome.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItemHome.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItemHome.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItemHome.Image")));
			this.toolStripMenuItemHome.Name = "toolStripMenuItemHome";
			this.toolStripMenuItemHome.Size = new System.Drawing.Size(64, 47);
			this.toolStripMenuItemHome.Text = "ໜ້າຫຼັກ";
			this.toolStripMenuItemHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.toolStripMenuItemHome.Click += new System.EventHandler(this.toolStripMenuItemHome_Click);
			// 
			// toolStripMenuItemData
			// 
			this.toolStripMenuItemData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemBrand,
            this.ToolStripMenuItemCategory,
            this.ToolStripMenuItemProduct,
            this.ຈດການຂມນພະນກງານToolStripMenuItem,
            this.ຈດການຂມນຜສະໜອງToolStripMenuItem});
			this.toolStripMenuItemData.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItemData.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItemData.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItemData.Image")));
			this.toolStripMenuItemData.Name = "toolStripMenuItemData";
			this.toolStripMenuItemData.Size = new System.Drawing.Size(99, 47);
			this.toolStripMenuItemData.Text = "ຈັດການຂໍ້ມູນ";
			this.toolStripMenuItemData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// ToolStripMenuItemBrand
			// 
			this.ToolStripMenuItemBrand.Name = "ToolStripMenuItemBrand";
			this.ToolStripMenuItemBrand.Size = new System.Drawing.Size(222, 28);
			this.ToolStripMenuItemBrand.Text = "ຈັດການຂໍ້ມູນຍີ່ຫໍ້";
			this.ToolStripMenuItemBrand.Click += new System.EventHandler(this.ToolStripMenuItemBrand_Click);
			// 
			// ToolStripMenuItemCategory
			// 
			this.ToolStripMenuItemCategory.Name = "ToolStripMenuItemCategory";
			this.ToolStripMenuItemCategory.Size = new System.Drawing.Size(222, 28);
			this.ToolStripMenuItemCategory.Text = "ຈັດການຂໍ້ມູນປະເພດ";
			this.ToolStripMenuItemCategory.Click += new System.EventHandler(this.ToolStripMenuItemCategory_Click);
			// 
			// ToolStripMenuItemProduct
			// 
			this.ToolStripMenuItemProduct.Name = "ToolStripMenuItemProduct";
			this.ToolStripMenuItemProduct.Size = new System.Drawing.Size(222, 28);
			this.ToolStripMenuItemProduct.Text = "ຈັດການຂໍ້ມູນສິນຄ້າ";
			this.ToolStripMenuItemProduct.Click += new System.EventHandler(this.ToolStripMenuItemProduct_Click);
			// 
			// ຈດການຂມນພະນກງານToolStripMenuItem
			// 
			this.ຈດການຂມນພະນກງານToolStripMenuItem.Name = "ຈດການຂມນພະນກງານToolStripMenuItem";
			this.ຈດການຂມນພະນກງານToolStripMenuItem.Size = new System.Drawing.Size(222, 28);
			this.ຈດການຂມນພະນກງານToolStripMenuItem.Text = "ຈັດການຂໍ້ມູນພະນັກງານ";
			// 
			// ຈດການຂມນຜສະໜອງToolStripMenuItem
			// 
			this.ຈດການຂມນຜສະໜອງToolStripMenuItem.Name = "ຈດການຂມນຜສະໜອງToolStripMenuItem";
			this.ຈດການຂມນຜສະໜອງToolStripMenuItem.Size = new System.Drawing.Size(222, 28);
			this.ຈດການຂມນຜສະໜອງToolStripMenuItem.Text = "ຈັດການຂໍ້ມູນຜູ້ສະໜອງ";
			// 
			// toolStripMenuItemOrder
			// 
			this.toolStripMenuItemOrder.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ຈດການຂມນສງຊສນຄາToolStripMenuItem,
            this.ຈດການຂມນນາເຂາToolStripMenuItem});
			this.toolStripMenuItemOrder.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItemOrder.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItemOrder.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItemOrder.Image")));
			this.toolStripMenuItemOrder.Name = "toolStripMenuItemOrder";
			this.toolStripMenuItemOrder.Size = new System.Drawing.Size(89, 47);
			this.toolStripMenuItemOrder.Text = "ສັ່ງຊື້-ນໍາເຂົ້າ";
			this.toolStripMenuItemOrder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// ຈດການຂມນສງຊສນຄາToolStripMenuItem
			// 
			this.ຈດການຂມນສງຊສນຄາToolStripMenuItem.Name = "ຈດການຂມນສງຊສນຄາToolStripMenuItem";
			this.ຈດການຂມນສງຊສນຄາToolStripMenuItem.Size = new System.Drawing.Size(225, 28);
			this.ຈດການຂມນສງຊສນຄາToolStripMenuItem.Text = "ຈັດການຂໍ້ມູນສັ່ງຊື້ສິນຄ້າ";
			// 
			// ຈດການຂມນນາເຂາToolStripMenuItem
			// 
			this.ຈດການຂມນນາເຂາToolStripMenuItem.Name = "ຈດການຂມນນາເຂາToolStripMenuItem";
			this.ຈດການຂມນນາເຂາToolStripMenuItem.Size = new System.Drawing.Size(225, 28);
			this.ຈດການຂມນນາເຂາToolStripMenuItem.Text = "ຈັດການຂໍ້ມູນນໍາເຂົ້າ";
			// 
			// toolStripMenuItem6
			// 
			this.toolStripMenuItem6.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItem6.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItem6.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem6.Image")));
			this.toolStripMenuItem6.Name = "toolStripMenuItem6";
			this.toolStripMenuItem6.Size = new System.Drawing.Size(58, 47);
			this.toolStripMenuItem6.Text = "ລູກຄ້າ";
			this.toolStripMenuItem6.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// toolStripMenuItem5
			// 
			this.toolStripMenuItem5.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItem5.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItem5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem5.Image")));
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			this.toolStripMenuItem5.Size = new System.Drawing.Size(84, 47);
			this.toolStripMenuItem5.Text = "ຂາຍສິນຄ້າ";
			this.toolStripMenuItem5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// ໜາຫກToolStripMenuItem
			// 
			this.ໜາຫກToolStripMenuItem.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.ໜາຫກToolStripMenuItem.ForeColor = System.Drawing.Color.White;
			this.ໜາຫກToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ໜາຫກToolStripMenuItem.Image")));
			this.ໜາຫກToolStripMenuItem.Name = "ໜາຫກToolStripMenuItem";
			this.ໜາຫກToolStripMenuItem.Size = new System.Drawing.Size(95, 47);
			this.ໜາຫກToolStripMenuItem.Text = "ຄົ້ນຫາສິນຄ້າ";
			this.ໜາຫກToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// toolStripMenuItemProfile
			// 
			this.toolStripMenuItemProfile.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItemProfile.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItemProfile.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItemProfile.Image")));
			this.toolStripMenuItemProfile.Name = "toolStripMenuItemProfile";
			this.toolStripMenuItemProfile.Size = new System.Drawing.Size(67, 47);
			this.toolStripMenuItemProfile.Text = "Profile";
			this.toolStripMenuItemProfile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.toolStripMenuItemProfile.Click += new System.EventHandler(this.toolStripMenuItemProfile_Click);
			// 
			// toolStripMenuItemExit
			// 
			this.toolStripMenuItemExit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ເມນດານເທງToolStripMenuItem,
            this.ເມນດານຊາຍToolStripMenuItem,
            this.ເມນດານລມToolStripMenuItem,
            this.ເມນດານຂວາToolStripMenuItem});
			this.toolStripMenuItemExit.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItemExit.ForeColor = System.Drawing.Color.White;
			this.toolStripMenuItemExit.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItemExit.Image")));
			this.toolStripMenuItemExit.Name = "toolStripMenuItemExit";
			this.toolStripMenuItemExit.Size = new System.Drawing.Size(54, 47);
			this.toolStripMenuItemExit.Text = "ຕັ້ງຄ່າ";
			this.toolStripMenuItemExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// ເມນດານເທງToolStripMenuItem
			// 
			this.ເມນດານເທງToolStripMenuItem.Name = "ເມນດານເທງToolStripMenuItem";
			this.ເມນດານເທງToolStripMenuItem.Size = new System.Drawing.Size(180, 28);
			this.ເມນດານເທງToolStripMenuItem.Text = "ເມນູດ້ານເທິງ";
			this.ເມນດານເທງToolStripMenuItem.Click += new System.EventHandler(this.ເມນດານເທງToolStripMenuItem_Click);
			// 
			// ເມນດານຊາຍToolStripMenuItem
			// 
			this.ເມນດານຊາຍToolStripMenuItem.Name = "ເມນດານຊາຍToolStripMenuItem";
			this.ເມນດານຊາຍToolStripMenuItem.Size = new System.Drawing.Size(180, 28);
			this.ເມນດານຊາຍToolStripMenuItem.Text = "ເມນູດ້ານຊ້າຍ";
			this.ເມນດານຊາຍToolStripMenuItem.Click += new System.EventHandler(this.ເມນດານຊາຍToolStripMenuItem_Click);
			// 
			// ເມນດານລມToolStripMenuItem
			// 
			this.ເມນດານລມToolStripMenuItem.Name = "ເມນດານລມToolStripMenuItem";
			this.ເມນດານລມToolStripMenuItem.Size = new System.Drawing.Size(180, 28);
			this.ເມນດານລມToolStripMenuItem.Text = "ເມນູດ້ານລຸ່ມ";
			this.ເມນດານລມToolStripMenuItem.Click += new System.EventHandler(this.ເມນດານລມToolStripMenuItem_Click);
			// 
			// ເມນດານຂວາToolStripMenuItem
			// 
			this.ເມນດານຂວາToolStripMenuItem.Name = "ເມນດານຂວາToolStripMenuItem";
			this.ເມນດານຂວາToolStripMenuItem.Size = new System.Drawing.Size(180, 28);
			this.ເມນດານຂວາToolStripMenuItem.Text = "ເມນູດ້ານຂວາ";
			this.ເມນດານຂວາToolStripMenuItem.Click += new System.EventHandler(this.ເມນດານຂວາToolStripMenuItem_Click);
			// 
			// toolStripMenuItemLogout
			// 
			this.toolStripMenuItemLogout.Font = new System.Drawing.Font("Phetsarath OT", 12F);
			this.toolStripMenuItemLogout.ForeColor = System.Drawing.Color.Crimson;
			this.toolStripMenuItemLogout.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItemLogout.Image")));
			this.toolStripMenuItemLogout.Name = "toolStripMenuItemLogout";
			this.toolStripMenuItemLogout.Size = new System.Drawing.Size(86, 47);
			this.toolStripMenuItemLogout.Text = "ອອກລະບົບ";
			this.toolStripMenuItemLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.toolStripMenuItemLogout.Click += new System.EventHandler(this.toolStripMenuItemLogout_Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.SystemColors.Desktop;
			this.panel1.Controls.Add(this.pictureBox1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(0, 51);
			this.panel1.Margin = new System.Windows.Forms.Padding(2);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(824, 370);
			this.panel1.TabIndex = 5;
			this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(-13, 2);
			this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(849, 612);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(824, 448);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.statusStrip1);
			this.Controls.Add(this.menuStrip1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "MainForm";
			this.Text = "ໂປຣແກຣມຂາຍເຄື່ອງໜ້າຮ້ານ POS";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusUsername;
        private System.Windows.Forms.ToolStripStatusLabel statusDate;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemHome;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemData;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemBrand;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemCategory;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemProduct;
        private System.Windows.Forms.ToolStripMenuItem ຈດການຂມນພະນກງານToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ຈດການຂມນຜສະໜອງToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemOrder;
        private System.Windows.Forms.ToolStripMenuItem ຈດການຂມນສງຊສນຄາToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ຈດການຂມນນາເຂາToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem ໜາຫກToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemExit;
        private System.Windows.Forms.ToolStripMenuItem ເມນດານເທງToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ເມນດານຊາຍToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ເມນດານລມToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ເມນດານຂວາToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemLogout;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemProfile;
	}
}