namespace _4COM3Project1
{
    partial class Login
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
			this.panel1 = new System.Windows.Forms.Panel();
			this.buttonLogin = new System.Windows.Forms.Button();
			this.showPassword = new System.Windows.Forms.CheckBox();
			this.labelClear = new System.Windows.Forms.Label();
			this.textPassword = new System.Windows.Forms.TextBox();
			this.textUsername = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
			this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
			this.panel1.Controls.Add(this.buttonLogin);
			this.panel1.Controls.Add(this.showPassword);
			this.panel1.Controls.Add(this.labelClear);
			this.panel1.Controls.Add(this.textPassword);
			this.panel1.Controls.Add(this.textUsername);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.pictureBox1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Font = new System.Drawing.Font("Phetsarath OT", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(576, 644);
			this.panel1.TabIndex = 0;
			// 
			// buttonLogin
			// 
			this.buttonLogin.BackColor = System.Drawing.Color.White;
			this.buttonLogin.FlatAppearance.BorderSize = 0;
			this.buttonLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonLogin.Font = new System.Drawing.Font("Phetsarath OT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.buttonLogin.ForeColor = System.Drawing.Color.Black;
			this.buttonLogin.Location = new System.Drawing.Point(125, 432);
			this.buttonLogin.Name = "buttonLogin";
			this.buttonLogin.Size = new System.Drawing.Size(334, 54);
			this.buttonLogin.TabIndex = 10;
			this.buttonLogin.Text = "ເຂົ້າໃຊ້ລະບົບ";
			this.buttonLogin.UseVisualStyleBackColor = false;
			this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);
			// 
			// showPassword
			// 
			this.showPassword.AutoSize = true;
			this.showPassword.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
			this.showPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.showPassword.Font = new System.Drawing.Font("Phetsarath OT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.showPassword.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.showPassword.Location = new System.Drawing.Point(73, 365);
			this.showPassword.Name = "showPassword";
			this.showPassword.Size = new System.Drawing.Size(142, 27);
			this.showPassword.TabIndex = 9;
			this.showPassword.Text = "ສະແດງລະຫັດຜ່ານ";
			this.showPassword.UseVisualStyleBackColor = true;
			this.showPassword.CheckedChanged += new System.EventHandler(this.showPassword_CheckedChanged);
			// 
			// labelClear
			// 
			this.labelClear.AutoSize = true;
			this.labelClear.Font = new System.Drawing.Font("Phetsarath OT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.labelClear.ForeColor = System.Drawing.Color.White;
			this.labelClear.Location = new System.Drawing.Point(418, 369);
			this.labelClear.Name = "labelClear";
			this.labelClear.Size = new System.Drawing.Size(69, 23);
			this.labelClear.TabIndex = 8;
			this.labelClear.Text = "ລ້າງຂໍ້ມູນ";
			this.labelClear.Click += new System.EventHandler(this.labelClear_Click);
			// 
			// textPassword
			// 
			this.textPassword.BackColor = System.Drawing.Color.White;
			this.textPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.textPassword.Font = new System.Drawing.Font("Phetsarath OT", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textPassword.ForeColor = System.Drawing.Color.Black;
			this.textPassword.Location = new System.Drawing.Point(112, 307);
			this.textPassword.Name = "textPassword";
			this.textPassword.Size = new System.Drawing.Size(375, 28);
			this.textPassword.TabIndex = 5;
			this.textPassword.Enter += new System.EventHandler(this.textPassword_Enter);
			this.textPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textPassword_KeyDown);
			this.textPassword.Leave += new System.EventHandler(this.textPassword_Leave);
			// 
			// textUsername
			// 
			this.textUsername.BackColor = System.Drawing.Color.White;
			this.textUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.textUsername.Font = new System.Drawing.Font("Phetsarath OT", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textUsername.ForeColor = System.Drawing.Color.Black;
			this.textUsername.Location = new System.Drawing.Point(112, 244);
			this.textUsername.Name = "textUsername";
			this.textUsername.Size = new System.Drawing.Size(375, 28);
			this.textUsername.TabIndex = 2;
			this.textUsername.TextChanged += new System.EventHandler(this.textUsername_TextChanged);
			this.textUsername.Enter += new System.EventHandler(this.textUsername_Enter);
			this.textUsername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textUsername_KeyDown);
			this.textUsername.Leave += new System.EventHandler(this.textUsername_Leave);
			// 
			// label1
			// 
			this.label1.AllowDrop = true;
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Phetsarath OT", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(210, 191);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(163, 32);
			this.label1.TabIndex = 1;
			this.label1.Text = "ຟອມເຂົ້າໃຊ້ລະບົບ";
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(12, 22);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(88, 70);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
			// 
			// Login
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveBorder;
			this.ClientSize = new System.Drawing.Size(576, 644);
			this.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("Phetsarath OT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.ForeColor = System.Drawing.Color.Gold;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.MaximizeBox = false;
			this.Name = "Login";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "USSR";
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelClear;
        private System.Windows.Forms.Button buttonLogin;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.TextBox textUsername;
        private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.CheckBox showPassword;
	}
}

