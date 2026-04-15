using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace GSP_Hostel_Management
{
    public partial class Allocation : Form
    {
        // Database connection string
        private string connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        // UI Controls
        private Panel headerPanel;
        private Panel statsPanel;
        private Panel roomTypePanel;
        private Panel searchPanel;
        private DataGridView dataGridView;
        private TextBox txtSearch;
        private Button btnAllocate;
        private Button btnShift;
        private Button btnRelease;
        private Button btnRefresh;
        private Label lblAllocationTitle;
        private ComboBox cmbFilterStatus;

        // Allocation Form Controls
        private GroupBox grpAllocation;
        private ComboBox cmbStudent;
        private ComboBox cmbRoom;
        private DateTimePicker dtpAllocationDate;
        private TextBox txtRemarks;
        private Button btnSaveAllocation;
        private Button btnCancel;

        // Statistics Labels
        private Label lblTotalStudents;
        private Label lblAllocatedStudents;
        private Label lblAvailableRooms;
        private Label lblOccupiedRooms;

        // Room Type Stats
        private Label lblSingleOccupied;
        private Label lblDoubleOccupied;
        private Label lblTripleOccupied;
        private Label lblDormitoryOccupied;

        public Allocation()
        {
            InitializeComponent();
            SetupForm();
            LoadAllocationData();
            LoadStudents();
            LoadRooms();
            this.Resize += AllocationDashboard_Resize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupForm()
        {
            this.Text = "Room Allocation Dashboard";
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
                Text = "🏠 Room Allocation Dashboard",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Size = new Size(400, 40),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            headerPanel.Controls.Add(lblTitle);

            // Statistics Panel - Main Stats
            statsPanel = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(this.ClientSize.Width, 110),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Main Stat Cards
            CreateMainStatCards();

            // Room Type Statistics Panel
            roomTypePanel = new Panel
            {
                Location = new Point(0, 200),
                Size = new Size(this.ClientSize.Width, 90),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            CreateRoomTypeStats();

            // Allocation Form GroupBox
            grpAllocation = new GroupBox
            {
                Text = "➕ New Allocation / Shift Room",
                Location = new Point(0, 300),
                Size = new Size(this.ClientSize.Width, 170),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Visible = false,
                Padding = new Padding(10)
            };

            SetupAllocationForm();

            // Search and Filter Panel
            searchPanel = new Panel
            {
                Location = new Point(0, 480),
                Size = new Size(this.ClientSize.Width, 60),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            SetupSearchPanel();

            // DataGridView Title
            lblAllocationTitle = new Label
            {
                Text = "📋 Current Room Allocations",
                Location = new Point(10, 550),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(250, 30),
                ForeColor = Color.FromArgb(52, 73, 94),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            // DataGridView
            dataGridView = new DataGridView
            {
                Location = new Point(0, 590),
                Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 660),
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

            // Action Buttons Panel
            Panel buttonPanel = new Panel
            {
                Location = new Point(0, this.ClientSize.Height - 50),
                Size = new Size(this.ClientSize.Width, 50),
                BackColor = Color.FromArgb(52, 73, 94),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnAllocate = CreateButton("➕ New Allocation", new Point(buttonPanel.Width - 360, 10), Color.FromArgb(46, 204, 113), 130);
            btnShift = CreateButton("🔄 Shift Room", new Point(buttonPanel.Width - 220, 10), Color.FromArgb(52, 152, 219), 120);
            btnRelease = CreateButton("🚪 Release", new Point(buttonPanel.Width - 90, 10), Color.FromArgb(231, 76, 60), 100);

            btnAllocate.Click += BtnAllocate_Click;
            btnShift.Click += BtnShift_Click;
            btnRelease.Click += BtnRelease_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnAllocate, btnShift, btnRelease });

            // Add all controls to form
            this.Controls.AddRange(new Control[] {
                headerPanel, statsPanel, roomTypePanel, grpAllocation,
                searchPanel, lblAllocationTitle, dataGridView, buttonPanel
            });
        }

        private void CreateMainStatCards()
        {
            string[] titles = { "Total Students", "Allocated", "Available Rooms", "Occupied Rooms" };
            string[] values = { "1", "1", "1", "0" };
            Color[] colors = { Color.FromArgb(52, 152, 219), Color.FromArgb(46, 204, 113),
                              Color.FromArgb(155, 89, 182), Color.FromArgb(241, 196, 15) };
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
                    case 0: lblTotalStudents = lblValue; break;
                    case 1: lblAllocatedStudents = lblValue; break;
                    case 2: lblAvailableRooms = lblValue; break;
                    case 3: lblOccupiedRooms = lblValue; break;
                }
            }
        }

        private void CreateRoomTypeStats()
        {
            Label lblTitle = new Label
            {
                Text = "📊 Room Type Occupancy",
                Location = new Point(20, 15),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(180, 90),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            roomTypePanel.Controls.Add(lblTitle);

            string[] types = { "Single Rooms", "Double Rooms", "Triple Rooms", "Dormitory" };
            string[] values = { "0/0", "0/0", "1/1", "0/0" };
            Color[] colors = { Color.FromArgb(52, 152, 219), Color.FromArgb(46, 204, 113),
                              Color.FromArgb(155, 89, 182), Color.FromArgb(241, 196, 15) };
            int cardWidth = (roomTypePanel.Width - 120) / 4;

            for (int i = 0; i < 4; i++)
            {
                int xPos = 200 + (i * (cardWidth + 15));

                Panel card = new Panel
                {
                    Location = new Point(xPos, 10),
                    Size = new Size(cardWidth, 60),
                    BackColor = colors[i],
                    Anchor = AnchorStyles.Top | AnchorStyles.Left
                };

                Label lblType = new Label
                {
                    Text = types[i],
                    Location = new Point(8, 8),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Size = new Size(cardWidth - 16, 18),
                    ForeColor = Color.White
                };

                Label lblValue = new Label
                {
                    Text = values[i],
                    Location = new Point(8, 30),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    Size = new Size(cardWidth - 16, 22),
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleRight,
                    Name = "lbl" + types[i].Replace(" ", "")
                };

                card.Controls.Add(lblType);
                card.Controls.Add(lblValue);
                roomTypePanel.Controls.Add(card);

                // Store references
                switch (i)
                {
                    case 0: lblSingleOccupied = lblValue; break;
                    case 1: lblDoubleOccupied = lblValue; break;
                    case 2: lblTripleOccupied = lblValue; break;
                    case 3: lblDormitoryOccupied = lblValue; break;
                }
            }
        }

        private void SetupAllocationForm()
        {
            int yPos = 30;

            // Row 1: Student and Room
            Label lblStudent = new Label
            {
                Text = "Student:",
                Location = new Point(20, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(60, 25)
            };

            cmbStudent = new ComboBox
            {
                Location = new Point(85, yPos),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblRoom = new Label
            {
                Text = "Room:",
                Location = new Point(300, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(50, 25)
            };

            cmbRoom = new ComboBox
            {
                Location = new Point(355, yPos),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Row 2: Date and Remarks
            yPos += 35;
            Label lblDate = new Label
            {
                Text = "Date:",
                Location = new Point(20, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(60, 25)
            };

            dtpAllocationDate = new DateTimePicker
            {
                Location = new Point(85, yPos),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9),
                Format = DateTimePickerFormat.Short
            };

            Label lblRemarks = new Label
            {
                Text = "Remarks:",
                Location = new Point(300, yPos),
                Font = new Font("Segoe UI", 9),
                Size = new Size(60, 25)
            };

            txtRemarks = new TextBox
            {
                Location = new Point(365, yPos),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 9)
            };

            // Row 3: Buttons
            yPos += 40;
            btnSaveAllocation = CreateButton("💾 Save", new Point(300, yPos), Color.FromArgb(46, 204, 113), 100);
            btnCancel = CreateButton("❌ Cancel", new Point(420, yPos), Color.FromArgb(149, 165, 166), 100);

            btnSaveAllocation.Click += BtnSaveAllocation_Click;
            btnCancel.Click += BtnCancel_Click;

            grpAllocation.Controls.AddRange(new Control[] {
                lblStudent, cmbStudent, lblRoom, cmbRoom,
                lblDate, dtpAllocationDate, lblRemarks, txtRemarks,
                btnSaveAllocation, btnCancel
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
            cmbFilterStatus.Items.AddRange(new string[] { "All", "Active", "Released", "Transferred" });
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

            btnRefresh = CreateButton("🔄 Refresh", new Point(520, 12), Color.FromArgb(52, 152, 219), 100);
            btnRefresh.Click += BtnRefresh_Click;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilter, cmbFilterStatus, btnRefresh });
        }

        private void SetupDataGridViewColumns()
        {
            dataGridView.Columns.Clear();

            dataGridView.Columns.Add("StudentName", "Student Name");
            dataGridView.Columns.Add("RoomNumber", "Room No.");
            dataGridView.Columns.Add("RoomType", "Room Type");
            dataGridView.Columns.Add("AllocationDate", "Allocation Date");
            dataGridView.Columns.Add("Status", "Status");
            dataGridView.Columns.Add("Remarks", "Remarks");

            // Hidden columns for IDs
            DataGridViewTextBoxColumn colAllocationID = new DataGridViewTextBoxColumn();
            colAllocationID.Name = "AllocationID";
            colAllocationID.HeaderText = "Allocation ID";
            colAllocationID.Visible = false;
            dataGridView.Columns.Add(colAllocationID);

            DataGridViewTextBoxColumn colStudentID = new DataGridViewTextBoxColumn();
            colStudentID.Name = "StudentID";
            colStudentID.HeaderText = "Student ID";
            colStudentID.Visible = false;
            dataGridView.Columns.Add(colStudentID);

            DataGridViewTextBoxColumn colRoomID = new DataGridViewTextBoxColumn();
            colRoomID.Name = "RoomID";
            colRoomID.HeaderText = "Room ID";
            colRoomID.Visible = false;
            dataGridView.Columns.Add(colRoomID);

            // Set column styles
            dataGridView.Columns["StudentName"].FillWeight = 25;
            dataGridView.Columns["RoomNumber"].FillWeight = 10;
            dataGridView.Columns["RoomType"].FillWeight = 15;
            dataGridView.Columns["AllocationDate"].FillWeight = 15;
            dataGridView.Columns["Status"].FillWeight = 10;
            dataGridView.Columns["Remarks"].FillWeight = 25;

            // Add cell formatting for status colors
            dataGridView.CellFormatting += DataGridView_CellFormatting;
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

        // ==================== DATABASE OPERATIONS ====================

        private void LoadAllocationData()
        {
            try
            {
                dataGridView.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            RA.AllocationID,
                            RA.StudentID,
                            RA.RoomID,
                            RA.Student_Name AS StudentName,
                            RA.RoomNumber,
                            R.RoomType,
                            CONVERT(VARCHAR, RA.AllocationDate, 105) AS AllocationDate,
                            RA.Status,
                            RA.Remarks
                        FROM RoomAllocation RA
                        INNER JOIN Rooms R ON RA.RoomID = R.RoomID
                        WHERE RA.Status = 'Active'
                        ORDER BY RA.AllocationDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataGridView.Rows.Add(
                                reader["StudentName"],
                                reader["RoomNumber"],
                                reader["RoomType"],
                                reader["AllocationDate"],
                                reader["Status"],
                                reader["Remarks"]?.ToString() ?? "",
                                reader["AllocationID"],
                                reader["StudentID"],
                                reader["RoomID"]
                            );
                        }
                    }
                }

                UpdateAllStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading allocations: " + ex.Message, "Database Error",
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
                    string query = @"
                        SELECT StudentID, Student_Name 
                        FROM TotalStudents 
                        WHERE Status = 'Active'
                        AND StudentID NOT IN (
                            SELECT StudentID FROM RoomAllocation WHERE Status = 'Active'
                        )
                        ORDER BY Student_Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new { Text = reader["Student_Name"].ToString(), Value = reader["StudentID"] };
                            cmbStudent.Items.Add(item);
                        }
                    }
                }

                if (cmbStudent.Items.Count > 0)
                    cmbStudent.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRooms()
        {
            try
            {
                cmbRoom.Items.Clear();
                cmbRoom.DisplayMember = "Text";
                cmbRoom.ValueMember = "Value";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            R.RoomID, 
                            R.RoomNumber + ' - ' + R.RoomType + ' (Vacant: ' + 
                            CAST((R.Capacity - ISNULL(RA.Occupied, 0)) AS VARCHAR) + ')' AS RoomDisplay
                        FROM Rooms R
                        CROSS APPLY (
                            SELECT COUNT(*) AS Occupied 
                            FROM RoomAllocation 
                            WHERE RoomID = R.RoomID AND Status = 'Active'
                        ) RA
                        WHERE R.Status IN ('Available', 'Partial') 
                          AND R.IsActive = 1
                          AND R.Capacity > ISNULL(RA.Occupied, 0)
                        ORDER BY R.RoomNumber";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new { Text = reader["RoomDisplay"].ToString(), Value = reader["RoomID"] };
                            cmbRoom.Items.Add(item);
                        }
                    }
                }

                if (cmbRoom.Items.Count > 0)
                    cmbRoom.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAllocation()
        {
            try
            {
                if (cmbStudent.SelectedItem == null || cmbRoom.SelectedItem == null)
                {
                    MessageBox.Show("Please select both student and room.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dynamic selectedStudent = cmbStudent.SelectedItem;
                dynamic selectedRoom = cmbRoom.SelectedItem;
                int studentId = selectedStudent.Value;
                int roomId = selectedRoom.Value;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get student name and room number
                    string studentName = "";
                    string roomNumber = "";

                    SqlCommand cmdStudent = new SqlCommand("SELECT Student_Name FROM TotalStudents WHERE StudentID = @StudentID", conn);
                    cmdStudent.Parameters.AddWithValue("@StudentID", studentId);
                    studentName = cmdStudent.ExecuteScalar().ToString();

                    SqlCommand cmdRoom = new SqlCommand("SELECT RoomNumber FROM Rooms WHERE RoomID = @RoomID", conn);
                    cmdRoom.Parameters.AddWithValue("@RoomID", roomId);
                    roomNumber = cmdRoom.ExecuteScalar().ToString();

                    // Insert allocation
                    string query = @"
                        INSERT INTO RoomAllocation 
                        (StudentID, RoomID, RoomNumber, Student_Name, AllocationDate, Remarks, Status) 
                        VALUES 
                        (@StudentID, @RoomID, @RoomNumber, @StudentName, @AllocationDate, @Remarks, 'Active')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                        cmd.Parameters.AddWithValue("@StudentName", studentName);
                        cmd.Parameters.AddWithValue("@AllocationDate", dtpAllocationDate.Value);
                        cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(txtRemarks.Text) ? DBNull.Value : (object)txtRemarks.Text);

                        cmd.ExecuteNonQuery();
                    }

                    // Update room status if full
                    string checkRoomQuery = @"
                        UPDATE Rooms 
                        SET Status = CASE 
                            WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @RoomID AND Status = 'Active') >= Capacity 
                            THEN 'Occupied' 
                            ELSE 'Partial' 
                        END
                        WHERE RoomID = @RoomID";

                    using (SqlCommand cmd = new SqlCommand(checkRoomQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room allocated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh data
                LoadAllocationData();
                LoadStudents();
                LoadRooms();
                ClearAllocationForm();
                grpAllocation.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving allocation: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShiftRoom()
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an allocation to shift.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int allocationId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["AllocationID"].Value);
                int studentId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["StudentID"].Value);
                int oldRoomId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["RoomID"].Value);
                string studentName = dataGridView.SelectedRows[0].Cells["StudentName"].Value.ToString();

                if (cmbRoom.SelectedItem == null)
                {
                    MessageBox.Show("Please select a new room.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dynamic selectedRoom = cmbRoom.SelectedItem;
                int newRoomId = selectedRoom.Value;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get new room number
                    string newRoomNumber = "";
                    SqlCommand cmdRoom = new SqlCommand("SELECT RoomNumber FROM Rooms WHERE RoomID = @RoomID", conn);
                    cmdRoom.Parameters.AddWithValue("@RoomID", newRoomId);
                    newRoomNumber = cmdRoom.ExecuteScalar().ToString();

                    // Update old allocation to Transferred
                    string updateOldQuery = @"
                        UPDATE RoomAllocation 
                        SET Status = 'Transferred', ReleaseDate = GETDATE(), Remarks = 'Shifted to room ' + @NewRoomNumber
                        WHERE AllocationID = @AllocationID";

                    using (SqlCommand cmd = new SqlCommand(updateOldQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@AllocationID", allocationId);
                        cmd.Parameters.AddWithValue("@NewRoomNumber", newRoomNumber);
                        cmd.ExecuteNonQuery();
                    }

                    // Create new allocation
                    string insertNewQuery = @"
                        INSERT INTO RoomAllocation 
                        (StudentID, RoomID, RoomNumber, Student_Name, AllocationDate, Remarks, Status) 
                        VALUES 
                        (@StudentID, @RoomID, @RoomNumber, @StudentName, GETDATE(), @Remarks, 'Active')";

                    using (SqlCommand cmd = new SqlCommand(insertNewQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        cmd.Parameters.AddWithValue("@RoomID", newRoomId);
                        cmd.Parameters.AddWithValue("@RoomNumber", newRoomNumber);
                        cmd.Parameters.AddWithValue("@StudentName", studentName);
                        cmd.Parameters.AddWithValue("@Remarks", "Shifted from previous room");

                        cmd.ExecuteNonQuery();
                    }

                    // Update old room status
                    string updateOldRoomQuery = @"
                        UPDATE Rooms 
                        SET Status = CASE 
                            WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @OldRoomID AND Status = 'Active') >= Capacity 
                            THEN 'Occupied' 
                            ELSE 'Partial' 
                        END
                        WHERE RoomID = @OldRoomID";

                    using (SqlCommand cmd = new SqlCommand(updateOldRoomQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@OldRoomID", oldRoomId);
                        cmd.ExecuteNonQuery();
                    }

                    // Update new room status
                    string updateNewRoomQuery = @"
                        UPDATE Rooms 
                        SET Status = CASE 
                            WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @NewRoomID AND Status = 'Active') >= Capacity 
                            THEN 'Occupied' 
                            ELSE 'Partial' 
                        END
                        WHERE RoomID = @NewRoomID";

                    using (SqlCommand cmd = new SqlCommand(updateNewRoomQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewRoomID", newRoomId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room shifted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadAllocationData();
                LoadStudents();
                LoadRooms();
                ClearAllocationForm();
                grpAllocation.Visible = false;
                cmbStudent.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error shifting room: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReleaseRoom()
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an allocation to release.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to release this room?",
                "Confirm Release", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int allocationId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["AllocationID"].Value);
                    int roomId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["RoomID"].Value);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // Update allocation
                        string updateQuery = @"
                            UPDATE RoomAllocation 
                            SET Status = 'Released', ReleaseDate = GETDATE()
                            WHERE AllocationID = @AllocationID";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@AllocationID", allocationId);
                            cmd.ExecuteNonQuery();
                        }

                        // Update room status
                        string updateRoomQuery = @"
                            UPDATE Rooms 
                            SET Status = CASE 
                                WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @RoomID AND Status = 'Active') >= Capacity 
                                THEN 'Occupied' 
                                WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @RoomID AND Status = 'Active') > 0 
                                THEN 'Partial' 
                                ELSE 'Available' 
                            END
                            WHERE RoomID = @RoomID";

                        using (SqlCommand cmd = new SqlCommand(updateRoomQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@RoomID", roomId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Room released successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadAllocationData();
                    LoadStudents();
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error releasing room: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateAllStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Active Students
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TotalStudents WHERE Status = 'Active'", conn))
                        lblTotalStudents.Text = cmd.ExecuteScalar().ToString();

                    // Allocated Students
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE Status = 'Active'", conn))
                        lblAllocatedStudents.Text = cmd.ExecuteScalar().ToString();

                    // Available Rooms
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status IN ('Available', 'Partial') AND IsActive = 1", conn))
                        lblAvailableRooms.Text = cmd.ExecuteScalar().ToString();

                    // Occupied Rooms
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied' AND IsActive = 1", conn))
                        lblOccupiedRooms.Text = cmd.ExecuteScalar().ToString();

                    // Room Type Statistics
                    UpdateRoomTypeStats(conn);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating stats: " + ex.Message);
            }
        }

        private void UpdateRoomTypeStats(SqlConnection conn)
        {
            // Single Rooms
            string singleQuery = @"
                SELECT 
                    ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType = 'Single' AND RA.Status = 'Active'), 0) AS Occupied,
                    (SELECT COUNT(*) FROM Rooms WHERE RoomType = 'Single' AND IsActive = 1) AS Total";

            using (SqlCommand cmd = new SqlCommand(singleQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    int occupied = reader.GetInt32(0);
                    int total = reader.GetInt32(1);
                    lblSingleOccupied.Text = $"{occupied}/{total}";
                }
            }

            // Double Rooms
            string doubleQuery = @"
                SELECT 
                    ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType = 'Double' AND RA.Status = 'Active'), 0) AS Occupied,
                    (SELECT COUNT(*) FROM Rooms WHERE RoomType = 'Double' AND IsActive = 1) AS Total";

            using (SqlCommand cmd = new SqlCommand(doubleQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    int occupied = reader.GetInt32(0);
                    int total = reader.GetInt32(1);
                    lblDoubleOccupied.Text = $"{occupied}/{total}";
                }
            }

            // Triple Rooms
            string tripleQuery = @"
                SELECT 
                    ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType = 'Triple' AND RA.Status = 'Active'), 0) AS Occupied,
                    (SELECT COUNT(*) FROM Rooms WHERE RoomType = 'Triple' AND IsActive = 1) AS Total";

            using (SqlCommand cmd = new SqlCommand(tripleQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    int occupied = reader.GetInt32(0);
                    int total = reader.GetInt32(1);
                    lblTripleOccupied.Text = $"{occupied}/{total}";
                }
            }

            // Dormitory
            string dormQuery = @"
                SELECT 
                    ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType LIKE '%Dormitory%' AND RA.Status = 'Active'), 0) AS Occupied,
                    (SELECT COUNT(*) FROM Rooms WHERE RoomType LIKE '%Dormitory%' AND IsActive = 1) AS Total";

            using (SqlCommand cmd = new SqlCommand(dormQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    int occupied = reader.GetInt32(0);
                    int total = reader.GetInt32(1);
                    lblDormitoryOccupied.Text = $"{occupied}/{total}";
                }
            }
        }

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
                            RA.AllocationID,
                            RA.StudentID,
                            RA.RoomID,
                            RA.Student_Name AS StudentName,
                            RA.RoomNumber,
                            R.RoomType,
                            CONVERT(VARCHAR, RA.AllocationDate, 105) AS AllocationDate,
                            RA.Status,
                            RA.Remarks
                        FROM RoomAllocation RA
                        INNER JOIN Rooms R ON RA.RoomID = R.RoomID
                        WHERE (@Status = 'All' OR RA.Status = @Status)
                        AND (RA.Student_Name LIKE @Search OR RA.RoomNumber LIKE @Search)
                        ORDER BY RA.AllocationDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dataGridView.Rows.Add(
                                    reader["StudentName"],
                                    reader["RoomNumber"],
                                    reader["RoomType"],
                                    reader["AllocationDate"],
                                    reader["Status"],
                                    reader["Remarks"]?.ToString() ?? "",
                                    reader["AllocationID"],
                                    reader["StudentID"],
                                    reader["RoomID"]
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

        private void ClearAllocationForm()
        {
            cmbStudent.SelectedIndex = -1;
            cmbRoom.SelectedIndex = -1;
            dtpAllocationDate.Value = DateTime.Now;
            txtRemarks.Clear();
        }

        // ==================== EVENT HANDLERS ====================

        private void BtnAllocate_Click(object sender, EventArgs e)
        {
            grpAllocation.Text = "➕ New Room Allocation";
            grpAllocation.Visible = true;
            cmbStudent.Enabled = true;
            ClearAllocationForm();
            LoadStudents();
            LoadRooms();
        }

        private void BtnShift_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                grpAllocation.Text = "🔄 Shift to Another Room";
                grpAllocation.Visible = true;
                ClearAllocationForm();
                LoadRooms();

                // Pre-select the student
                string studentName = dataGridView.SelectedRows[0].Cells["StudentName"].Value.ToString();
                foreach (var item in cmbStudent.Items)
                {
                    dynamic student = item;
                    if (student.Text == studentName)
                    {
                        cmbStudent.SelectedItem = item;
                        cmbStudent.Enabled = false;
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an allocation to shift.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRelease_Click(object sender, EventArgs e)
        {
            ReleaseRoom();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllocationData();
            LoadStudents();
            LoadRooms();
        }

        private void BtnSaveAllocation_Click(object sender, EventArgs e)
        {
            if (grpAllocation.Text.Contains("New"))
                SaveAllocation();
            else if (grpAllocation.Text.Contains("Shift"))
                ShiftRoom();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            grpAllocation.Visible = false;
            cmbStudent.Enabled = true;
            ClearAllocationForm();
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
            if (dataGridView.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Active":
                        e.CellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                    case "Released":
                        e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                    case "Transferred":
                        e.CellStyle.ForeColor = Color.FromArgb(52, 152, 219);
                        e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold);
                        break;
                }
            }
        }

        private void AllocationDashboard_Resize(object sender, EventArgs e)
        {
            // Update control sizes
            headerPanel.Width = this.ClientSize.Width;
            statsPanel.Width = this.ClientSize.Width;
            roomTypePanel.Width = this.ClientSize.Width;
            grpAllocation.Width = this.ClientSize.Width;
            searchPanel.Width = this.ClientSize.Width;
            dataGridView.Width = this.ClientSize.Width;
            dataGridView.Height = this.ClientSize.Height - 660;

            // Update button panel
            Panel buttonPanel = (Panel)this.Controls[this.Controls.Count - 1];
            buttonPanel.Location = new Point(0, this.ClientSize.Height - 50);
            buttonPanel.Width = this.ClientSize.Width;

            btnAllocate.Location = new Point(buttonPanel.Width - 360, 10);
            btnShift.Location = new Point(buttonPanel.Width - 220, 10);
            btnRelease.Location = new Point(buttonPanel.Width - 90, 10);
        }

        private void Allocation_Load(object sender, EventArgs e)
        {

        }
    }
}