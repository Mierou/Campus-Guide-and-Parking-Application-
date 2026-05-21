namespace Campus_Guide_Menu
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            labelUser = new Label();
            txtUsername = new TextBox();
            labelPswd = new Label();
            panelPassword = new Panel();
            txtPassword = new TextBox();
            btnTogglePassword = new Button();
            btnLogin = new Button();
            lblFooter = new Label();
            lnkSignUp = new LinkLabel();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelBody.SuspendLayout();
            panelPassword.SuspendLayout();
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
            pictureBox1.Location = new Point(283, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 90);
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
            lblSubtitle.Text = "Sign in to access your campus information";
            // 
            // panelBody
            // 
            panelBody.BackColor = Color.WhiteSmoke;
            panelBody.Controls.Add(labelUser);
            panelBody.Controls.Add(txtUsername);
            panelBody.Controls.Add(labelPswd);
            panelBody.Controls.Add(panelPassword);
            panelBody.Controls.Add(btnLogin);
            panelBody.Controls.Add(lblFooter);
            panelBody.Controls.Add(lnkSignUp);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 0);
            panelBody.Name = "panelBody";
            panelBody.Padding = new Padding(30, 20, 30, 20);
            panelBody.Size = new Size(460, 470);
            panelBody.TabIndex = 1;
            // 
            // labelUser
            // 
            labelUser.Font = new Font("Segoe UI", 10F);
            labelUser.ForeColor = Color.FromArgb(60, 60, 60);
            labelUser.Location = new Point(30, 130);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(80, 22);
            labelUser.TabIndex = 0;
            labelUser.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(30, 154);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(400, 27);
            txtUsername.TabIndex = 0;
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.KeyDown += txtInput_KeyDown;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // labelPswd
            // 
            labelPswd.Font = new Font("Segoe UI", 10F);
            labelPswd.ForeColor = Color.FromArgb(60, 60, 60);
            labelPswd.Location = new Point(30, 200);
            labelPswd.Name = "labelPswd";
            labelPswd.Size = new Size(80, 22);
            labelPswd.TabIndex = 1;
            labelPswd.Text = "Password";
            // 
            // panelPassword
            // 
            panelPassword.BackColor = Color.White;
            panelPassword.BorderStyle = BorderStyle.FixedSingle;
            panelPassword.Controls.Add(txtPassword);
            panelPassword.Controls.Add(btnTogglePassword);
            panelPassword.Location = new Point(30, 224);
            panelPassword.Name = "panelPassword";
            panelPassword.Size = new Size(400, 34);
            panelPassword.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(4, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(310, 20);
            txtPassword.TabIndex = 1;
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
            btnTogglePassword.TabIndex = 2;
            btnTogglePassword.Text = "Show";
            btnTogglePassword.UseVisualStyleBackColor = false;
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Maroon;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(30, 282);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(400, 44);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Sign In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblFooter
            // 
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.Gray;
            lblFooter.Location = new Point(30, 344);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(400, 20);
            lblFooter.TabIndex = 4;
            lblFooter.Text = "Contact your administrator if you cannot log in.";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lnkSignUp
            // 
            lnkSignUp.ActiveLinkColor = Color.DarkRed;
            lnkSignUp.Font = new Font("Segoe UI", 9.5F);
            lnkSignUp.LinkColor = Color.Maroon;
            lnkSignUp.Location = new Point(30, 374);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.Size = new Size(400, 22);
            lnkSignUp.TabIndex = 4;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "Don't have an account? Sign Up";
            lnkSignUp.TextAlign = ContentAlignment.MiddleCenter;
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(460, 470);
            Controls.Add(panelHeader);
            Controls.Add(panelBody);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Campus Guide – Login";
            panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            panelPassword.ResumeLayout(false);
            panelPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel   panelHeader;
        private PictureBox pictureBox1;
        private Label   lblAppName;
        private Label   lblSubtitle;
        private Panel   panelBody;
        private Label   labelUser;
        private TextBox txtUsername;
        private Label   labelPswd;
        private Panel   panelPassword;
        private TextBox txtPassword;
        private Button  btnTogglePassword;
        private Button  btnLogin;
        private Label   lblFooter;
        private LinkLabel lnkSignUp;
    }
}
