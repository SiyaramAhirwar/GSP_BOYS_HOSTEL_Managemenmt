using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace GSP_Hostel_Management
{
    public partial class Complaints : Form
    {
        // Database connection string
        private string connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        // UI Controls
        private Panel headerPanel;
        private Panel statsPanel;
        private Panel searchPanel;
        private DataGridView dataGridView;
        private TextBox txtSearch;
        private Button btnResolve;
        private Button btnPending;
        private Button btnRefresh;
        private Button btnViewDetails;
        private Label lblComplaintsTitle;
        private ComboBox cmbFilterStatus;

        // Statistics Labels
        private Label lblTotalComplaints;
        private Label lblPendingComplaints;
        private Label lblResolvedComplaints;
        private Label lblUrgentComplaints;

        // Complaint Form Controls (for adding new complaint)
        private GroupBox grpAddComplaint;
        private ComboBox cmbStudent;
        private ComboBox cmbComplaintType;
        private TextBox txtDescription;
        private ComboBox cmbPriority;
        private Button btnSaveComplaint;
        private Button btnCancelComplaint;
        private Button btnAddComplaint;

        public Complaints()
        {
            InitializeComponent();
            SetupForm();
            LoadComplaints();
            LoadStudents();
            this.Resize += Complaints_Resize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupForm()
        {
            this.Text = "Complaints Dashboard";
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Padding = new Padding(10);

            // Header Panel
            headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(this.ClientSize.Width, 70),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTitle = new Label
            {
                Text = "📢 Complaints Dashboard",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Size = new Size(400, 40),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            headerPanel.Controls.Add(lblTitle);

            // Stats Panel
            statsPanel = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(this.ClientSize.Width, 110),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            CreateStatCards();

            // Add Complaint Button (floating)
            btnAddComplaint = new Button
            {
                Text = "➕ New Complaint",
                Location = new Point(this.ClientSize.Width - 150, 90),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnAddComplaint.FlatAppearance.BorderSize = 0;
            btnAddComplaint.Click += BtnAddComplaint_Click;
            this.Controls.Add(btnAddComplaint);

            // Add Complaint Form (initially hidden)
            grpAddComplaint = new GroupBox
            {
                Text = "➕ Register New Complaint",
                Location = new Point(0, 200),
                Size = new Size(this.ClientSize.Width, 180),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Visible = false,
                Padding = new Padding(10)
            };

            SetupAddComplaintForm();

            // Search Panel
            searchPanel = new Panel
            {
                Location = new Point(0, 390),
                Size = new Size(this.ClientSize.Width, 60),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            SetupSearchPanel();

            // Complaints Title
            lblComplaintsTitle = new Label
            {
                Text = "📋 Student Complaints",
                Location = new Point(10, 460),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(250, 30),
                ForeColor = Color.FromArgb(52, 73, 94),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            // DataGridView
            dataGridView = new DataGridView
            {
                Location = new Point(0, 500),
                Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 570),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Add columns to DataGridView
            SetupDataGridViewColumns();

            // Buttons Panel
            Panel buttonPanel = new Panel
            {
                Location = new Point(0, this.ClientSize.Height - 50),
                Size = new Size(this.ClientSize.Width, 50),
                BackColor = Color.FromArgb(52, 73, 94),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnViewDetails = CreateButton("👁️ View Details", new Point(20, 10), Color.FromArgb(155, 89, 182), 120);
            btnResolve = CreateButton("✅ Resolve", new Point(buttonPanel.Width - 250, 10), Color.FromArgb(46, 204, 113), 110);
            btnPending = CreateButton("⏳ Pending", new Point(buttonPanel.Width - 130, 10), Color.FromArgb(241, 196, 15), 100);
            btnRefresh = CreateButton("🔄 Refresh", new Point(buttonPanel.Width - 380, 10), Color.FromArgb(52, 152, 219), 100);

            btnViewDetails.Click += BtnViewDetails_Click;
            btnResolve.Click += BtnResolve_Click;
            btnPending.Click += BtnPending_Click;
            btnRefresh.Click += BtnRefresh_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnViewDetails, btnRefresh, btnResolve, btnPending });

            // Add all controls to form
            this.Controls.AddRange(new Control[] {
                headerPanel, statsPanel, grpAddComplaint, searchPanel,
                lblComplaintsTitle, dataGridView, buttonPanel
            });
        }

        private void CreateStatCards()
        {
            string[] titles = { "Total Complaints", "Pending", "Resolved", "Urgent" };
            string[] values = { "0", "0", "0", "0" };
            Color[] colors = { Color.FromArgb(52, 152, 219), Color.FromArgb(241, 196, 15),
                              Color.FromArgb(46, 204, 113), Color.FromArgb(231, 76, 60) };
            int cardWidth = (statsPanel.Width - 70) / 4;

            for (int i = 0; i < 4; i++)
            {
                int xPos = 20 + (i * (cardWidth + 10));

                Panel card = new Panel
                {
                    Location = new Point(xPos, 15),
                    Size = new Size(cardWidth, 80),
                    BackColor = colors[i],
                    Anchor = AnchorStyles.Top | AnchorStyles.Left
                };

                Label lblTitle = new Label
                {
                    Text = titles[i],
                    Location = new Point(10, 10),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Size = new Size(cardWidth - 20, 25),
                    ForeColor = Color.White
                };

                Label lblValue = new Label
                {
                    Text = values[i],
                    Location = new Point(10, 40),
                    Font = new Font("Segoe UI", 20, FontStyle.Bold),
                    Size = new Size(cardWidth - 20, 35),
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleRight,
                    Name = "lbl" + titles[i].Replace(" ", "")
                };

                card.Controls.Add(lblTitle);
                card.Controls.Add(lblValue);
                statsPanel.Controls.Add(card);

                // Store references
                switch (i)
                {
                    case 0: lblTotalComplaints = lblValue; break;
                    case 1: lblPendingComplaints = lblValue; break;
                    case 2: lblResolvedComplaints = lblValue; break;
                    case 3: lblUrgentComplaints = lblValue; break;
                }
            }
        }

        private void SetupAddComplaintForm()
        {
            int yPos = 30;

            // Row 1: Student and Complaint Type
            Label lblStudent = new Label
            {
                Text = "Student:",
                Location = new Point(20, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(70, 25)
            };

            cmbStudent = new ComboBox
            {
                Location = new Point(95, yPos),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblType = new Label
            {
                Text = "Complaint Type:",
                Location = new Point(370, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 25)
            };

            cmbComplaintType = new ComboBox
            {
                Location = new Point(475, yPos),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbComplaintType.Items.AddRange(new string[] {
                "Plumbing", "Electricity", "Cleaning", "Furniture",
                "Mess/Food", "Internet/WiFi", "Security", "Noise Complaint", "Other"
            });

            // Row 2: Priority and Description
            yPos += 35;
            Label lblPriority = new Label
            {
                Text = "Priority:",
                Location = new Point(20, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(70, 25)
            };

            cmbPriority = new ComboBox
            {
                Location = new Point(95, yPos),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPriority.Items.AddRange(new string[] { "Low", "Medium", "High", "Urgent" });
            cmbPriority.SelectedIndex = 1; // Medium by default

            Label lblDesc = new Label
            {
                Text = "Description:",
                Location = new Point(240, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(80, 25)
            };

            txtDescription = new TextBox
            {
                Location = new Point(325, yPos),
                Size = new Size(350, 25),
                Font = new Font("Segoe UI", 9)
            };

            // Row 3: Buttons
            yPos += 45;
            btnSaveComplaint = CreateButton("💾 Save Complaint", new Point(300, yPos), Color.FromArgb(46, 204, 113), 140);
            btnCancelComplaint = CreateButton("❌ Cancel", new Point(460, yPos), Color.FromArgb(149, 165, 166), 100);

            btnSaveComplaint.Click += BtnSaveComplaint_Click;
            btnCancelComplaint.Click += BtnCancelComplaint_Click;

            grpAddComplaint.Controls.AddRange(new Control[] {
                lblStudent, cmbStudent, lblType, cmbComplaintType,
                lblPriority, cmbPriority, lblDesc, txtDescription,
                btnSaveComplaint, btnCancelComplaint
            });
        }

        private void SetupSearchPanel()
        {
            Label lblSearch = new Label
            {
                Text = "🔍 Search:",
                Location = new Point(20, 18),
                Font = new Font("Segoe UI", 10),
                Size = new Size(70, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            txtSearch = new TextBox
            {
                Location = new Point(95, 16),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            Label lblFilter = new Label
            {
                Text = "Filter:",
                Location = new Point(320, 18),
                Font = new Font("Segoe UI", 10),
                Size = new Size(50, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            cmbFilterStatus = new ComboBox
            {
                Location = new Point(375, 16),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterStatus.Items.AddRange(new string[] { "All", "Pending", "Resolved", "In Progress", "Rejected" });
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilter, cmbFilterStatus });
        }

        private void SetupDataGridViewColumns()
        {
            dataGridView.Columns.Clear();

            // Hidden ID columns
            DataGridViewTextBoxColumn colComplaintID = new DataGridViewTextBoxColumn();
            colComplaintID.Name = "ComplaintID";
            colComplaintID.HeaderText = "Complaint ID";
            colComplaintID.Visible = false;
            dataGridView.Columns.Add(colComplaintID);

            DataGridViewTextBoxColumn colStudentID = new DataGridViewTextBoxColumn();
            colStudentID.Name = "StudentID";
            colStudentID.HeaderText = "Student ID";
            colStudentID.Visible = false;
            dataGridView.Columns.Add(colStudentID);

            // Visible columns
            dataGridView.Columns.Add("StudentName", "Student Name");
            dataGridView.Columns.Add("RoomNumber", "Room No.");
            dataGridView.Columns.Add("ComplaintType", "Complaint Type");
            dataGridView.Columns.Add("Description", "Description");
            dataGridView.Columns.Add("Priority", "Priority");
            dataGridView.Columns.Add("Status", "Status");
            dataGridView.Columns.Add("ComplaintDate", "Date");
            dataGridView.Columns.Add("ResolutionRemarks", "Resolution");

            // Add Action Buttons Column
            DataGridViewButtonColumn colEdit = new DataGridViewButtonColumn();
            colEdit.Name = "EditButton";
            colEdit.HeaderText = "Edit";
            colEdit.Text = "✏️ Edit";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.FlatStyle = FlatStyle.Flat;
            colEdit.DefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            colEdit.DefaultCellStyle.ForeColor = Color.White;
            colEdit.Width = 80;
            dataGridView.Columns.Add(colEdit);

            DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn();
            colDelete.Name = "DeleteButton";
            colDelete.HeaderText = "Delete";
            colDelete.Text = "🗑️ Delete";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.FlatStyle = FlatStyle.Flat;
            colDelete.DefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            colDelete.DefaultCellStyle.ForeColor = Color.White;
            colDelete.Width = 80;
            dataGridView.Columns.Add(colDelete);

            // Set column styles
            dataGridView.Columns["StudentName"].FillWeight = 12;
            dataGridView.Columns["RoomNumber"].FillWeight = 8;
            dataGridView.Columns["ComplaintType"].FillWeight = 10;
            dataGridView.Columns["Description"].FillWeight = 20;
            dataGridView.Columns["Priority"].FillWeight = 8;
            dataGridView.Columns["Status"].FillWeight = 10;
            dataGridView.Columns["ComplaintDate"].FillWeight = 10;
            dataGridView.Columns["ResolutionRemarks"].FillWeight = 12;
            dataGridView.Columns["EditButton"].FillWeight = 5;
            dataGridView.Columns["DeleteButton"].FillWeight = 5;

            // Add cell formatting and click events
            dataGridView.CellFormatting += DataGridView_CellFormatting;
            dataGridView.CellClick += DataGridView_CellClick;
        }

        private Button CreateButton(string text, Point location, Color backColor, int width)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(width, 30),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ==================== CUSTOM INPUT DIALOG ====================
        private string ShowInputDialog(string prompt, string title, string defaultValue = "")
        {
            Form inputForm = new Form();
            Label lblPrompt = new Label();
            TextBox txtInput = new TextBox();
            Button btnOK = new Button();
            Button btnCancel = new Button();

            inputForm.Text = title;
            lblPrompt.Text = prompt;
            txtInput.Text = defaultValue;

            btnOK.Text = "OK";
            btnCancel.Text = "Cancel";
            btnOK.DialogResult = DialogResult.OK;
            btnCancel.DialogResult = DialogResult.Cancel;

            // Set positions
            lblPrompt.Location = new Point(10, 20);
            lblPrompt.Size = new Size(300, 20);
            lblPrompt.Font = new Font("Segoe UI", 9);

            txtInput.Location = new Point(10, 45);
            txtInput.Size = new Size(300, 25);
            txtInput.Font = new Font("Segoe UI", 9);

            btnOK.Location = new Point(140, 80);
            btnOK.Size = new Size(80, 30);
            btnOK.BackColor = Color.FromArgb(46, 204, 113);
            btnOK.ForeColor = Color.White;
            btnOK.FlatStyle = FlatStyle.Flat;

            btnCancel.Location = new Point(230, 80);
            btnCancel.Size = new Size(80, 30);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;

            inputForm.Controls.Add(lblPrompt);
            inputForm.Controls.Add(txtInput);
            inputForm.Controls.Add(btnOK);
            inputForm.Controls.Add(btnCancel);

            inputForm.Size = new Size(340, 150);
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;
            inputForm.BackColor = Color.White;

            return inputForm.ShowDialog() == DialogResult.OK ? txtInput.Text : "";
        }

        // ==================== DATABASE OPERATIONS ====================

        // ==================== FIXED: LoadComplaints with INNER JOIN ====================
        private void LoadComplaints()
        {
            try
            {
                dataGridView.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // FIXED: Use INNER JOIN to only show complaints with existing students
                    string query = @"
                        SELECT 
                            c.ComplaintID,
                            c.StudentID,
                            c.Student_Name AS StudentName,
                            c.RoomNumber,
                            c.ComplaintType,
                            c.Description,
                            c.Priority,
                            c.Status,
                            CONVERT(VARCHAR, c.ComplaintDate, 105) AS ComplaintDate,
                            ISNULL(c.ResolutionRemarks, '') AS ResolutionRemarks
                        FROM Complaint c
                        INNER JOIN TotalStudents s ON c.StudentID = s.StudentID
                        WHERE c.IsActive = 1
                        ORDER BY 
                            CASE c.Priority 
                                WHEN 'Urgent' THEN 1
                                WHEN 'High' THEN 2
                                WHEN 'Medium' THEN 3
                                WHEN 'Low' THEN 4
                            END,
                            c.ComplaintDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string status = reader["Status"].ToString();
                            string displayStatus = GetStatusIcon(status);

                            dataGridView.Rows.Add(
                                reader["ComplaintID"],
                                reader["StudentID"],
                                reader["StudentName"],
                                reader["RoomNumber"],
                                reader["ComplaintType"],
                                reader["Description"],
                                reader["Priority"],
                                displayStatus,
                                reader["ComplaintDate"],
                                reader["ResolutionRemarks"]
                            );
                        }
                    }
                }

                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading complaints: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents()
        {
            try
            {
                cmbStudent.Items.Clear();
                cmbStudent.DisplayMember = "Text";
                cmbStudent.ValueMember = "Value";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT StudentID, Student_Name FROM TotalStudents WHERE Status = 'Active' ORDER BY Student_Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int studentId = Convert.ToInt32(reader["StudentID"]);
                            string studentName = reader["Student_Name"].ToString();

                            var item = new { Text = studentName, Value = studentId };
                            cmbStudent.Items.Add(item);
                        }
                    }
                }

                if (cmbStudent.Items.Count > 0)
                {
                    cmbStudent.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("No active students found in database. Please add students first.",
                        "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveComplaint()
        {
            try
            {
                if (cmbStudent.SelectedItem == null)
                {
                    MessageBox.Show("Please select a student.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbComplaintType.SelectedItem == null)
                {
                    MessageBox.Show("Please select complaint type.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    MessageBox.Show("Please enter complaint description.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dynamic selectedStudent = cmbStudent.SelectedItem;
                int studentId = selectedStudent.Value;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get student details
                    string studentName = "";
                    SqlCommand cmdStudent = new SqlCommand("SELECT Student_Name FROM TotalStudents WHERE StudentID = @StudentID", conn);
                    cmdStudent.Parameters.AddWithValue("@StudentID", studentId);
                    SqlDataReader reader = cmdStudent.ExecuteReader();
                    if (reader.Read())
                    {
                        studentName = reader["Student_Name"].ToString();
                    }
                    reader.Close();

                    string roomNumber = "N/A";

                    // Insert complaint
                    string query = @"
                        INSERT INTO Complaint 
                        (StudentID, Student_Name, RoomNumber, ComplaintType, Description, Priority, Status, IsActive) 
                        VALUES 
                        (@StudentID, @StudentName, @RoomNumber, @ComplaintType, @Description, @Priority, 'Pending', 1)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        cmd.Parameters.AddWithValue("@StudentName", studentName);
                        cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                        cmd.Parameters.AddWithValue("@ComplaintType", cmbComplaintType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@Priority", cmbPriority.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Complaint registered successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadComplaints();
                ClearComplaintForm();
                grpAddComplaint.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving complaint: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== Update Complaint Method ====================
        private void UpdateComplaint(int complaintId)
        {
            try
            {
                // Get current data from database
                string currentType = "", currentDescription = "", currentPriority = "";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string selectQuery = "SELECT ComplaintType, Description, Priority FROM Complaint WHERE ComplaintID = @ComplaintID";
                    using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                currentType = reader["ComplaintType"].ToString();
                                currentDescription = reader["Description"].ToString();
                                currentPriority = reader["Priority"].ToString();
                            }
                        }
                    }
                }

                // Create update form
                Form updateForm = new Form();
                updateForm.Text = "Edit Complaint";
                updateForm.Size = new Size(450, 300);
                updateForm.StartPosition = FormStartPosition.CenterParent;
                updateForm.BackColor = Color.White;
                updateForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                updateForm.MaximizeBox = false;
                updateForm.MinimizeBox = false;

                // Complaint Type
                Label lblType = new Label { Text = "Complaint Type:", Location = new Point(20, 20), Size = new Size(100, 25) };
                ComboBox cmbEditType = new ComboBox
                {
                    Location = new Point(130, 20),
                    Size = new Size(250, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbEditType.Items.AddRange(new string[] { "Plumbing", "Electricity", "Cleaning", "Furniture", "Mess/Food", "Internet/WiFi", "Security", "Noise Complaint", "Other" });
                cmbEditType.SelectedItem = currentType;

                // Priority
                Label lblPriority = new Label { Text = "Priority:", Location = new Point(20, 60), Size = new Size(100, 25) };
                ComboBox cmbEditPriority = new ComboBox
                {
                    Location = new Point(130, 60),
                    Size = new Size(250, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbEditPriority.Items.AddRange(new string[] { "Low", "Medium", "High", "Urgent" });
                cmbEditPriority.SelectedItem = currentPriority;

                // Description
                Label lblDesc = new Label { Text = "Description:", Location = new Point(20, 100), Size = new Size(100, 25) };
                TextBox txtEditDesc = new TextBox
                {
                    Location = new Point(130, 100),
                    Size = new Size(250, 60),
                    Multiline = true,
                    Text = currentDescription
                };

                // Buttons
                Button btnUpdate = new Button
                {
                    Text = "Update",
                    Location = new Point(130, 180),
                    Size = new Size(100, 35),
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnUpdate.Click += (s, e) =>
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string updateQuery = @"
                            UPDATE Complaint 
                            SET ComplaintType = @Type, 
                                Description = @Description, 
                                Priority = @Priority,
                                UpdatedAt = GETDATE()
                            WHERE ComplaintID = @ComplaintID";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                            cmd.Parameters.AddWithValue("@Type", cmbEditType.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Description", txtEditDesc.Text);
                            cmd.Parameters.AddWithValue("@Priority", cmbEditPriority.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Complaint updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadComplaints();
                    updateForm.Close();
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(250, 180),
                    Size = new Size(100, 35),
                    BackColor = Color.FromArgb(149, 165, 166),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnCancel.Click += (s, e) => updateForm.Close();

                updateForm.Controls.AddRange(new Control[] { lblType, cmbEditType, lblPriority, cmbEditPriority, lblDesc, txtEditDesc, btnUpdate, btnCancel });
                updateForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating complaint: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== Delete Complaint Method ====================
        private void DeleteComplaint(int complaintId)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this complaint?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        // Soft delete - mark as inactive
                        string query = "UPDATE Complaint SET IsActive = 0 WHERE ComplaintID = @ComplaintID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Complaint deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadComplaints();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting complaint: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateComplaintStatus(int complaintId, string newStatus, string remarks = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Complaint 
                        SET Status = @Status, 
                            ResolutionRemarks = @Remarks,
                            ResolutionDate = CASE WHEN @Status IN ('Resolved', 'Rejected') THEN GETDATE() ELSE NULL END,
                            UpdatedAt = GETDATE()
                        WHERE ComplaintID = @ComplaintID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@Remarks", remarks);

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadComplaints();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating complaint: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== FIXED: UpdateStatistics with INNER JOIN ====================
        private void UpdateStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Complaints - only those with existing students
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Complaint c 
                          INNER JOIN TotalStudents s ON c.StudentID = s.StudentID 
                          WHERE c.IsActive = 1", conn))
                        lblTotalComplaints.Text = cmd.ExecuteScalar().ToString();

                    // Pending Complaints - only those with existing students
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Complaint c 
                          INNER JOIN TotalStudents s ON c.StudentID = s.StudentID 
                          WHERE c.Status = 'Pending' AND c.IsActive = 1", conn))
                        lblPendingComplaints.Text = cmd.ExecuteScalar().ToString();

                    // Resolved Complaints - only those with existing students
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Complaint c 
                          INNER JOIN TotalStudents s ON c.StudentID = s.StudentID 
                          WHERE c.Status = 'Resolved' AND c.IsActive = 1", conn))
                        lblResolvedComplaints.Text = cmd.ExecuteScalar().ToString();

                    // Urgent Complaints - only those with existing students
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Complaint c 
                          INNER JOIN TotalStudents s ON c.StudentID = s.StudentID 
                          WHERE c.Priority = 'Urgent' AND c.Status != 'Resolved' AND c.IsActive = 1", conn))
                        lblUrgentComplaints.Text = cmd.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stats: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== FIXED: FilterData with INNER JOIN ====================
        private void FilterData(string searchTerm, string status)
        {
            try
            {
                dataGridView.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            c.ComplaintID,
                            c.StudentID,
                            c.Student_Name AS StudentName,
                            c.RoomNumber,
                            c.ComplaintType,
                            c.Description,
                            c.Priority,
                            c.Status,
                            CONVERT(VARCHAR, c.ComplaintDate, 105) AS ComplaintDate,
                            ISNULL(c.ResolutionRemarks, '') AS ResolutionRemarks
                        FROM Complaint c
                        INNER JOIN TotalStudents s ON c.StudentID = s.StudentID
                        WHERE c.IsActive = 1
                        AND (@Status = 'All' OR c.Status = @Status)
                        AND (c.Student_Name LIKE @Search OR c.RoomNumber LIKE @Search OR c.ComplaintType LIKE @Search OR c.Description LIKE @Search)
                        ORDER BY 
                            CASE c.Priority 
                                WHEN 'Urgent' THEN 1
                                WHEN 'High' THEN 2
                                WHEN 'Medium' THEN 3
                                WHEN 'Low' THEN 4
                            END,
                            c.ComplaintDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string dbStatus = reader["Status"].ToString();
                                string displayStatus = GetStatusIcon(dbStatus);

                                dataGridView.Rows.Add(
                                    reader["ComplaintID"],
                                    reader["StudentID"],
                                    reader["StudentName"],
                                    reader["RoomNumber"],
                                    reader["ComplaintType"],
                                    reader["Description"],
                                    reader["Priority"],
                                    displayStatus,
                                    reader["ComplaintDate"],
                                    reader["ResolutionRemarks"]
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetStatusIcon(string status)
        {
            switch (status)
            {
                case "Pending": return "🔴 Pending";
                case "In Progress": return "🟡 In Progress";
                case "Resolved": return "✅ Resolved";
                case "Rejected": return "❌ Rejected";
                default: return status;
            }
        }

        private void ClearComplaintForm()
        {
            cmbStudent.SelectedIndex = -1;
            cmbComplaintType.SelectedIndex = -1;
            txtDescription.Clear();
            cmbPriority.SelectedIndex = 1; // Medium
        }

        // ==================== EVENT HANDLERS ====================

        private void BtnAddComplaint_Click(object sender, EventArgs e)
        {
            grpAddComplaint.Visible = true;
            LoadStudents();
            ClearComplaintForm();
        }

        private void BtnSaveComplaint_Click(object sender, EventArgs e)
        {
            SaveComplaint();
        }

        private void BtnCancelComplaint_Click(object sender, EventArgs e)
        {
            grpAddComplaint.Visible = false;
            ClearComplaintForm();
        }

        private void BtnResolve_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint to resolve.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int complaintId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["ComplaintID"].Value);
            string studentName = dataGridView.SelectedRows[0].Cells["StudentName"].Value.ToString();

            string remarks = ShowInputDialog("Enter resolution remarks:", "Resolve Complaint", "Issue fixed");

            if (!string.IsNullOrEmpty(remarks))
            {
                UpdateComplaintStatus(complaintId, "Resolved", remarks);
                MessageBox.Show($"Complaint of {studentName} resolved!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPending_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint to mark as pending.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int complaintId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["ComplaintID"].Value);
            string currentStatus = dataGridView.SelectedRows[0].Cells["Status"].Value.ToString();

            if (currentStatus.Contains("Resolved") || currentStatus.Contains("Rejected"))
            {
                string remarks = ShowInputDialog("Enter reason for reopening:", "Mark as Pending", "Reopened for review");

                if (!string.IsNullOrEmpty(remarks))
                {
                    UpdateComplaintStatus(complaintId, "Pending", remarks);
                    MessageBox.Show("Complaint marked as pending!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Complaint is already pending!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnViewDetails_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint to view details.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView.SelectedRows[0];
            string details = $"📋 COMPLAINT DETAILS\n\n" +
                           $"Complaint ID: {row.Cells["ComplaintID"].Value}\n" +
                           $"Student: {row.Cells["StudentName"].Value} (Room {row.Cells["RoomNumber"].Value})\n" +
                           $"Type: {row.Cells["ComplaintType"].Value}\n" +
                           $"Description: {row.Cells["Description"].Value}\n" +
                           $"Priority: {row.Cells["Priority"].Value}\n" +
                           $"Status: {row.Cells["Status"].Value}\n" +
                           $"Date: {row.Cells["ComplaintDate"].Value}\n" +
                           $"Resolution: {row.Cells["ResolutionRemarks"].Value}";

            MessageBox.Show(details, "Complaint Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadComplaints();
        }

        // ==================== Handle Cell Click for Edit/Delete Buttons ====================
        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int complaintId = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ComplaintID"].Value);

                // Handle Edit Button Click
                if (e.ColumnIndex == dataGridView.Columns["EditButton"].Index)
                {
                    UpdateComplaint(complaintId);
                }
                // Handle Delete Button Click
                else if (e.ColumnIndex == dataGridView.Columns["DeleteButton"].Index)
                {
                    DeleteComplaint(complaintId);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterData(txtSearch.Text, cmbFilterStatus.SelectedItem.ToString());
        }

        private void CmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData(txtSearch.Text, cmbFilterStatus.SelectedItem.ToString());
        }

        private void DataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();
                switch (priority)
                {
                    case "Urgent":
                        e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                    case "High":
                        e.CellStyle.ForeColor = Color.FromArgb(241, 196, 15);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                    case "Medium":
                        e.CellStyle.ForeColor = Color.FromArgb(52, 152, 219);
                        break;
                    case "Low":
                        e.CellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                        break;
                }
            }

            if (dataGridView.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status.Contains("Resolved"))
                    e.CellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                else if (status.Contains("Pending"))
                    e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                else if (status.Contains("Progress"))
                    e.CellStyle.ForeColor = Color.FromArgb(241, 196, 15);
            }
        }

        private void Complaints_Resize(object sender, EventArgs e)
        {
            headerPanel.Width = this.ClientSize.Width;
            statsPanel.Width = this.ClientSize.Width;

            if (btnAddComplaint != null)
                btnAddComplaint.Location = new Point(this.ClientSize.Width - 150, 90);

            grpAddComplaint.Width = this.ClientSize.Width;
            searchPanel.Width = this.ClientSize.Width;
            dataGridView.Width = this.ClientSize.Width;
            dataGridView.Height = this.ClientSize.Height - 570;

            if (this.Controls.Count > 0)
            {
                Panel buttonPanel = this.Controls[this.Controls.Count - 1] as Panel;
                if (buttonPanel != null)
                {
                    buttonPanel.Location = new Point(0, this.ClientSize.Height - 50);
                    buttonPanel.Width = this.ClientSize.Width;

                    btnRefresh.Location = new Point(buttonPanel.Width - 380, 10);
                    btnResolve.Location = new Point(buttonPanel.Width - 250, 10);
                    btnPending.Location = new Point(buttonPanel.Width - 130, 10);
                }
            }
        }

        private void Complaints_Load(object sender, EventArgs e)
        {

        }
    }
}