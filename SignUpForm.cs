using System;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        // ── Lifecycle ────────────────────────────────────────────────────────

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            txtFullName.Focus();
        }

        // ── Sign-up logic ────────────────────────────────────────────────────

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string fullName  = txtFullName.Text.Trim();
            string username  = txtUsername.Text.Trim();
            string password  = txtPassword.Text;
            string confirm   = txtConfirm.Text;

            // ── Validation ──────────────────────────────────────────────────

            if (IsPlaceholder(txtFullName, PlaceholderFullName) || string.IsNullOrEmpty(fullName))
            {
                ShowWarning("Please enter your full name.");
                txtFullName.Focus();
                return;
            }

            if (IsPlaceholder(txtUsername, PlaceholderUsername) || string.IsNullOrEmpty(username))
            {
                ShowWarning("Please choose a username.");
                txtUsername.Focus();
                return;
            }

            if (username.Length < 4)
            {
                ShowWarning("Username must be at least 4 characters.");
                txtUsername.Focus();
                return;
            }

            if (IsPlaceholder(txtPassword, PlaceholderPassword) || string.IsNullOrEmpty(password))
            {
                ShowWarning("Please enter a password.");
                txtPassword.Focus();
                return;
            }

            if (password.Length < 6)
            {
                ShowWarning("Password must be at least 6 characters.");
                txtPassword.Focus();
                return;
            }

            if (IsPlaceholder(txtConfirm, PlaceholderConfirm) || string.IsNullOrEmpty(confirm))
            {
                ShowWarning("Please confirm your password.");
                txtConfirm.Focus();
                return;
            }

            if (password != confirm)
            {
                ShowWarning("Passwords do not match. Please try again.");
                txtConfirm.Clear();
                ResetToPlaceholder(txtConfirm, PlaceholderConfirm);
                txtConfirm.Focus();
                return;
            }

            // ── Submit ──────────────────────────────────────────────────────

            btnSignUp.Enabled = false;
            btnSignUp.Text    = "Creating account…";

            try
            {
                // New self-registered accounts always get the "User" role.
                // DatabaseHelper.AddUser hashes the password with SHA-256
                // before storing — plain text is never written to the database.
                bool success = DatabaseHelper.AddUser(username, password, fullName, "User");

                if (success)
                {
                    MessageBox.Show(
                        $"Account created successfully!\nYou can now log in as \"{username}\".",
                        "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();   // return to LoginForm
                }
                else
                {
                    ShowWarning("Could not create account. The username may already be taken.");
                }
            }
            finally
            {
                btnSignUp.Enabled = true;
                btnSignUp.Text    = "Create Account";
            }
        }

        // ── Back to login ────────────────────────────────────────────────────

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        // ── Keyboard shortcuts ───────────────────────────────────────────────

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSignUp_Click(sender, e);
            }
        }

        // ── Show / hide toggles ──────────────────────────────────────────────

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            bool nowVisible = !txtPassword.UseSystemPasswordChar;
            txtPassword.UseSystemPasswordChar = nowVisible;
            btnTogglePassword.Text = nowVisible ? "Show" : "Hide";
        }

        private void btnToggleConfirm_Click(object sender, EventArgs e)
        {
            bool nowVisible = !txtConfirm.UseSystemPasswordChar;
            txtConfirm.UseSystemPasswordChar = nowVisible;
            btnToggleConfirm.Text = nowVisible ? "Show" : "Hide";
        }

        // ── Placeholder helpers ──────────────────────────────────────────────

        private const string PlaceholderFullName = "Your full name";
        private const string PlaceholderUsername = "Choose a username (min. 4 chars)";
        private const string PlaceholderPassword = "Choose a password (min. 6 chars)";
        private const string PlaceholderConfirm  = "Repeat your password";

        private static bool IsPlaceholder(TextBox tb, string placeholder) =>
            tb.Text == placeholder;

        private static void ResetToPlaceholder(TextBox tb, string placeholder)
        {
            tb.Text      = placeholder;
            tb.ForeColor = System.Drawing.Color.Gray;
        }

        // Full-name
        private void txtFullName_Enter(object sender, EventArgs e)  => ClearPlaceholder(txtFullName, PlaceholderFullName, mask: false);
        private void txtFullName_Leave(object sender, EventArgs e)   => RestorePlaceholder(txtFullName, PlaceholderFullName, mask: false);

        // Username
        private void txtUsername_Enter(object sender, EventArgs e)  => ClearPlaceholder(txtUsername, PlaceholderUsername, mask: false);
        private void txtUsername_Leave(object sender, EventArgs e)   => RestorePlaceholder(txtUsername, PlaceholderUsername, mask: false);

        // Password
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

        // Confirm
        private void txtConfirm_Enter(object sender, EventArgs e)
        {
            if (txtConfirm.Text == PlaceholderConfirm)
            {
                txtConfirm.Text                  = string.Empty;
                txtConfirm.ForeColor             = System.Drawing.Color.Black;
                txtConfirm.UseSystemPasswordChar = true;
            }
        }
        private void txtConfirm_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirm.Text))
            {
                txtConfirm.UseSystemPasswordChar = false;
                txtConfirm.Text                  = PlaceholderConfirm;
                txtConfirm.ForeColor             = System.Drawing.Color.Gray;
            }
        }

        private static void ClearPlaceholder(TextBox tb, string placeholder, bool mask)
        {
            if (tb.Text == placeholder)
            {
                tb.Text      = string.Empty;
                tb.ForeColor = System.Drawing.Color.Black;
                if (mask) tb.UseSystemPasswordChar = true;
            }
        }

        private static void RestorePlaceholder(TextBox tb, string placeholder, bool mask)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                if (mask) tb.UseSystemPasswordChar = false;
                tb.Text      = placeholder;
                tb.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private static void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
