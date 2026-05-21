using System;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // ── Lifecycle ────────────────────────────────────────────────────────

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            txtUsername.Focus();
        }

        // ── Login logic ──────────────────────────────────────────────────────

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Basic presence validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            // Disable the button while we query to prevent double-clicks
            btnLogin.Enabled = false;
            btnLogin.Text    = "Signing in…";

            try
            {
                // DatabaseHelper.ValidateLogin hashes the password with SHA-256
                User user = DatabaseHelper.ValidateLogin(username, password);

                if (user != null)
                {
                    Session.CurrentUser = user;
                    this.Hide();
                    new HomeForm().Show();
                }
                else
                {
                    ShowError("Incorrect username or password. Please try again.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            finally
            {
                // Always re-enable the button (even on exceptions)
                btnLogin.Enabled = true;
                btnLogin.Text    = "Sign In";
            }
        }

        // ── Keyboard shortcuts ───────────────────────────────────────────────

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // suppress the ding sound
                btnLogin_Click(sender, e);
            }
        }

        // ── Show / hide password toggle ──────────────────────────────────────

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            bool nowVisible = !txtPassword.UseSystemPasswordChar;  // current → flip
            txtPassword.UseSystemPasswordChar = nowVisible;         // toggle
            btnTogglePassword.Text = nowVisible ? "Show" : "Hide";
        }

        // ── Placeholder text (watermark) ─────────────────────────────────────

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == PlaceholderUsername)
            {
                txtUsername.Text      = string.Empty;
                txtUsername.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text      = PlaceholderUsername;
                txtUsername.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == PlaceholderPassword)
            {
                txtPassword.Text                  = string.Empty;
                txtPassword.ForeColor             = System.Drawing.Color.Black;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text                  = PlaceholderPassword;
                txtPassword.ForeColor             = System.Drawing.Color.Gray;
            }
        }

        // ── Navigate to Sign Up ──────────────────────────────────────────────

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var signUpForm = new SignUpForm();
            signUpForm.ShowDialog(this);   // modal — returns after sign-up or cancel
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private const string PlaceholderUsername = "Enter your username";
        private const string PlaceholderPassword = "Enter your password";

        private static void ShowError(string message) =>
            MessageBox.Show(message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
