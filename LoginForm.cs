using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using GSP_Hostel_Management.Properties;
using System.Configuration;

namespace GSP_Hostel_Management
{
    public partial class LoginForm : Form
    {
        // Panels ke liye variables
        private Panel centerPanel;
        private Panel loginPanel;
        private Panel forgetPasswordPanel;
        private Button btnWarden;
        private Button btnAdmin;
        private string currentRole = "Warden"; // Default role
        private string connectionString;

        // Password Toggle Controls ke liye variables
        private TextBox txtPassword;
        private TextBox txtNewPass;
        private TextBox txtConfirm;
        private Button btnTogglePassword;
        private Button btnToggleNewPass;
        private Button btnToggleConfirmPass;
        private bool isPasswordVisible = false;
        private bool isNewPassVisible = false;
        private bool isConfirmPassVisible = false;

        public LoginForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;

            // DATABASE CONNECTION: App.config se connection string le rahe hain
            connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

            CreateLoginPage();
        }

        // ==================== ROUNDED PANEL CLASS ====================
        private class RoundedPanel : Panel
        {
            private int _radius = 40;
            public int Radius
            {
                get { return _radius; }
                set { _radius = value; Invalidate(); }
            }

            public RoundedPanel()
            {
                this.BackColor = Color.White;
                this.ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                GraphicsPath path = new GraphicsPath();
                Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);

                path.AddArc(rect.X, rect.Y, _radius, _radius, 180, 90);
                path.AddArc(rect.X + rect.Width - _radius, rect.Y, _radius, _radius, 270, 90);
                path.AddArc(rect.X + rect.Width - _radius, rect.Y + rect.Height - _radius, _radius, _radius, 0, 90);
                path.AddArc(rect.X, rect.Y + rect.Height - _radius, _radius, _radius, 90, 90);
                path.CloseFigure();

                this.Region = new Region(path);

