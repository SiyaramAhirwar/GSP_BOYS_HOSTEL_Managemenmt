using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GSP_Hostel_Management
{
    public partial class Setting1 : Form
    {
        // Main Tab Control
        private TabControl mainTabControl;
        private TabPage wardenTabPage;
        private TabPage adminTabPage;

        // Warden Tab Controls
        private DataGridView wardenGridView;
        private TextBox txtWardenSearch;
        private Button btnAddWarden;
        private Panel wardenAddEditPanel;

        // Admin Tab Controls
        private DataGridView adminGridView;
        private TextBox txtAdminSearch;
        private Button btnAddAdmin;
        private Panel adminAddEditPanel;

        // Common controls for add/edit (will be created per tab)
        private bool isEditMode = false;
        private string editingId = "";
        private string currentUserType = "";

        // Database connection
        private string connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        // Header Panel
        private Panel headerPanel;

        public Setting1()
        {
            InitializeComponent();
            SetupForm();
            this.Resize += Setting1_Resize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupForm()
        {
            this.Text = "Settings Dashboard - User Management";
            this.BackColor = Color.FromArgb(240, 240, 245);

            // Header Panel
            headerPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(this.ClientSize.Width - 20, 60),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTitle = new Label
            {
                Text = "Settings Dashboard",
                Location = new Point(20, 15),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Size = new Size(300, 35),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            headerPanel.Controls.Add(lblTitle);

            // Create Tab Control
            mainTabControl = new TabControl
            {
                Location = new Point(10, 80),
                Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 100),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Warden Tab Page
            wardenTabPage = new TabPage("👤 Warden Management");
            wardenTabPage.BackColor = Color.FromArgb(240, 240, 245);
            SetupWardenTab();

            // Admin Tab Page
            adminTabPage = new TabPage("👑 Admin Management");
            adminTabPage.BackColor = Color.FromArgb(240, 240, 245);
            SetupAdminTab();

            mainTabControl.TabPages.Add(wardenTabPage);
            mainTabControl.TabPages.Add(adminTabPage);

            this.Controls.Add(headerPanel);
            this.Controls.Add(mainTabControl);
        }

        private void SetupWardenTab()
        {
            // Search Panel
            Panel searchPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(wardenTabPage.Width - 40, 80),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblSearch = new Label
            {
                Text = "Search Warden...",
                Location = new Point(15, 10),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 20),
                ForeColor = Color.Gray
            };

            txtWardenSearch = new TextBox
            {
                Location = new Point(15, 30),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtWardenSearch.TextChanged += TxtWardenSearch_TextChanged;

            btnAddWarden = new Button
            {
                Text = "+ Add New WARDEN",
                Location = new Point(330, 28),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAddWarden.FlatAppearance.BorderSize = 0;
            btnAddWarden.Click += BtnAddWarden_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtWardenSearch);
            searchPanel.Controls.Add(btnAddWarden);

            // Warden DataGridView
            wardenGridView = new DataGridView
            {
                Location = new Point(10, 80),
                Size = new Size(wardenTabPage.Width - 20, 280),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Add columns for Warden
            wardenGridView.Columns.Add("WardenID", "Warden ID");
            wardenGridView.Columns.Add("Warden_Name", "Name");
            wardenGridView.Columns.Add("Mobile_Number", "Mobile No.");
            wardenGridView.Columns.Add("Email", "Email ID");
            wardenGridView.Columns.Add("Username", "Username");

            // Style DataGridView
            StyleDataGridView(wardenGridView);

            // Add button columns
            AddButtonColumns(wardenGridView);

            wardenGridView.CellClick += WardenGridView_CellClick;

            // Create Add/Edit Panel for Warden
            wardenAddEditPanel = CreateAddEditPanel(wardenTabPage, "Warden", "WardenID", "Warden_Name");

            // Add controls to tab page
            wardenTabPage.Controls.Add(searchPanel);
            wardenTabPage.Controls.Add(wardenGridView);
            wardenTabPage.Controls.Add(wardenAddEditPanel);

            // Load warden data
            LoadWardenData();
        }

        private void SetupAdminTab()
        {
            // Search Panel
            Panel searchPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(adminTabPage.Width - 40, 80),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblSearch = new Label
            {
                Text = "Search Admin...",
                Location = new Point(15, 10),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 20),
                ForeColor = Color.Gray
            };

            txtAdminSearch = new TextBox
            {
                Location = new Point(15, 30),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtAdminSearch.TextChanged += TxtAdminSearch_TextChanged;

            btnAddAdmin = new Button
            {
                Text = "+ Add New ADMIN",
                Location = new Point(330, 28),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAddAdmin.FlatAppearance.BorderSize = 0;
            btnAddAdmin.Click += BtnAddAdmin_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtAdminSearch);
            searchPanel.Controls.Add(btnAddAdmin);

            // Admin DataGridView
            adminGridView = new DataGridView
            {
                Location = new Point(10, 80),
                Size = new Size(adminTabPage.Width - 20, 280),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Add columns for Admin
            adminGridView.Columns.Add("AdminID", "Admin ID");
            adminGridView.Columns.Add("Admin_Name", "Name");
            adminGridView.Columns.Add("Mobile_Number", "Mobile No.");
            adminGridView.Columns.Add("Email", "Email ID");
            adminGridView.Columns.Add("Username", "Username");

            // Style DataGridView
            StyleDataGridView(adminGridView);

            // Add button columns
            AddButtonColumns(adminGridView);

            adminGridView.CellClick += AdminGridView_CellClick;

            // Create Add/Edit Panel for Admin
            adminAddEditPanel = CreateAddEditPanel(adminTabPage, "Admin", "AdminID", "Admin_Name");

            // Add controls to tab page
            adminTabPage.Controls.Add(searchPanel);
            adminTabPage.Controls.Add(adminGridView);
            adminTabPage.Controls.Add(adminAddEditPanel);

            // Load admin data
            LoadAdminData();
        }

        private void StyleDataGridView(DataGridView grid)
        {
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.DefaultCellStyle.Padding = new Padding(5);
            grid.RowTemplate.Height = 35;
            grid.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void AddButtonColumns(DataGridView grid)
        {
            DataGridViewButtonColumn selectButtonColumn = new DataGridViewButtonColumn
            {
                Name = "SelectButton",
                HeaderText = "Select",
                Text = "Select",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 80
            };
            selectButtonColumn.DefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            selectButtonColumn.DefaultCellStyle.ForeColor = Color.White;

            DataGridViewButtonColumn updateButtonColumn = new DataGridViewButtonColumn
            {
                Name = "UpdateButton",
                HeaderText = "Update",
                Text = "Update",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 80
            };
            updateButtonColumn.DefaultCellStyle.BackColor = Color.FromArgb(46, 204, 113);
            updateButtonColumn.DefaultCellStyle.ForeColor = Color.White;

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn
            {
                Name = "DeleteButton",
                HeaderText = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 80
            };
            deleteButtonColumn.DefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            deleteButtonColumn.DefaultCellStyle.ForeColor = Color.White;

            grid.Columns.Add(selectButtonColumn);
            grid.Columns.Add(updateButtonColumn);
            grid.Columns.Add(deleteButtonColumn);
        }

        private Panel CreateAddEditPanel(TabPage tabPage, string userType, string idColumn, string nameColumn)
        {
            Panel panel = new Panel
            {
                Location = new Point(10, 80),
                Size = new Size(tabPage.Width - 20, 320),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Title
            Label lblTitle = new Label
            {
                Text = $"Add New {userType}",
                Location = new Point(20, 15),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 30),
                ForeColor = Color.FromArgb(52, 73, 94),
                Name = "lblPanelTitle"
            };

            // ID Field
            Label lblId = new Label
            {
                Text = $"{userType} ID:",
                Location = new Point(20, 60),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };

            TextBox txtId = new TextBox
            {
                Location = new Point(130, 58),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 240, 240),
                ReadOnly = true,
                Name = "txtId"
            };

            // Name
            Label lblName = new Label
            {
                Text = "Full Name:",
                Location = new Point(20, 95),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };

            TextBox txtName = new TextBox
            {
                Location = new Point(130, 93),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Name = "txtName"
            };

            // Mobile
            Label lblMobile = new Label
            {
                Text = "Mobile No.:",
                Location = new Point(20, 130),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };

            TextBox txtMobile = new TextBox
            {
                Location = new Point(130, 128),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 15,
                Name = "txtMobile"
            };

            // Email
            Label lblEmail = new Label
            {
                Text = "Email ID:",
                Location = new Point(20, 165),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };

            TextBox txtEmail = new TextBox
            {
                Location = new Point(130, 163),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Name = "txtEmail"
            };

            // Username
            Label lblUsername = new Label
            {
                Text = "Username:",
                Location = new Point(350, 60),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };

            TextBox txtUsername = new TextBox
            {
                Location = new Point(450, 58),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Name = "txtUsername"
            };

            // Password
            Label lblPassword = new Label
            {
                Text = "Password:",
                Location = new Point(350, 95),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };

            TextBox txtPassword = new TextBox
            {
                Location = new Point(450, 93),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*',
                Text = "Default@123",
                Name = "txtPassword"
            };

            // Auto-generate username from email
            txtEmail.TextChanged += (s, e) => {
                if (!isEditMode && txtEmail.Text.Contains("@"))
                {
                    txtUsername.Text = txtEmail.Text.Split('@')[0];
                }
            };

            // Buttons
            Button btnSave = new Button
            {
                Text = $"Save {userType}",
                Location = new Point(350, 140),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Name = "btnSave",
                Tag = $"{userType}|{idColumn}|{nameColumn}"
            };
            btnSave.FlatAppearance.BorderSize = 0;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(490, 140),
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Name = "btnCancel"
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            // Store references in panel's Tag for easy access
            panel.Tag = new
            {
                txtId,
                txtName,
                txtMobile,
                txtEmail,
                txtUsername,
                txtPassword,
                btnSave,
                btnCancel,
                lblTitle,
                userType,
                idColumn,
                nameColumn
            };

            btnSave.Click += (s, e) => {
                var data = panel.Tag as dynamic;
                SaveUser(data.txtId, data.txtName, data.txtMobile, data.txtEmail,
                        data.txtUsername, data.txtPassword, data.userType, data.idColumn, data.nameColumn, panel);
            };

            btnCancel.Click += (s, e) => {
                panel.Visible = false;
                ShowGridView(userType);
                ClearForm(panel);
                var btn = panel.Controls.Find("btnSave", true)[0] as Button;
                btn.Text = $"Save {userType}";
                isEditMode = false;
                editingId = "";
            };

            panel.Controls.AddRange(new Control[] {
                lblTitle, lblId, txtId, lblName, txtName, lblMobile, txtMobile,
                lblEmail, txtEmail, lblUsername, txtUsername, lblPassword, txtPassword,
                btnSave, btnCancel
            });

            return panel;
        }

        private void LoadWardenData()
        {
            try
            {
                string query = "SELECT WardenID, Warden_Name, Mobile_Number, Email, Username FROM Warden ORDER BY WardenID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        wardenGridView.Rows.Clear();

                        while (reader.Read())
                        {
                            wardenGridView.Rows.Add(
                                reader["WardenID"].ToString(),
                                reader["Warden_Name"].ToString(),
                                reader["Mobile_Number"].ToString(),
                                reader["Email"].ToString(),
                                reader["Username"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading warden data: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAdminData()
        {
            try
            {
                string query = "SELECT AdminID, Admin_Name, Mobile_Number, Email, Username FROM Admin ORDER BY AdminID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        adminGridView.Rows.Clear();

                        while (reader.Read())
                        {
                            adminGridView.Rows.Add(
                                reader["AdminID"].ToString(),
                                reader["Admin_Name"].ToString(),
                                reader["Mobile_Number"].ToString(),
                                reader["Email"].ToString(),
                                reader["Username"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading admin data: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WardenGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string id = wardenGridView.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
                string name = wardenGridView.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
                string mobile = wardenGridView.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
                string email = wardenGridView.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "";
                string username = wardenGridView.Rows[e.RowIndex].Cells[4].Value?.ToString() ?? "";

                if (e.ColumnIndex == wardenGridView.Columns["SelectButton"].Index ||
                    e.ColumnIndex == wardenGridView.Columns["UpdateButton"].Index)
                {
                    isEditMode = true;
                    editingId = id;
                    currentUserType = "Warden";

                    PopulateFormForEdit(wardenAddEditPanel, id, name, mobile, email, username, "Warden");
                    wardenAddEditPanel.Visible = true;
                    wardenGridView.Visible = false;

                    var btn = wardenAddEditPanel.Controls.Find("btnSave", true)[0] as Button;
                    btn.Text = "Update Warden";

                    var lblTitle = wardenAddEditPanel.Controls.Find("lblPanelTitle", true)[0] as Label;
                    lblTitle.Text = "Edit Warden";
                }
                else if (e.ColumnIndex == wardenGridView.Columns["DeleteButton"].Index)
                {
                    DialogResult result = MessageBox.Show($"Are you sure you want to delete {name}?",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        DeleteUserFromDatabase(id, "Warden", "WardenID");
                    }
                }
            }
        }

        private void AdminGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string id = adminGridView.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
                string name = adminGridView.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
                string mobile = adminGridView.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
                string email = adminGridView.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "";
                string username = adminGridView.Rows[e.RowIndex].Cells[4].Value?.ToString() ?? "";

                if (e.ColumnIndex == adminGridView.Columns["SelectButton"].Index ||
                    e.ColumnIndex == adminGridView.Columns["UpdateButton"].Index)
                {
                    isEditMode = true;
                    editingId = id;
                    currentUserType = "Admin";

                    PopulateFormForEdit(adminAddEditPanel, id, name, mobile, email, username, "Admin");
                    adminAddEditPanel.Visible = true;
                    adminGridView.Visible = false;

                    var btn = adminAddEditPanel.Controls.Find("btnSave", true)[0] as Button;
                    btn.Text = "Update Admin";

                    var lblTitle = adminAddEditPanel.Controls.Find("lblPanelTitle", true)[0] as Label;
                    lblTitle.Text = "Edit Admin";
                }
                else if (e.ColumnIndex == adminGridView.Columns["DeleteButton"].Index)
                {
                    DialogResult result = MessageBox.Show($"Are you sure you want to delete {name}?",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        DeleteUserFromDatabase(id, "Admin", "AdminID");
                    }
                }
            }
        }

        private void PopulateFormForEdit(Panel panel, string id, string name, string mobile, string email, string username, string userType)
        {
            TextBox txtId = panel.Controls.Find("txtId", true)[0] as TextBox;
            TextBox txtName = panel.Controls.Find("txtName", true)[0] as TextBox;
            TextBox txtMobile = panel.Controls.Find("txtMobile", true)[0] as TextBox;
            TextBox txtEmail = panel.Controls.Find("txtEmail", true)[0] as TextBox;
            TextBox txtUsername = panel.Controls.Find("txtUsername", true)[0] as TextBox;
            TextBox txtPassword = panel.Controls.Find("txtPassword", true)[0] as TextBox;

            txtId.Text = id;
            txtName.Text = name;
            txtMobile.Text = mobile;
            txtEmail.Text = email;
            txtUsername.Text = username;
            txtPassword.Text = "********";
        }

        private void SaveUser(TextBox txtId, TextBox txtName, TextBox txtMobile, TextBox txtEmail,
                             TextBox txtUsername, TextBox txtPassword, string userType, string idColumn, string nameColumn, Panel panel)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter name", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMobile.Text))
            {
                MessageBox.Show("Please enter mobile number", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMobile.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter valid email address", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter username", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Password validation for new user
            if (!isEditMode && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter password", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (!isEditMode && txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string password = txtPassword.Text;

            // Agar edit mode mein password "********" hai toh mat change karo
            if (isEditMode && password == "********")
            {
                password = ""; // Empty means don't update password
            }

            if (!isEditMode)
            {
                AddUserToDatabase(txtName.Text, txtMobile.Text, txtEmail.Text,
                                 txtUsername.Text, password, userType, nameColumn);
            }
            else
            {
                UpdateUserInDatabase(editingId, txtName.Text, txtMobile.Text, txtEmail.Text,
                                    txtUsername.Text, password, userType, idColumn, nameColumn);
            }

            panel.Visible = false;
            ShowGridView(userType);
            ClearForm(panel);

            var btn = panel.Controls.Find("btnSave", true)[0] as Button;
            btn.Text = $"Save {userType}";
            isEditMode = false;
            editingId = "";
        }

        private void AddUserToDatabase(string name, string mobile, string email, string username, string password, string userType, string nameColumn)
        {
            try
            {
                string tableName = userType;
                string query = $@"INSERT INTO {tableName} ({nameColumn}, Mobile_Number, Email, Username, Password, Role) 
                               VALUES (@Name, @MobileNumber, @Email, @Username, @Password, @Role);
                               SELECT SCOPE_IDENTITY();";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name.Trim());
                        cmd.Parameters.AddWithValue("@MobileNumber", mobile.Trim());
                        cmd.Parameters.AddWithValue("@Email", email.Trim());
                        cmd.Parameters.AddWithValue("@Username", username.Trim());
                        cmd.Parameters.AddWithValue("@Password", password.Trim());
                        cmd.Parameters.AddWithValue("@Role", userType);

                        conn.Open();
                        int newId = Convert.ToInt32(cmd.ExecuteScalar());

                        if (newId > 0)
                        {
                            MessageBox.Show($"{userType} added successfully! ID: {newId}", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (userType == "Warden")
                                LoadWardenData();
                            else
                                LoadAdminData();
                        }
                        else
                        {
                            MessageBox.Show($"Failed to add {userType}!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Username, Email, or Mobile Number already exists!", "Duplicate Entry",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding {userType}: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== FIXED: UpdateUserInDatabase with Password Support ====================
        private void UpdateUserInDatabase(string id, string name, string mobile, string email, string username, string password, string userType, string idColumn, string nameColumn)
        {
            try
            {
                string tableName = userType;

                string query;

                // Check if password needs to be updated
                // Agar password "********" nahi hai aur empty nahi hai toh update karo
                bool updatePassword = !string.IsNullOrEmpty(password) && password != "********";

                if (updatePassword)
                {
                    // Password bhi update karo
                    query = $@"UPDATE {tableName} 
                               SET {nameColumn} = @Name, 
                                   Mobile_Number = @MobileNumber, 
                                   Email = @Email, 
                                   Username = @Username,
                                   Password = @Password
                               WHERE {idColumn} = @ID";
                }
                else
                {
                    // Sirf basic details update karo, password mat badlo
                    query = $@"UPDATE {tableName} 
                               SET {nameColumn} = @Name, 
                                   Mobile_Number = @MobileNumber, 
                                   Email = @Email, 
                                   Username = @Username
                               WHERE {idColumn} = @ID";
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@Name", name.Trim());
                        cmd.Parameters.AddWithValue("@MobileNumber", mobile.Trim());
                        cmd.Parameters.AddWithValue("@Email", email.Trim());
                        cmd.Parameters.AddWithValue("@Username", username.Trim());

                        if (updatePassword)
                        {
                            cmd.Parameters.AddWithValue("@Password", password.Trim());
                        }

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"{userType} updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (userType == "Warden")
                                LoadWardenData();
                            else
                                LoadAdminData();
                        }
                        else
                        {
                            MessageBox.Show($"Failed to update {userType}!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Username, Email, or Mobile Number already exists!", "Duplicate Entry",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating {userType}: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteUserFromDatabase(string id, string userType, string idColumn)
        {
            try
            {
                string tableName = userType;
                string query = $"DELETE FROM {tableName} WHERE {idColumn} = @ID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"{userType} deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (userType == "Warden")
                                LoadWardenData();
                            else
                                LoadAdminData();
                        }
                        else
                        {
                            MessageBox.Show($"Failed to delete {userType}!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting {userType}: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtWardenSearch_TextChanged(object sender, EventArgs e)
        {
            FilterGridView(wardenGridView, txtWardenSearch.Text);
        }

        private void TxtAdminSearch_TextChanged(object sender, EventArgs e)
        {
            FilterGridView(adminGridView, txtAdminSearch.Text);
        }

        private void FilterGridView(DataGridView grid, string searchTerm)
        {
            searchTerm = searchTerm.ToLower();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    row.Visible = true;
                }
                return;
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                bool visible = false;
                if (row.Cells[1].Value != null)
                {
                    string name = row.Cells[1].Value.ToString().ToLower();
                    string id = row.Cells[0].Value.ToString().ToLower();
                    string email = row.Cells[3].Value.ToString().ToLower();

                    visible = name.Contains(searchTerm) || id.Contains(searchTerm) || email.Contains(searchTerm);
                }
                row.Visible = visible;
            }
        }

        private void BtnAddWarden_Click(object sender, EventArgs e)
        {
            isEditMode = false;
            editingId = "";
            currentUserType = "Warden";

            ClearForm(wardenAddEditPanel);

            TextBox txtId = wardenAddEditPanel.Controls.Find("txtId", true)[0] as TextBox;
            txtId.Text = "Auto-generated";

            var btn = wardenAddEditPanel.Controls.Find("btnSave", true)[0] as Button;
            btn.Text = "Save Warden";

            var lblTitle = wardenAddEditPanel.Controls.Find("lblPanelTitle", true)[0] as Label;
            lblTitle.Text = "Add New Warden";

            wardenAddEditPanel.Visible = true;
            wardenGridView.Visible = false;
        }

        private void BtnAddAdmin_Click(object sender, EventArgs e)
        {
            isEditMode = false;
            editingId = "";
            currentUserType = "Admin";

            ClearForm(adminAddEditPanel);

            TextBox txtId = adminAddEditPanel.Controls.Find("txtId", true)[0] as TextBox;
            txtId.Text = "Auto-generated";

            var btn = adminAddEditPanel.Controls.Find("btnSave", true)[0] as Button;
            btn.Text = "Save Admin";

            var lblTitle = adminAddEditPanel.Controls.Find("lblPanelTitle", true)[0] as Label;
            lblTitle.Text = "Add New Admin";

            adminAddEditPanel.Visible = true;
            adminGridView.Visible = false;
        }

        private void ShowGridView(string userType)
        {
            if (userType == "Warden")
            {
                wardenGridView.Visible = true;
                // Show search panel
                foreach (Control ctrl in wardenTabPage.Controls)
                {
                    if (ctrl is Panel panel && panel.Controls.Contains(txtWardenSearch))
                    {
                        panel.Visible = true;
                        break;
                    }
                }
            }
            else
            {
                adminGridView.Visible = true;
                foreach (Control ctrl in adminTabPage.Controls)
                {
                    if (ctrl is Panel panel && panel.Controls.Contains(txtAdminSearch))
                    {
                        panel.Visible = true;
                        break;
                    }
                }
            }
        }

        private void ClearForm(Panel panel)
        {
            TextBox txtName = panel.Controls.Find("txtName", true)[0] as TextBox;
            TextBox txtMobile = panel.Controls.Find("txtMobile", true)[0] as TextBox;
            TextBox txtEmail = panel.Controls.Find("txtEmail", true)[0] as TextBox;
            TextBox txtUsername = panel.Controls.Find("txtUsername", true)[0] as TextBox;
            TextBox txtPassword = panel.Controls.Find("txtPassword", true)[0] as TextBox;

            txtName.Text = "";
            txtMobile.Text = "";
            txtEmail.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "Default@123";
        }

        private void Setting1_Resize(object sender, EventArgs e)
        {
            headerPanel.Width = this.ClientSize.Width - 20;
            mainTabControl.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 100);

            // Update warden tab controls
            foreach (Control ctrl in wardenTabPage.Controls)
            {
                if (ctrl is Panel panel && panel.BackColor == Color.White && panel != wardenAddEditPanel)
                {
                    panel.Width = wardenTabPage.Width - 20;
                }
                else if (ctrl is DataGridView grid)
                {
                    grid.Width = wardenTabPage.Width - 20;
                }
            }

            // Update admin tab controls
            foreach (Control ctrl in adminTabPage.Controls)
            {
                if (ctrl is Panel panel && panel.BackColor == Color.White && panel != adminAddEditPanel)
                {
                    panel.Width = adminTabPage.Width - 20;
                }
                else if (ctrl is DataGridView grid)
                {
                    grid.Width = adminTabPage.Width - 20;
                }
            }

            // Update add/edit panels
            if (wardenAddEditPanel != null && wardenAddEditPanel.Visible)
            {
                wardenAddEditPanel.Width = wardenTabPage.Width - 20;
            }

            if (adminAddEditPanel != null && adminAddEditPanel.Visible)
            {
                adminAddEditPanel.Width = adminTabPage.Width - 20;
            }
        }
    }
}