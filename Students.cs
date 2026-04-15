using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace GSP_Hostel_Management
{
    public partial class Students : Form
    {
        // UI Controls
        private Panel headerPanel;
        private Panel statsPanel;
        private Panel searchPanel;
        private DataGridView dataGridView;
        private TextBox txtSearch;
        private Button btnAddStudent;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnViewDetails;
        private Label lblStudentList;

        // New Panel for Add/Update
        private Panel addUpdatePanel;
        private TextBox txtName, txtCourse, txtMobile, txtFatherName, txtMotherName, txtAddress, txtBatch, txtEmail;
        private ComboBox cmbStatus;
        private Button btnSave, btnCancel;
        private bool isUpdateMode = false;
        private int selectedStudentId = 0;

        // Database connection string
        private string connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        public Students()
        {
            InitializeComponent();
            SetupForm();
            LoadStudents();
            this.Resize += Student_Resize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupForm()
        {
            // Header Panel
            headerPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(this.ClientSize.Width - 20, 80),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTitle = new Label
            {
                Text = "Student Management Dashboard",
                Location = new Point(20, 25),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(400, 40),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            headerPanel.Controls.Add(lblTitle);

            // Stats Panel (4 cards)
            statsPanel = new Panel
            {
                Location = new Point(10, 100),
                Size = new Size(this.ClientSize.Width - 20, 130),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            int cardWidth = (statsPanel.Width - 50) / 4;

            // Total Students Card
            Panel totalCard = CreateStatCard("Total Students", "0", Color.FromArgb(52, 152, 219), 10, cardWidth, "👥");
            statsPanel.Controls.Add(totalCard);

            // Active Students Card
            Panel activeCard = CreateStatCard("Active Students", "0", Color.FromArgb(46, 204, 113), 20 + cardWidth, cardWidth, "✅");
            statsPanel.Controls.Add(activeCard);

            // Inactive Students Card
            Panel inactiveCard = CreateStatCard("Inactive Students", "0", Color.FromArgb(241, 196, 15), 30 + (cardWidth * 2), cardWidth, "⏸️");
            statsPanel.Controls.Add(inactiveCard);

            // Left Students Card
            Panel leftCard = CreateStatCard("Left Students", "0", Color.FromArgb(231, 76, 60), 40 + (cardWidth * 3), cardWidth, "🚪");
            statsPanel.Controls.Add(leftCard);

            // Search and Action Panel
            searchPanel = new Panel
            {
                Location = new Point(10, 240),
                Size = new Size(this.ClientSize.Width - 20, 70),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Search TextBox
            Label lblSearch = new Label
            {
                Text = "Search student...",
                Location = new Point(15, 10),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 20),
                ForeColor = Color.Gray
            };

            txtSearch = new TextBox
            {
                Location = new Point(15, 30),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Action Buttons
            btnAddStudent = CreateActionButton("+ Add Student", Color.FromArgb(46, 204, 113), 300, 30);
            btnAddStudent.Click += BtnAddStudent_Click;

            btnUpdate = CreateActionButton("Update", Color.FromArgb(52, 152, 219), 460, 30);
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = CreateActionButton("Delete", Color.FromArgb(231, 76, 60), 570, 30);
            btnDelete.Click += BtnDelete_Click;

            btnViewDetails = CreateActionButton("View Details", Color.FromArgb(155, 89, 182), 680, 30);
            btnViewDetails.Click += BtnViewDetails_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnAddStudent);
            searchPanel.Controls.Add(btnUpdate);
            searchPanel.Controls.Add(btnDelete);
            searchPanel.Controls.Add(btnViewDetails);

            // Student List Label
            lblStudentList = new Label
            {
                Text = "Student List",
                Location = new Point(10, 320),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(150, 30),
                ForeColor = Color.FromArgb(52, 73, 94),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            // Add/Update Panel
            addUpdatePanel = new Panel
            {
                Location = new Point(10, 360),
                Size = new Size(this.ClientSize.Width - 20, 280),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            SetupAddUpdatePanel();

            // DataGridView
            dataGridView = new DataGridView
            {
                Location = new Point(10, 360),
                Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 410),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Add columns
            dataGridView.Columns.Add("StudentID", "Student ID");
            dataGridView.Columns["StudentID"].Visible = false;

            dataGridView.Columns.Add("Student_Name", "Name");
            dataGridView.Columns.Add("Fathers_Name", "Father's Name");
            dataGridView.Columns.Add("Mothers_Name", "Mother's Name");
            dataGridView.Columns.Add("Mobile_Number", "Mobile");
            dataGridView.Columns.Add("Email", "Email");
            dataGridView.Columns.Add("Course", "Course");
            dataGridView.Columns.Add("Batch", "Batch");
            dataGridView.Columns.Add("Address", "Address");
            dataGridView.Columns.Add("Status", "Status");

            // Style DataGridView
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersHeight = 40;
            dataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridView.DefaultCellStyle.Padding = new Padding(5);
            dataGridView.RowTemplate.Height = 35;
            dataGridView.GridColor = Color.FromArgb(230, 230, 230);
            dataGridView.CellFormatting += DataGridView_CellFormatting;

            // Add all controls to form
            this.Controls.Add(headerPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(searchPanel);
            this.Controls.Add(lblStudentList);
            this.Controls.Add(addUpdatePanel);
            this.Controls.Add(dataGridView);
        }

        private void SetupAddUpdatePanel()
        {
            int yPos = 40;
            int labelWidth = 100;
            int textBoxWidth = 180;
            //int spacing =20;

            int col1X = 20;
            int col1LabelX = col1X;
            int col1TextBoxX = col1X + labelWidth;

            int col2X = col1X + labelWidth + textBoxWidth + 40;
            int col2LabelX = col2X;
            int col2TextBoxX = col2X + labelWidth;

            // Panel Title
            Label lblPanelTitle = new Label
            {
                Text = "Add / Update Student",
                Location = new Point(10, 10),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            addUpdatePanel.Controls.Add(lblPanelTitle);

            // Row 1: Name and Course
            Label lblName = new Label
            {
                Text = "Student Name:",
                Location = new Point(col1LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtName = new TextBox
            {
                Location = new Point(col1TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            Label lblCourse = new Label
            {
                Text = "Course:",
                Location = new Point(col2LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtCourse = new TextBox
            {
                Location = new Point(col2TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            addUpdatePanel.Controls.Add(lblName);
            addUpdatePanel.Controls.Add(txtName);
            addUpdatePanel.Controls.Add(lblCourse);
            addUpdatePanel.Controls.Add(txtCourse);

            // Row 2: Mobile and Email
            yPos += 35;
            Label lblMobile = new Label
            {
                Text = "Mobile Number:",
                Location = new Point(col1LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtMobile = new TextBox
            {
                Location = new Point(col1TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            Label lblEmail = new Label
            {
                Text = "Email:",
                Location = new Point(col2LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtEmail = new TextBox
            {
                Location = new Point(col2TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            addUpdatePanel.Controls.Add(lblMobile);
            addUpdatePanel.Controls.Add(txtMobile);
            addUpdatePanel.Controls.Add(lblEmail);
            addUpdatePanel.Controls.Add(txtEmail);

            // Row 3: Father's Name and Mother's Name
            yPos += 35;
            Label lblFatherName = new Label
            {
                Text = "Father's Name:",
                Location = new Point(col1LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtFatherName = new TextBox
            {
                Location = new Point(col1TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            Label lblMotherName = new Label
            {
                Text = "Mother's Name:",
                Location = new Point(col2LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtMotherName = new TextBox
            {
                Location = new Point(col2TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            addUpdatePanel.Controls.Add(lblFatherName);
            addUpdatePanel.Controls.Add(txtFatherName);
            addUpdatePanel.Controls.Add(lblMotherName);
            addUpdatePanel.Controls.Add(txtMotherName);

            // Row 4: Address and Batch
            yPos += 35;
            Label lblAddress = new Label
            {
                Text = "Address:",
                Location = new Point(col1LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtAddress = new TextBox
            {
                Location = new Point(col1TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            Label lblBatch = new Label
            {
                Text = "Batch:",
                Location = new Point(col2LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtBatch = new TextBox
            {
                Location = new Point(col2TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9)
            };

            addUpdatePanel.Controls.Add(lblAddress);
            addUpdatePanel.Controls.Add(txtAddress);
            addUpdatePanel.Controls.Add(lblBatch);
            addUpdatePanel.Controls.Add(txtBatch);

            // Row 5: Status
            yPos += 35;
            Label lblStatus = new Label
            {
                Text = "Status:",
                Location = new Point(col1LabelX, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            cmbStatus = new ComboBox
            {
                Location = new Point(col1TextBoxX, yPos - 2),
                Size = new Size(textBoxWidth, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "Left" });
            cmbStatus.SelectedIndex = 0;

            addUpdatePanel.Controls.Add(lblStatus);
            addUpdatePanel.Controls.Add(cmbStatus);

            // Buttons - Centered
            int buttonWidth = 100;
            int buttonSpacing = 20;
            int totalButtonWidth = (buttonWidth * 2) + buttonSpacing;
            int startX = (addUpdatePanel.Width - totalButtonWidth) / 2;

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(startX, yPos + 35),
                Size = new Size(buttonWidth, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(startX + buttonWidth + buttonSpacing, yPos + 35),
                Size = new Size(buttonWidth, 30),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            addUpdatePanel.Controls.Add(btnSave);
            addUpdatePanel.Controls.Add(btnCancel);
        }

        private Panel CreateStatCard(string title, string value, Color color, int xPosition, int width, string icon)
        {
            Panel card = new Panel
            {
                Location = new Point(xPosition, 15),
                Size = new Size(width - 10, 100),
                BackColor = color,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Location = new Point(10, 10),
                Font = new Font("Segoe UI", 20),
                Size = new Size(40, 40),
                ForeColor = Color.White
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(60, 15),
                Font = new Font("Segoe UI", 10),
                Size = new Size(width - 80, 25),
                ForeColor = Color.White
            };

            Label lblValue = new Label
            {
                Text = value,
                Location = new Point(60, 40),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Size = new Size(width - 80, 40),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Name = title.Replace(" ", "")
            };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            return card;
        }

        private Button CreateActionButton(string text, Color color, int xPosition, int yPosition)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(xPosition, yPosition),
                Size = new Size(100, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadStudents()
        {
            try
            {
                dataGridView.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT StudentID, Student_Name, [Father's_Name], [Mother's_Name], Mobile_Number, Email, Course, Batch, Address, Status FROM [dbo].[TotalStudents] ORDER BY StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dataGridView.Rows.Add(
                                    reader["StudentID"].ToString(),
                                    reader["Student_Name"].ToString(),
                                    reader["Father's_Name"]?.ToString() ?? "",
                                    reader["Mother's_Name"]?.ToString() ?? "",
                                    reader["Mobile_Number"].ToString(),
                                    reader["Email"].ToString(),
                                    reader["Course"].ToString(),
                                    reader["Batch"].ToString(),
                                    reader["Address"]?.ToString() ?? "",
                                    reader["Status"].ToString()
                                );
                            }
                        }
                    }
                }

                UpdateStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddStudent()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO [dbo].[TotalStudents] 
                                    (Student_Name, [Father's_Name], [Mother's_Name], Mobile_Number, Email, Course, Batch, Address, Status) 
                                    VALUES 
                                    (@Student_Name, @Fathers_Name, @Mothers_Name, @Mobile_Number, @Email, @Course, @Batch, @Address, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@Student_Name", SqlDbType.NVarChar, 50).Value = txtName.Text.Trim();
                        cmd.Parameters.Add("@Fathers_Name", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(txtFatherName.Text) ? DBNull.Value : (object)txtFatherName.Text.Trim();
                        cmd.Parameters.Add("@Mothers_Name", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(txtMotherName.Text) ? DBNull.Value : (object)txtMotherName.Text.Trim();
                        cmd.Parameters.Add("@Mobile_Number", SqlDbType.VarChar, 15).Value = txtMobile.Text.Trim();
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = txtEmail.Text.Trim();
                        cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 50).Value = txtCourse.Text.Trim();
                        cmd.Parameters.Add("@Batch", SqlDbType.NVarChar, 50).Value = txtBatch.Text.Trim();
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 250).Value = string.IsNullOrEmpty(txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim();
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = cmbStatus.SelectedItem.ToString();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student added successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique constraint violation
                {
                    if (ex.Message.Contains("Mobile_Number"))
                        MessageBox.Show("Mobile number already exists. Please use a different mobile number.", "Duplicate Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else if (ex.Message.Contains("Email"))
                        MessageBox.Show("Email already exists. Please use a different email address.", "Duplicate Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("Duplicate value error: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStudent()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE [dbo].[TotalStudents] 
                                    SET Student_Name = @Student_Name, 
                                        [Father's_Name] = @Fathers_Name, 
                                        [Mother's_Name] = @Mothers_Name, 
                                        Mobile_Number = @Mobile_Number, 
                                        Email = @Email, 
                                        Course = @Course, 
                                        Batch = @Batch, 
                                        Address = @Address, 
                                        Status = @Status 
                                    WHERE StudentID = @StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = selectedStudentId;
                        cmd.Parameters.Add("@Student_Name", SqlDbType.NVarChar, 50).Value = txtName.Text.Trim();
                        cmd.Parameters.Add("@Fathers_Name", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(txtFatherName.Text) ? DBNull.Value : (object)txtFatherName.Text.Trim();
                        cmd.Parameters.Add("@Mothers_Name", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(txtMotherName.Text) ? DBNull.Value : (object)txtMotherName.Text.Trim();
                        cmd.Parameters.Add("@Mobile_Number", SqlDbType.VarChar, 15).Value = txtMobile.Text.Trim();
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 15).Value = txtEmail.Text.Trim();
                        cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 50).Value = txtCourse.Text.Trim();
                        cmd.Parameters.Add("@Batch", SqlDbType.NVarChar, 50).Value = txtBatch.Text.Trim();
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 250).Value = string.IsNullOrEmpty(txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim();
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = cmbStatus.SelectedItem.ToString();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    if (ex.Message.Contains("Mobile_Number"))
                        MessageBox.Show("Mobile number already exists. Please use a different mobile number.", "Duplicate Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else if (ex.Message.Contains("Email"))
                        MessageBox.Show("Email already exists. Please use a different email address.", "Duplicate Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("Duplicate value error: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== FIXED: DeleteStudent Method - Permanent Delete ====================
        private void DeleteStudent(int studentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Start a transaction to ensure data consistency
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Check if student has any complaints
                            string checkComplaintsQuery = "SELECT COUNT(*) FROM Complaint WHERE StudentID = @StudentID";
                            using (SqlCommand checkCmd = new SqlCommand(checkComplaintsQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@StudentID", studentId);
                                int complaintCount = (int)checkCmd.ExecuteScalar();

                                if (complaintCount > 0)
                                {
                                    // Step 2: PERMANENTLY DELETE all complaints
                                    string deleteComplaintsQuery = "DELETE FROM Complaint WHERE StudentID = @StudentID";
                                    using (SqlCommand deleteComplaintsCmd = new SqlCommand(deleteComplaintsQuery, conn, transaction))
                                    {
                                        deleteComplaintsCmd.Parameters.AddWithValue("@StudentID", studentId);
                                        int complaintsDeleted = deleteComplaintsCmd.ExecuteNonQuery();
                                        Console.WriteLine($"Deleted {complaintsDeleted} complaints for student {studentId}");
                                    }
                                }

                                // Step 3: Now delete the student
                                string deleteStudentQuery = "DELETE FROM [dbo].[TotalStudents] WHERE StudentID = @StudentID";
                                using (SqlCommand deleteStudentCmd = new SqlCommand(deleteStudentQuery, conn, transaction))
                                {
                                    deleteStudentCmd.Parameters.AddWithValue("@StudentID", studentId);
                                    int rowsAffected = deleteStudentCmd.ExecuteNonQuery();

                                    if (rowsAffected == 0)
                                    {
                                        throw new Exception("Student not found or already deleted.");
                                    }
                                }

                                // Commit transaction if everything succeeded
                                transaction.Commit();

                                MessageBox.Show("Student deleted successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Error during deletion: " + ex.Message, ex);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot delete this student because they have related records in other tables.\n\n" +
                                   "Please delete all related records (complaints, etc.) first.",
                                   "Foreign Key Constraint Error",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database error while deleting student: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStats()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string totalQuery = "SELECT COUNT(*) FROM [dbo].[TotalStudents]";
                    using (SqlCommand cmd = new SqlCommand(totalQuery, conn))
                    {
                        int total = (int)cmd.ExecuteScalar();
                        UpdateStatCard("TotalStudents", total.ToString());
                    }

                    string activeQuery = "SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Status = 'Active'";
                    using (SqlCommand cmd = new SqlCommand(activeQuery, conn))
                    {
                        int active = (int)cmd.ExecuteScalar();
                        UpdateStatCard("ActiveStudents", active.ToString());
                    }

                    string inactiveQuery = "SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Status = 'Inactive'";
                    using (SqlCommand cmd = new SqlCommand(inactiveQuery, conn))
                    {
                        int inactive = (int)cmd.ExecuteScalar();
                        UpdateStatCard("InactiveStudents", inactive.ToString());
                    }

                    string leftQuery = "SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Status = 'Left'";
                    using (SqlCommand cmd = new SqlCommand(leftQuery, conn))
                    {
                        int left = (int)cmd.ExecuteScalar();
                        UpdateStatCard("LeftStudents", left.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating stats: " + ex.Message);
            }
        }

        private void UpdateStatCard(string cardName, string value)
        {
            foreach (Control ctrl in statsPanel.Controls)
            {
                if (ctrl is Panel panel)
                {
                    foreach (Control innerCtrl in panel.Controls)
                    {
                        if (innerCtrl is Label label && label.Name == cardName)
                        {
                            label.Text = value;
                            return;
                        }
                    }
                }
            }
        }

        private void SearchStudents(string searchTerm)
        {
            try
            {
                dataGridView.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT StudentID, Student_Name, [Father's_Name], [Mother's_Name], Mobile_Number, Email, Course, Batch, Address, Status 
                                    FROM [dbo].[TotalStudents] 
                                    WHERE Student_Name LIKE @search 
                                       OR [Father's_Name] LIKE @search 
                                       OR [Mother's_Name] LIKE @search 
                                       OR Mobile_Number LIKE @search 
                                       OR Email LIKE @search 
                                       OR Course LIKE @search 
                                       OR Batch LIKE @search 
                                       OR Address LIKE @search 
                                       OR Status LIKE @search
                                    ORDER BY StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = "%" + searchTerm + "%";

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dataGridView.Rows.Add(
                                    reader["StudentID"].ToString(),
                                    reader["Student_Name"].ToString(),
                                    reader["Father's_Name"]?.ToString() ?? "",
                                    reader["Mother's_Name"]?.ToString() ?? "",
                                    reader["Mobile_Number"].ToString(),
                                    reader["Email"].ToString(),
                                    reader["Course"].ToString(),
                                    reader["Batch"].ToString(),
                                    reader["Address"]?.ToString() ?? "",
                                    reader["Status"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Active":
                        e.CellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                    case "Inactive":
                        e.CellStyle.ForeColor = Color.FromArgb(241, 196, 15);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                    case "Left":
                        e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadStudents();
            }
            else
            {
                SearchStudents(searchTerm);
            }
        }

        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            isUpdateMode = false;
            selectedStudentId = 0;
            ClearAddUpdateFields();

            addUpdatePanel.Visible = true;
            dataGridView.Location = new Point(10, 650);
            dataGridView.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 700);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                isUpdateMode = true;
                selectedStudentId = Convert.ToInt32(selectedRow.Cells["StudentID"].Value);

                txtName.Text = selectedRow.Cells["Student_Name"].Value.ToString();
                txtFatherName.Text = selectedRow.Cells["Fathers_Name"].Value?.ToString() ?? "";
                txtMotherName.Text = selectedRow.Cells["Mothers_Name"].Value?.ToString() ?? "";
                txtMobile.Text = selectedRow.Cells["Mobile_Number"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                txtCourse.Text = selectedRow.Cells["Course"].Value.ToString();
                txtBatch.Text = selectedRow.Cells["Batch"].Value.ToString();
                txtAddress.Text = selectedRow.Cells["Address"].Value?.ToString() ?? "";
                cmbStatus.SelectedItem = selectedRow.Cells["Status"].Value.ToString();

                addUpdatePanel.Visible = true;
                dataGridView.Location = new Point(10, 650);
                dataGridView.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 700);
            }
            else
            {
                MessageBox.Show("Please select a student to update!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Student Name is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMobile.Text))
            {
                MessageBox.Show("Mobile number is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCourse.Text))
            {
                MessageBox.Show("Course is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBatch.Text))
            {
                MessageBox.Show("Batch is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isUpdateMode)
            {
                UpdateStudent();
            }
            else
            {
                AddStudent();
            }

            LoadStudents();
            addUpdatePanel.Visible = false;
            dataGridView.Location = new Point(10, 360);
            dataGridView.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 410);
            ClearAddUpdateFields();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            addUpdatePanel.Visible = false;
            dataGridView.Location = new Point(10, 360);
            dataGridView.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 410);
            ClearAddUpdateFields();
        }

        private void ClearAddUpdateFields()
        {
            txtName.Text = "";
            txtFatherName.Text = "";
            txtMotherName.Text = "";
            txtMobile.Text = "";
            txtEmail.Text = "";
            txtCourse.Text = "";
            txtBatch.Text = "";
            txtAddress.Text = "";
            cmbStatus.SelectedIndex = 0;
        }

        // ==================== FIXED: BtnDelete_Click with Better Handling ====================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                int studentId = Convert.ToInt32(selectedRow.Cells["StudentID"].Value);
                string studentName = selectedRow.Cells["Student_Name"].Value.ToString();

                // First, check if student has complaints
                int complaintCount = 0;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Complaint WHERE StudentID = @StudentID";
                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        complaintCount = (int)cmd.ExecuteScalar();
                    }
                }

                string message;
                if (complaintCount > 0)
                {
                    message = $"⚠️ WARNING: This student has {complaintCount} complaint(s).\n\n" +
                              "Deleting this student will also delete all their complaints PERMANENTLY.\n\n" +
                              $"Are you sure you want to delete {studentName}?";
                }
                else
                {
                    message = $"Are you sure you want to delete {studentName}?";
                }

                DialogResult result = MessageBox.Show(message, "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DeleteStudent(studentId);
                    LoadStudents();
                }
            }
            else
            {
                MessageBox.Show("Please select a student to delete!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnViewDetails_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string studentId = selectedRow.Cells["StudentID"].Value.ToString();
                string name = selectedRow.Cells["Student_Name"].Value.ToString();
                string fatherName = selectedRow.Cells["Fathers_Name"].Value?.ToString() ?? "N/A";
                string motherName = selectedRow.Cells["Mothers_Name"].Value?.ToString() ?? "N/A";
                string mobile = selectedRow.Cells["Mobile_Number"].Value.ToString();
                string email = selectedRow.Cells["Email"].Value.ToString();
                string course = selectedRow.Cells["Course"].Value.ToString();
                string batch = selectedRow.Cells["Batch"].Value.ToString();
                string address = selectedRow.Cells["Address"].Value?.ToString() ?? "N/A";
                string status = selectedRow.Cells["Status"].Value.ToString();

                string details = $"Student ID: {studentId}\n" +
                               $"Name: {name}\n" +
                               $"Father's Name: {fatherName}\n" +
                               $"Mother's Name: {motherName}\n" +
                               $"Mobile: {mobile}\n" +
                               $"Email: {email}\n" +
                               $"Course: {course}\n" +
                               $"Batch: {batch}\n" +
                               $"Address: {address}\n" +
                               $"Status: {status}";

                MessageBox.Show(details, "Student Details",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a student to view details!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Student_Resize(object sender, EventArgs e)
        {
            headerPanel.Width = this.ClientSize.Width - 20;
            statsPanel.Width = this.ClientSize.Width - 20;
            searchPanel.Width = this.ClientSize.Width - 20;
            addUpdatePanel.Width = this.ClientSize.Width - 20;

            if (addUpdatePanel.Visible)
            {
                dataGridView.Location = new Point(10, 650);
                dataGridView.Height = this.ClientSize.Height - 700;
            }
            else
            {
                dataGridView.Location = new Point(10, 360);
                dataGridView.Height = this.ClientSize.Height - 410;
            }

            dataGridView.Width = this.ClientSize.Width - 20;

            // Reposition action buttons
            btnAddStudent.Location = new Point(300, 30);
            btnUpdate.Location = new Point(460, 30);
            btnDelete.Location = new Point(570, 30);
            btnViewDetails.Location = new Point(680, 30);
        }
    }
}