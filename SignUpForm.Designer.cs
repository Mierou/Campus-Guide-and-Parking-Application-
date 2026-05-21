namespace Campus_Guide_Menu
{
    partial class SignUpForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            pictureBox1 = new PictureBox();
            lblAppName = new Label();
            lblSubtitle = new Label();
            panelBody = new Panel();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            panelPassword = new Panel();
            txtPassword = new TextBox();
            btnTogglePassword = new Button();
            lblConfirm = new Label();
            panelConfirm = new Panel();
            txtConfirm = new TextBox();
            btnToggleConfirm = new Button();
            btnSignUp = new Button();
            lnkBackToLogin = new LinkLabel();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelBody.SuspendLayout();
            panelPassword.SuspendLayout();
            panelConfirm.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Maroon;
            panelHeader.Controls.Add(pictureBox1);
            panelHeader.Controls.Add(lblAppName);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(460, 110);
            panelHeader.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.image_2b113536_9f75_4dd8_b9a1_63cda23faa90_removebg_preview;
            pictureBox1.Location = new Point(276, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(172, 74);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(16, 18);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(330, 40);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "Campus Guide";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 220, 220);
            lblSubtitle.Location = new Point(18, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(320, 22);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Create a new account to get started";
            // 
            // panelBody
            // 
            panelBody.BackColor = Color.WhiteSmoke;
            panelBody.Controls.Add(lblFullName);
            panelBody.Controls.Add(txtFullName);
            panelBody.Controls.Add(lblUsername);
            panelBody.Controls.Add(txtUsername);
            panelBody.Controls.Add(lblPassword);
            panelBody.Controls.Add(panelPassword);
            panelBody.Controls.Add(lblConfirm);
            panelBody.Controls.Add(panelConfirm);
            panelBody.Controls.Add(btnSignUp);
            panelBody.Controls.Add(lnkBackToLogin);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 0);
            panelBody.Name = "panelBody";
            panelBody.Size = new Size(460, 560);
            panelBody.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Font = new Font("Segoe UI", 10F);
            lblFullName.ForeColor = Color.FromArgb(60, 60, 60);
            lblFullName.Location = new Point(30, 130);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(80, 22);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 11F);
            txtFullName.ForeColor = Color.Black;
            txtFullName.Location = new Point(30, 154);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(400, 27);
            txtFullName.TabIndex = 0;
            txtFullName.Enter += txtFullName_Enter;
            txtFullName.KeyDown += txtInput_KeyDown;
            txtFullName.Leave += txtFullName_Leave;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.FromArgb(60, 60, 60);
            lblUsername.Location = new Point(30, 198);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(80, 22);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(30, 222);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(400, 27);
            txtUsername.TabIndex = 1;
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.KeyDown += txtInput_KeyDown;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(60, 60, 60);
            lblPassword.Location = new Point(30, 268);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 22);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // panelPassword
            // 
            panelPassword.BackColor = Color.White;
            panelPassword.BorderStyle = BorderStyle.FixedSingle;
            panelPassword.Controls.Add(txtPassword);
            panelPassword.Controls.Add(btnTogglePassword);
            panelPassword.Location = new Point(30, 292);
            panelPassword.Name = "panelPassword";
            panelPassword.Size = new Size(400, 34);
            panelPassword.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(4, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(310, 20);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Enter += txtPassword_Enter;
            txtPassword.KeyDown += txtInput_KeyDown;
            txtPassword.Leave += txtPassword_Leave;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.BackColor = Color.White;
            btnTogglePassword.Cursor = Cursors.Hand;
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.FlatStyle = FlatStyle.Flat;
            btnTogglePassword.Font = new Font("Segoe UI", 8.5F);
            btnTogglePassword.ForeColor = Color.Maroon;
            btnTogglePassword.Location = new Point(318, 5);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(78, 24);
            btnTogglePassword.TabIndex = 3;
            btnTogglePassword.Text = "Show";
            btnTogglePassword.UseVisualStyleBackColor = false;
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // lblConfirm
            // 
            lblConfirm.Font = new Font("Segoe UI", 10F);
            lblConfirm.ForeColor = Color.FromArgb(60, 60, 60);
            lblConfirm.Location = new Point(30, 340);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(130, 22);
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirm Password";
            // 
            // panelConfirm
            // 
            panelConfirm.BackColor = Color.White;
            panelConfirm.BorderStyle = BorderStyle.FixedSingle;
            panelConfirm.Controls.Add(txtConfirm);
            panelConfirm.Controls.Add(btnToggleConfirm);
            panelConfirm.Location = new Point(30, 364);
            panelConfirm.Name = "panelConfirm";
            panelConfirm.Size = new Size(400, 34);
            panelConfirm.TabIndex = 5;
            // 
            // txtConfirm
            // 
            txtConfirm.BorderStyle = BorderStyle.None;
            txtConfirm.Font = new Font("Segoe UI", 11F);
            txtConfirm.ForeColor = Color.Black;
            txtConfirm.Location = new Point(4, 4);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(310, 20);
            txtConfirm.TabIndex = 4;
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.Enter += txtConfirm_Enter;
            txtConfirm.KeyDown += txtInput_KeyDown;
            txtConfirm.Leave += txtConfirm_Leave;
            // 
            // btnToggleConfirm
            // 
            btnToggleConfirm.BackColor = Color.White;
            btnToggleConfirm.Cursor = Cursors.Hand;
            btnToggleConfirm.FlatAppearance.BorderSize = 0;
            btnToggleConfirm.FlatStyle = FlatStyle.Flat;
            btnToggleConfirm.Font = new Font("Segoe UI", 8.5F);
            btnToggleConfirm.ForeColor = Color.Maroon;
            btnToggleConfirm.Location = new Point(318, 5);
            btnToggleConfirm.Name = "btnToggleConfirm";
            btnToggleConfirm.Size = new Size(78, 24);
            btnToggleConfirm.TabIndex = 5;
            btnToggleConfirm.Text = "Show";
            btnToggleConfirm.UseVisualStyleBackColor = false;
            btnToggleConfirm.Click += btnToggleConfirm_Click;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.Maroon;
            btnSignUp.Cursor = Cursors.Hand;
            btnSignUp.FlatAppearance.BorderSize = 0;
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.Location = new Point(30, 416);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(400, 44);
            btnSignUp.TabIndex = 6;
            btnSignUp.Text = "Create Account";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // lnkBackToLogin
            // 
            lnkBackToLogin.ActiveLinkColor = Color.DarkRed;
            lnkBackToLogin.Font = new Font("Segoe UI", 9.5F);
            lnkBackToLogin.LinkColor = Color.Maroon;
            lnkBackToLogin.Location = new Point(30, 474);
            lnkBackToLogin.Name = "lnkBackToLogin";
            lnkBackToLogin.Size = new Size(400, 22);
            lnkBackToLogin.TabIndex = 7;
            lnkBackToLogin.TabStop = true;
            lnkBackToLogin.Text = "Already have an account? Back to Login";
            lnkBackToLogin.TextAlign = ContentAlignment.MiddleCenter;
            lnkBackToLogin.LinkClicked += lnkBackToLogin_LinkClicked;
            // 
            // SignUpForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(460, 560);
            Controls.Add(panelHeader);
            Controls.Add(panelBody);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Campus Guide – Sign Up";
            panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            panelPassword.ResumeLayout(false);
            panelPassword.PerformLayout();
            panelConfirm.ResumeLayout(false);
            panelConfirm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel     panelHeader;
        private PictureBox pictureBox1;
        private Label     lblAppName;
        private Label     lblSubtitle;
        private Panel     panelBody;
        private Label     lblFullName;
        private TextBox   txtFullName;
        private Label     lblUsername;
        private TextBox   txtUsername;
        private Label     lblPassword;
        private Panel     panelPassword;
        private TextBox   txtPassword;
        private Button    btnTogglePassword;
        private Label     lblConfirm;
        private Panel     panelConfirm;
        private TextBox   txtConfirm;
        private Button    btnToggleConfirm;
        private Button    btnSignUp;
        private LinkLabel lnkBackToLogin;
    }
}