                // Optional: Draw border
                using (Pen pen = new Pen(Color.FromArgb(200, 200, 200), 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void CreateLoginPage()
        {
            // Main form properties
            this.Text = "GSP Hostel Management - Login";
            this.BackgroundImage = GSP_Hostel_Management.Properties.Resources.SSRGSP_Background;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Center Panel - Rounded corners ke saath
            centerPanel = new RoundedPanel();
            centerPanel.Size = new Size(600, 550);
            centerPanel.BackColor = Color.White;
            centerPanel.Location = new Point(
                (this.ClientSize.Width - 600) / 2,
                (this.ClientSize.Height - 550) / 2
            );
            centerPanel.Anchor = AnchorStyles.None;

            // Login Header
            Label lblLoginHere = new Label();
            lblLoginHere.Text = "LOGIN HERE";
            lblLoginHere.Font = new Font("Arial", 24, FontStyle.Bold);
            lblLoginHere.ForeColor = Color.FromArgb(0, 102, 204);
            lblLoginHere.Size = new Size(300, 50);
            lblLoginHere.Location = new Point(150, 20);
            lblLoginHere.TextAlign = ContentAlignment.MiddleCenter;

            // Role Selection Buttons Panel
            Panel rolePanel = new Panel();
            rolePanel.Size = new Size(400, 70);
            rolePanel.Location = new Point(100, 80);
            rolePanel.BackColor = Color.FromArgb(240, 240, 240);

            // Warden Button with Image
            btnWarden = new Button();
            btnWarden.Text = "WARDEN";
            btnWarden.Font = new Font("Arial", 14, FontStyle.Bold);
            btnWarden.Size = new Size(180, 60);
            btnWarden.Location = new Point(10, 5);
            btnWarden.BackColor = Color.FromArgb(0, 102, 204);
            btnWarden.ForeColor = Color.White;
            btnWarden.FlatStyle = FlatStyle.Flat;
            btnWarden.FlatAppearance.BorderSize = 2;
            btnWarden.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnWarden.ImageAlign = ContentAlignment.MiddleLeft;

            try
            {
                btnWarden.Image = GSP_Hostel_Management.Properties.Resources.Warden_login;
                btnWarden.Image = new Bitmap(btnWarden.Image, new Size(30, 30));
            }
            catch { /* Image not found - continue without image */ }

            btnWarden.ImageAlign = ContentAlignment.MiddleLeft;
            btnWarden.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnWarden.Padding = new Padding(10, 0, 0, 0);
            btnWarden.Click += new EventHandler(BtnWarden_Click);

            // Admin Button with Image
            btnAdmin = new Button();
            btnAdmin.Text = "ADMIN";
            btnAdmin.Font = new Font("Arial", 14, FontStyle.Bold);
            btnAdmin.Size = new Size(190, 60);
            btnAdmin.Location = new Point(200, 5);
            btnAdmin.BackColor = Color.Gray;
            btnAdmin.ForeColor = Color.White;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.FlatAppearance.BorderSize = 2;

            try
            {
                btnAdmin.Image = GSP_Hostel_Management.Properties.Resources.Admin_login;
                btnAdmin.Image = new Bitmap(btnAdmin.Image, new Size(30, 30));
            }
            catch { /* Image not found - continue without image */ }

            btnAdmin.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdmin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdmin.Padding = new Padding(10, 0, 0, 0);
            btnAdmin.Click += new EventHandler(BtnAdmin_Click);

            rolePanel.Controls.Add(btnWarden);
            rolePanel.Controls.Add(btnAdmin);

            // Create Login Panel
            CreateLoginPanel();

            // Create Forget Password Panel
            CreateForgetPasswordPanel();

            // Add all to center panel
            centerPanel.Controls.Add(lblLoginHere);
            centerPanel.Controls.Add(rolePanel);
            centerPanel.Controls.Add(loginPanel);
            centerPanel.Controls.Add(forgetPasswordPanel);

            // Add center panel to form
            this.Controls.Add(centerPanel);

            // Resize event
            this.Resize += (s, e) => {
                centerPanel.Location = new Point(
                    (this.ClientSize.Width - 600) / 2,
                    (this.ClientSize.Height - 600) / 2
                );
            };
        }

        private void CreateLoginPanel()
        {
            // Login Panel
            loginPanel = new Panel();
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(400, 340);
            loginPanel.Location = new Point(100, 160);
            loginPanel.BackColor = Color.White;
            loginPanel.BorderStyle = BorderStyle.None;
            loginPanel.Visible = true;

            // Username Label
            Label lblUsername = new Label();
            lblUsername.Text = "Username";
            lblUsername.Font = new Font("Arial", 12, FontStyle.Regular);
            lblUsername.Location = new Point(30, 10);
            lblUsername.Size = new Size(100, 25);

            // Username TextBox with Placeholder
            TextBox txtUsername = new TextBox();
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(30, 40);
            txtUsername.Size = new Size(300, 30);
            txtUsername.Font = new Font("Arial", 12);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;

            // Placeholder text - Username ke liye
            txtUsername.Text = "Enter your Username";
            txtUsername.ForeColor = Color.Gray;

            txtUsername.Enter += (sender, e) => {
                if (txtUsername.Text == "Enter your Username")
                {
                    txtUsername.Text = "";
                    txtUsername.ForeColor = Color.Black;
                }
            };

            txtUsername.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    txtUsername.Text = "Enter your Username";
                    txtUsername.ForeColor = Color.Gray;
                }
            };

            // Password Label
            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new Font("Arial", 12, FontStyle.Regular);
            lblPassword.Location = new Point(30, 80);
            lblPassword.Size = new Size(100, 25);

            // Password TextBox with Placeholder
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(30, 110);
            txtPassword.Size = new Size(300, 30);
            txtPassword.Font = new Font("Arial", 12);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            // Password field mein placeholder ke liye
            txtPassword.Text = "Enter your Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.UseSystemPasswordChar = false;

            txtPassword.Enter += (sender, e) => {
                if (txtPassword.Text == "Enter your Password")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.UseSystemPasswordChar = true;
                    isPasswordVisible = false;
                    UpdateToggleButtonIcon(btnTogglePassword, false);
                }
            };

            txtPassword.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.UseSystemPasswordChar = false;
                    txtPassword.Text = "Enter your Password";
                    txtPassword.ForeColor = Color.Gray;
                    isPasswordVisible = false;
                }
            };

            // Password Toggle Button (Eye Icon)
            btnTogglePassword = new Button();
            btnTogglePassword.Text = "👁️";
            btnTogglePassword.Font = new Font("Segoe UI", 10);
            btnTogglePassword.Size = new Size(35, 30);
            btnTogglePassword.Location = new Point(335, 110);
            btnTogglePassword.BackColor = Color.White;
            btnTogglePassword.ForeColor = Color.Gray;
            btnTogglePassword.FlatStyle = FlatStyle.Flat;
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.Cursor = Cursors.Hand;
            btnTogglePassword.Click += BtnTogglePassword_Click;

            // Login Button
            Button btnLogin = new Button();
            btnLogin.Text = "LOG IN";
            btnLogin.Font = new Font("Arial", 14, FontStyle.Bold);
            btnLogin.Size = new Size(340, 45);
            btnLogin.Location = new Point(30, 160);
            btnLogin.BackColor = Color.FromArgb(0, 102, 204);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += new EventHandler(BtnLogin_Click);

            // Clear Button
            Button btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Font = new Font("Arial", 10, FontStyle.Bold);
            btnClear.Size = new Size(100, 30);
            btnClear.Location = new Point(270, 215);
            btnClear.BackColor = Color.Gray;
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += new EventHandler(BtnClearLogin_Click);

            // Forget Password Link
            LinkLabel lnkForget = new LinkLabel();
            lnkForget.Text = "Forget Password?";
            lnkForget.Font = new Font("Arial", 10, FontStyle.Regular);
            lnkForget.Location = new Point(30, 220);
            lnkForget.Size = new Size(150, 25);
            lnkForget.LinkColor = Color.FromArgb(0, 102, 204);
            lnkForget.Click += new EventHandler(LnkForget_Click);

            // Exit Button
            Button btnExit = new Button();
            btnExit.Text = "Exit";
            btnExit.Font = new Font("Arial", 10, FontStyle.Bold);
            btnExit.Size = new Size(100, 30);
            btnExit.Location = new Point(270, 260);
            btnExit.BackColor = Color.Red;
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (sender, e) =>
            {
                Application.Exit();
            };

            // Controls add to login panel
            loginPanel.Controls.Add(lblUsername);
            loginPanel.Controls.Add(txtUsername);
            loginPanel.Controls.Add(lblPassword);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(btnTogglePassword);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(lnkForget);
            loginPanel.Controls.Add(btnExit);
        }

        private void CreateForgetPasswordPanel()
        {
            // Forget Password Panel
            forgetPasswordPanel = new Panel();
            forgetPasswordPanel.Name = "forgetPasswordPanel";
            forgetPasswordPanel.Size = new Size(400, 420);
            forgetPasswordPanel.Location = new Point(100, 140);
            forgetPasswordPanel.BackColor = Color.White;
            forgetPasswordPanel.BorderStyle = BorderStyle.None;
            forgetPasswordPanel.Visible = false;

            // Back to Login Link
            LinkLabel lnkBack = new LinkLabel();
            lnkBack.Text = "← Back to Login";
            lnkBack.Font = new Font("Arial", 10, FontStyle.Regular);
            lnkBack.Location = new Point(30, 10);
            lnkBack.Size = new Size(100, 25);
            lnkBack.LinkColor = Color.FromArgb(0, 102, 204);
            lnkBack.Click += new EventHandler(LnkBack_Click);

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "RESET PASSWORD";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.Size = new Size(300, 35);
            lblTitle.Location = new Point(50, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Info Label
            Label lblInfo = new Label();
            lblInfo.Text = "Enter your Email or Mobile Number to reset password";
            lblInfo.Font = new Font("Arial", 10, FontStyle.Italic);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Size = new Size(350, 40);
            lblInfo.Location = new Point(25, 70);
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;

            // Email/Mobile Label
            Label lblFPUsername = new Label();
            lblFPUsername.Text = "Email or Mobile:";
            lblFPUsername.Font = new Font("Arial", 11);
            lblFPUsername.Location = new Point(30, 120);
            lblFPUsername.Size = new Size(120, 25);

            // Email/Mobile TextBox with Placeholder
            TextBox txtFPUsername = new TextBox();
            txtFPUsername.Name = "txtFPUsername";
            txtFPUsername.Location = new Point(160, 120);
            txtFPUsername.Size = new Size(210, 30);
            txtFPUsername.Font = new Font("Arial", 11);
            txtFPUsername.BorderStyle = BorderStyle.FixedSingle;

            // Placeholder text
            txtFPUsername.Text = "Enter email or mobile";
            txtFPUsername.ForeColor = Color.Gray;

            txtFPUsername.Enter += (sender, e) => {
                if (txtFPUsername.Text == "Enter email or mobile")
                {
                    txtFPUsername.Text = "";
                    txtFPUsername.ForeColor = Color.Black;
                }
            };

            txtFPUsername.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtFPUsername.Text))
                {
                    txtFPUsername.Text = "Enter email or mobile";
                    txtFPUsername.ForeColor = Color.Gray;
                }
            };

            // New Password Label
            Label lblNewPass = new Label();
            lblNewPass.Text = "New Password:";
            lblNewPass.Font = new Font("Arial", 11);
            lblNewPass.Location = new Point(30, 170);
            lblNewPass.Size = new Size(110, 25);

            // New Password TextBox with Placeholder
            txtNewPass = new TextBox();
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Location = new Point(160, 170);
            txtNewPass.Size = new Size(180, 30);
            txtNewPass.Font = new Font("Arial", 11);
            txtNewPass.BorderStyle = BorderStyle.FixedSingle;

            // Placeholder for new password
            txtNewPass.Text = "Enter new password";
            txtNewPass.ForeColor = Color.Gray;
            txtNewPass.UseSystemPasswordChar = false;

            txtNewPass.Enter += (sender, e) => {
                if (txtNewPass.Text == "Enter new password")
                {
                    txtNewPass.Text = "";
                    txtNewPass.ForeColor = Color.Black;
                    txtNewPass.UseSystemPasswordChar = true;
                    isNewPassVisible = false;
                    UpdateToggleButtonIcon(btnToggleNewPass, false);
                }
            };

            txtNewPass.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtNewPass.Text))
                {
                    txtNewPass.UseSystemPasswordChar = false;
                    txtNewPass.Text = "Enter new password";
                    txtNewPass.ForeColor = Color.Gray;
                    isNewPassVisible = false;
                }
            };

            // Toggle Button for New Password
            btnToggleNewPass = new Button();
            btnToggleNewPass.Text = "👁️";
            btnToggleNewPass.Font = new Font("Segoe UI", 10);
            btnToggleNewPass.Size = new Size(35, 30);
            btnToggleNewPass.Location = new Point(345, 170);
            btnToggleNewPass.BackColor = Color.White;
            btnToggleNewPass.ForeColor = Color.Gray;
            btnToggleNewPass.FlatStyle = FlatStyle.Flat;
            btnToggleNewPass.FlatAppearance.BorderSize = 0;
            btnToggleNewPass.Cursor = Cursors.Hand;
            btnToggleNewPass.Click += BtnToggleNewPass_Click;

            // Confirm Password Label
            Label lblConfirm = new Label();
            lblConfirm.Text = "Confirm Password:";
            lblConfirm.Font = new Font("Arial", 11);
            lblConfirm.Location = new Point(30, 220);
            lblConfirm.Size = new Size(120, 25);

            // Confirm Password TextBox with Placeholder
            txtConfirm = new TextBox();
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Location = new Point(160, 220);
            txtConfirm.Size = new Size(180, 30);
            txtConfirm.Font = new Font("Arial", 11);
            txtConfirm.BorderStyle = BorderStyle.FixedSingle;

            // Placeholder for confirm password
            txtConfirm.Text = "Confirm new password";
            txtConfirm.ForeColor = Color.Gray;
            txtConfirm.UseSystemPasswordChar = false;

            txtConfirm.Enter += (sender, e) => {
                if (txtConfirm.Text == "Confirm new password")
                {
                    txtConfirm.Text = "";
                    txtConfirm.ForeColor = Color.Black;
                    txtConfirm.UseSystemPasswordChar = true;
                    isConfirmPassVisible = false;
                    UpdateToggleButtonIcon(btnToggleConfirmPass, false);
                }
            };

            txtConfirm.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtConfirm.Text))
                {
                    txtConfirm.UseSystemPasswordChar = false;
                    txtConfirm.Text = "Confirm new password";
                    txtConfirm.ForeColor = Color.Gray;
                    isConfirmPassVisible = false;
                }
            };

            // Toggle Button for Confirm Password
            btnToggleConfirmPass = new Button();
            btnToggleConfirmPass.Text = "👁️";
            btnToggleConfirmPass.Font = new Font("Segoe UI", 10);
            btnToggleConfirmPass.Size = new Size(35, 30);
            btnToggleConfirmPass.Location = new Point(345, 220);
            btnToggleConfirmPass.BackColor = Color.White;
            btnToggleConfirmPass.ForeColor = Color.Gray;
            btnToggleConfirmPass.FlatStyle = FlatStyle.Flat;
            btnToggleConfirmPass.FlatAppearance.BorderSize = 0;
            btnToggleConfirmPass.Cursor = Cursors.Hand;
            btnToggleConfirmPass.Click += BtnToggleConfirmPass_Click;

            // Reset Button
            Button btnReset = new Button();
            btnReset.Text = "Reset Password";
            btnReset.Font = new Font("Arial", 12, FontStyle.Bold);
            btnReset.Size = new Size(150, 40);
            btnReset.Location = new Point(70, 280);
            btnReset.BackColor = Color.FromArgb(0, 102, 204);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += new EventHandler(BtnReset_Click);

            // Clear Button for Forget Panel
            Button btnClearForget = new Button();
            btnClearForget.Text = "Clear";
            btnClearForget.Font = new Font("Arial", 10, FontStyle.Bold);
            btnClearForget.Size = new Size(100, 40);
            btnClearForget.Location = new Point(230, 280);
            btnClearForget.BackColor = Color.Gray;
            btnClearForget.ForeColor = Color.White;
            btnClearForget.FlatStyle = FlatStyle.Flat;
            btnClearForget.FlatAppearance.BorderSize = 0;
            btnClearForget.Click += new EventHandler(BtnClearForget_Click);

            // Add all controls to forget panel
            forgetPasswordPanel.Controls.Add(lnkBack);
            forgetPasswordPanel.Controls.Add(lblTitle);
            forgetPasswordPanel.Controls.Add(lblInfo);
            forgetPasswordPanel.Controls.Add(lblFPUsername);
            forgetPasswordPanel.Controls.Add(txtFPUsername);
            forgetPasswordPanel.Controls.Add(lblNewPass);
            forgetPasswordPanel.Controls.Add(txtNewPass);
            forgetPasswordPanel.Controls.Add(btnToggleNewPass);
            forgetPasswordPanel.Controls.Add(lblConfirm);
            forgetPasswordPanel.Controls.Add(txtConfirm);
            forgetPasswordPanel.Controls.Add(btnToggleConfirmPass);
            forgetPasswordPanel.Controls.Add(btnReset);
            forgetPasswordPanel.Controls.Add(btnClearForget);
        }

        // ==================== PASSWORD TOGGLE METHODS ====================
        private void BtnTogglePassword_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            if (isPasswordVisible)
            {
                txtPassword.UseSystemPasswordChar = false;
                btnTogglePassword.Text = "🙈";
                btnTogglePassword.ForeColor = Color.FromArgb(0, 102, 204);
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                btnTogglePassword.Text = "👁️";
                btnTogglePassword.ForeColor = Color.Gray;
            }
        }

        private void BtnToggleNewPass_Click(object sender, EventArgs e)
        {
            isNewPassVisible = !isNewPassVisible;
            if (isNewPassVisible)
            {
                txtNewPass.UseSystemPasswordChar = false;
                btnToggleNewPass.Text = "🙈";
                btnToggleNewPass.ForeColor = Color.FromArgb(0, 102, 204);
            }
            else
            {
                txtNewPass.UseSystemPasswordChar = true;
                btnToggleNewPass.Text = "👁️";
                btnToggleNewPass.ForeColor = Color.Gray;
            }
        }

        private void BtnToggleConfirmPass_Click(object sender, EventArgs e)
        {
            isConfirmPassVisible = !isConfirmPassVisible;
            if (isConfirmPassVisible)
            {
                txtConfirm.UseSystemPasswordChar = false;
                btnToggleConfirmPass.Text = "🙈";
                btnToggleConfirmPass.ForeColor = Color.FromArgb(0, 102, 204);
            }
            else
            {
                txtConfirm.UseSystemPasswordChar = true;
                btnToggleConfirmPass.Text = "👁️";
                btnToggleConfirmPass.ForeColor = Color.Gray;
            }
        }

        private void UpdateToggleButtonIcon(Button btn, bool isVisible)
        {
            if (isVisible)
            {
                btn.Text = "🙈";
                btn.ForeColor = Color.FromArgb(0, 102, 204);
            }
            else
            {
                btn.Text = "👁️";
                btn.ForeColor = Color.Gray;
            }
        }

        // ==================== VALIDATION METHODS ====================
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        private bool IsValidMobile(string mobile)
        {
            string pattern = @"^\d{10}$";
            return Regex.IsMatch(mobile, pattern);
        }

        // ==================== CLEAR METHODS ====================
        private void ClearLoginFields()
        {
            if (loginPanel.Controls.ContainsKey("txtUsername"))
            {
                TextBox txtUser = (TextBox)loginPanel.Controls["txtUsername"];
                txtUser.Text = "Enter your Username";
                txtUser.ForeColor = Color.Gray;
            }
            txtPassword.Text = "Enter your Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.UseSystemPasswordChar = false;
            isPasswordVisible = false;
            btnTogglePassword.Text = "👁️";
            btnTogglePassword.ForeColor = Color.Gray;
        }

        private void ClearForgetFields()
        {
            if (forgetPasswordPanel.Controls.ContainsKey("txtFPUsername"))
            {
                TextBox txtFPUsername = (TextBox)forgetPasswordPanel.Controls["txtFPUsername"];
                txtFPUsername.Text = "Enter email or mobile";
                txtFPUsername.ForeColor = Color.Gray;
            }
            txtNewPass.Text = "Enter new password";
            txtNewPass.ForeColor = Color.Gray;
            txtNewPass.UseSystemPasswordChar = false;
            isNewPassVisible = false;
            btnToggleNewPass.Text = "👁️";
            btnToggleNewPass.ForeColor = Color.Gray;

            txtConfirm.Text = "Confirm new password";
            txtConfirm.ForeColor = Color.Gray;
            txtConfirm.UseSystemPasswordChar = false;
            isConfirmPassVisible = false;
            btnToggleConfirmPass.Text = "👁️";
            btnToggleConfirmPass.ForeColor = Color.Gray;
        }

        // ==================== BUTTON CLICK EVENTS ====================
        private void BtnWarden_Click(object sender, EventArgs e)
        {
            currentRole = "WARDEN";

            btnWarden.BackColor = Color.FromArgb(0, 102, 204);
            btnAdmin.BackColor = Color.Gray;

            forgetPasswordPanel.Visible = false;
            forgetPasswordPanel.Enabled = true;
            loginPanel.Visible = true;

            ClearLoginFields();
            this.Text = "GSP Hostel Management - WARDEN Login";
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            currentRole = "ADMIN";

            btnAdmin.BackColor = Color.FromArgb(0, 102, 204);
            btnWarden.BackColor = Color.Gray;

            forgetPasswordPanel.Visible = false;
            forgetPasswordPanel.Enabled = false;
            loginPanel.Visible = true;

            ClearLoginFields();
            this.Text = "GSP Hostel Management - ADMIN Login";
        }

        private void BtnClearLogin_Click(object sender, EventArgs e)
        {
            ClearLoginFields();
        }

        private void BtnClearForget_Click(object sender, EventArgs e)
        {
            ClearForgetFields();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(connectionString))
                {
                    MessageBox.Show("Database connection string is not configured!",
                        "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(currentRole))
                {
                    MessageBox.Show("Please select a role (Warden or Admin)!", "Role Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TextBox txtUser = (TextBox)loginPanel.Controls["txtUsername"];

                string username = txtUser.Text == "Enter your Username" ? "" : txtUser.Text;
                string password = txtPassword.Text == "Enter your Password" ? "" : txtPassword.Text;

                // VALIDATION
                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Please enter username!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUser.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter password!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (currentRole == "ADMIN")
                    {
                        string adminQuery = @"SELECT * FROM Admin 
                                            WHERE Username = @Username 
                                            AND Password = @Password AND Role = 'Admin'";

                        using (SqlCommand cmd = new SqlCommand(adminQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string userName = reader["Admin_Name"].ToString();
                                    string userEmail = reader["Email"].ToString();
                                    string userMobile = reader["Mobile_Number"].ToString();
                                    string userRole = reader["Role"].ToString();

                                    MessageBox.Show($"Welcome {userName}!\nLogin Successful as {userRole}!",
                                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    ClearLoginFields();

                                    Student_Dashboard admin = new Student_Dashboard(userName, "Admin");
                                    admin.Show();
                                    this.Hide();

                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Invalid username or password for Admin!", "Login Failed",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    else if (currentRole == "WARDEN")
                    {
                        string wardenQuery = @"SELECT * FROM Warden 
                                              WHERE Username = @Username 
                                              AND Password = @Password AND Role = 'Warden'";

                        using (SqlCommand cmd = new SqlCommand(wardenQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string userName = reader["Warden_Name"].ToString();
                                    string userEmail = reader["Email"].ToString();
                                    string userMobile = reader["Mobile_Number"].ToString();
                                    string userRole = reader["Role"].ToString();

                                    MessageBox.Show($"Welcome {userName}!\nLogin Successful as {userRole}!",
                                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    ClearLoginFields();

                                    Student_Dashboard warden = new Student_Dashboard(userName, "Warden");
                                    warden.Show();
                                    this.Hide();

                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Invalid username or password for Warden!", "Login Failed",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LnkForget_Click(object sender, EventArgs e)
        {
            loginPanel.Visible = false;
            forgetPasswordPanel.Visible = true;
            ClearForgetFields();
        }

        private void LnkBack_Click(object sender, EventArgs e)
        {
            forgetPasswordPanel.Visible = false;
            loginPanel.Visible = true;
            ClearLoginFields();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox txtFPUsername = (TextBox)forgetPasswordPanel.Controls["txtFPUsername"];

                string emailOrMobile = txtFPUsername.Text == "Enter email or mobile" ? "" : txtFPUsername.Text;
                string newPassword = txtNewPass.Text == "Enter new password" ? "" : txtNewPass.Text;
                string confirmPassword = txtConfirm.Text == "Confirm new password" ? "" : txtConfirm.Text;

                // Validation
                if (string.IsNullOrEmpty(emailOrMobile))
                {
                    MessageBox.Show("Please enter email or mobile number!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFPUsername.Focus();
                    return;
                }

                if (!IsValidEmail(emailOrMobile) && !IsValidMobile(emailOrMobile))
                {
                    MessageBox.Show("Please enter a valid email or 10-digit mobile number!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFPUsername.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(newPassword))
                {
                    MessageBox.Show("Please enter new password!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPass.Focus();
                    return;
                }

                if (newPassword.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters long!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPass.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(confirmPassword))
                {
                    MessageBox.Show("Please confirm password!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirm.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New password and confirm password do not match!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirm.Focus();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check karein ki email ya mobile kis table mein exist karta hai
                    string checkQuery = @"SELECT 
                                            CASE 
                                                WHEN EXISTS (SELECT 1 FROM Warden WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile) THEN 'Warden'
                                                WHEN EXISTS (SELECT 1 FROM Admin WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile) THEN 'Admin'
                                                ELSE NULL 
                                            END AS TableName";

                    string tableName = "";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@EmailOrMobile", emailOrMobile);
                        object result = checkCmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Email or Mobile number not found in database!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        tableName = result.ToString();
                    }

                    // Password update karein
                    string updateQuery = "";

                    if (tableName == "Warden")
                    {
                        updateQuery = "UPDATE Warden SET Password = @Password WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile";
                    }
                    else if (tableName == "Admin")
                    {
                        updateQuery = "UPDATE Admin SET Password = @Password WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile";
                    }

                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@Password", newPassword);
                        updateCmd.Parameters.AddWithValue("@EmailOrMobile", emailOrMobile);

                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Password reset successfully! You can now login with new password.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            forgetPasswordPanel.Visible = false;
                            loginPanel.Visible = true;
                            ClearLoginFields();
                        }
                        else
                        {
                            MessageBox.Show("Password reset failed! Please try again.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}