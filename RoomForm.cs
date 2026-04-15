using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace GSP_Hostel_Management
{
    public partial class RoomForm : Form
    {
        // Database connection string
        private string connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        // UI Controls
        private Panel contentPanel;
        private Panel statsPanel;
        private GroupBox grpRoomDetails;
        private DataGridView dgvRooms;

        // Room Details Controls
        private TextBox txtRoomNumber;
        private ComboBox cmbRoomType;
        private NumericUpDown nudCapacity;
        private ComboBox cmbStatus;
        private TextBox txtDescription;

        // Buttons
        private Button btnAddRoom;
        private Button btnUpdateRoom;
        private Button btnDeleteRoom;
        private Button btnClear;

        // Statistics Labels
       // private Label lblTotalRooms;
        //private Label lblAvailableRooms;
       // private Label lblOccupiedRooms;
       // private Label lblMaintenanceRooms;

        public RoomForm()
        {
            InitializeComponent();
            SetupForm();
            LoadRoomData();
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupForm()
        {
            this.Text = "Hostel Management System - Room Management";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 245);

            // Content Panel
            contentPanel = new Panel
            {
                Size = new Size(this.ClientSize.Width, this.ClientSize.Height),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(240, 240, 245),
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            SetupRoomManagementUI();
            this.Controls.Add(contentPanel);
            this.Resize += Form_Resize;
        }

        private void SetupRoomManagementUI()
        {
            // Statistics Panel
            statsPanel = new Panel
            {
                Size = new Size(contentPanel.Width - 40, 120),
                Location = new Point(20, 20),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            CreateStatCards();

            // Room Details GroupBox
            grpRoomDetails = new GroupBox
            {
                Text = "Room Details",
                Size = new Size(contentPanel.Width - 40, 280),
                Location = new Point(20, 160),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Row 1: Room Number and Room Type
            Label lblRoomNumber = new Label { Text = "Room Number:", Location = new Point(20, 30), Size = new Size(100, 25), Font = new Font("Segoe UI", 10) };
            txtRoomNumber = new TextBox { Location = new Point(130, 30), Size = new Size(150, 25), Font = new Font("Segoe UI", 10) };

            Label lblRoomType = new Label { Text = "Room Type:", Location = new Point(300, 30), Size = new Size(100, 25), Font = new Font("Segoe UI", 10) };
            cmbRoomType = new ComboBox
            {
                Location = new Point(410, 30),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRoomType.Items.AddRange(new string[] { "Single", "Double", "Triple", "Dormitory (4 beds)", "Dormitory (6 beds)" });

            // Row 2: Capacity and Status
            Label lblCapacity = new Label { Text = "Capacity:", Location = new Point(20, 70), Size = new Size(100, 25), Font = new Font("Segoe UI", 10) };
            nudCapacity = new NumericUpDown
            {
                Location = new Point(130, 70),
                Size = new Size(80, 25),
                Minimum = 1,
                Maximum = 10,
                Value = 1,
                Font = new Font("Segoe UI", 10)
            };

            Label lblStatus = new Label { Text = "Status:", Location = new Point(300, 70), Size = new Size(100, 25), Font = new Font("Segoe UI", 10) };
            cmbStatus = new ComboBox
            {
                Location = new Point(410, 70),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new string[] { "Available", "Occupied", "Maintenance", "Reserved" });

            // Row 3: Description
            Label lblDescription = new Label { Text = "Description:", Location = new Point(20, 110), Size = new Size(100, 25), Font = new Font("Segoe UI", 10) };
            txtDescription = new TextBox
            {
                Location = new Point(130, 110),
                Size = new Size(480, 25),
                Font = new Font("Segoe UI", 10)
            };

            // Buttons Row
            btnAddRoom = CreateButton("Add Room", new Point(20, 160), Color.FromArgb(40, 167, 69));
            btnUpdateRoom = CreateButton("Update", new Point(150, 160), Color.FromArgb(0, 123, 255));
            btnDeleteRoom = CreateButton("Delete", new Point(280, 160), Color.FromArgb(220, 53, 69));
            btnClear = CreateButton("Clear", new Point(410, 160), Color.FromArgb(108, 117, 125));

            // Button Click Events
            btnAddRoom.Click += BtnAddRoom_Click;
            btnUpdateRoom.Click += BtnUpdateRoom_Click;
            btnDeleteRoom.Click += BtnDeleteRoom_Click;
            btnClear.Click += BtnClear_Click;

            // Add controls to groupbox
            grpRoomDetails.Controls.AddRange(new Control[] {
                lblRoomNumber, txtRoomNumber, lblRoomType, cmbRoomType,
                lblCapacity, nudCapacity, lblStatus, cmbStatus,
                lblDescription, txtDescription,
                btnAddRoom, btnUpdateRoom, btnDeleteRoom, btnClear
            });

            // DataGridView for Rooms
            dgvRooms = new DataGridView
            {
                Location = new Point(20, 460),
                Size = new Size(contentPanel.Width - 40, contentPanel.Height - 500),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Segoe UI", 10),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvRooms.CellClick += DgvRooms_CellClick;

            // Setup DataGridView Columns
            SetupDataGridViewColumns();

            // Add all to content panel
            contentPanel.Controls.AddRange(new Control[] { statsPanel, grpRoomDetails, dgvRooms });
        }

        private void SetupDataGridViewColumns()
        {
            dgvRooms.Columns.Clear();
            dgvRooms.Columns.Add("RoomID", "Room ID");
            dgvRooms.Columns["RoomID"].Visible = false;

            dgvRooms.Columns.Add("RoomNumber", "Room Number");
            dgvRooms.Columns.Add("RoomType", "Room Type");
            dgvRooms.Columns.Add("Capacity", "Capacity");
            dgvRooms.Columns.Add("Status", "Status");
            dgvRooms.Columns.Add("Description", "Description");
        }

        private void CreateStatCards()
        {
            string[] titles = { "Total Rooms", "Available Rooms", "Occupied Rooms", "Maintenance Rooms" };
            string[] values = { "0", "0", "0", "0" };
            Color[] colors = { Color.FromArgb(0, 123, 255), Color.FromArgb(40, 167, 69), Color.FromArgb(255, 193, 7), Color.FromArgb(220, 53, 69) };

            int xPos = 20;

            for (int i = 0; i < 4; i++)
            {
                Panel card = new Panel
                {
                    Size = new Size(210, 100),
                    Location = new Point(xPos, 10),
                    BackColor = colors[i],
                    Anchor = AnchorStyles.Top | AnchorStyles.Left
                };

                Label lblTitle = new Label
                {
                    Text = titles[i],
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 12),
                    Location = new Point(15, 15),
                    Size = new Size(170, 25)
                };

                Label lblValue = new Label
                {
                    Text = values[i],
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 24, FontStyle.Bold),
                    Location = new Point(15, 45),
                    Size = new Size(100, 40),
                    Name = "lbl" + titles[i].Replace(" ", "")
                };

                card.Controls.Add(lblTitle);
                card.Controls.Add(lblValue);
                statsPanel.Controls.Add(card);

                xPos += 220;
            }
        }

        private Button CreateButton(string text, Point location, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = new Size(120, 35),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        // ==================== DATABASE OPERATIONS ====================

        private void LoadRoomData()
        {
            try
            {
                dgvRooms.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT RoomID, RoomNumber, RoomType, Capacity, Status, Description FROM Rooms WHERE IsActive = 1 ORDER BY RoomNumber";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvRooms.Rows.Add(
                                reader["RoomID"],
                                reader["RoomNumber"],
                                reader["RoomType"],
                                reader["Capacity"],
                                reader["Status"],
                                reader["Description"]?.ToString() ?? ""
                            );
                        }
                    }
                }

                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddRoom()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Rooms (RoomNumber, RoomType, Capacity, Status, Description) 
                                    VALUES (@RoomNumber, @RoomType, @Capacity, @Status, @Description)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Capacity", (int)nudCapacity.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomData();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique constraint violation
                    MessageBox.Show("Room number already exists! Please use a different room number.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateRoom()
        {
            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a room to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int roomId = Convert.ToInt32(dgvRooms.SelectedRows[0].Cells["RoomID"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Rooms 
                                    SET RoomNumber = @RoomNumber, 
                                        RoomType = @RoomType, 
                                        Capacity = @Capacity, 
                                        Status = @Status, 
                                        Description = @Description,
                                        UpdatedAt = GETDATE()
                                    WHERE RoomID = @RoomID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomId);
                        cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Capacity", (int)nudCapacity.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomData();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    MessageBox.Show("Room number already exists! Please use a different room number.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRoom()
        {
            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a room to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this room?\n\nNote: This will also delete all allocations for this room.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int roomId = Convert.ToInt32(dgvRooms.SelectedRows[0].Cells["RoomID"].Value);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        // Soft delete - just mark as inactive
                        string query = "UPDATE Rooms SET IsActive = 0 WHERE RoomID = @RoomID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@RoomID", roomId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Room deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRoomData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting room: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Rooms
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE IsActive = 1", conn))
                        UpdateStatCard("lblTotalRooms", cmd.ExecuteScalar().ToString());

                    // Available
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available' AND IsActive = 1", conn))
                        UpdateStatCard("lblAvailable", cmd.ExecuteScalar().ToString());

                    // Occupied
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied' AND IsActive = 1", conn))
                        UpdateStatCard("lblOccupied", cmd.ExecuteScalar().ToString());

                    // Maintenance
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Maintenance' AND IsActive = 1", conn))
                        UpdateStatCard("lblMaintenance", cmd.ExecuteScalar().ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating stats: " + ex.Message);
            }
        }

        private void UpdateStatCard(string cardName, string value)
        {
            foreach (Control card in statsPanel.Controls)
            {
                foreach (Control innerCtrl in card.Controls)
                {
                    if (innerCtrl is Label label && label.Name == cardName)
                    {
                        label.Text = value;
                        return;
                    }
                }
            }
        }

        private void ClearFields()
        {
            txtRoomNumber.Clear();
            cmbRoomType.SelectedIndex = -1;
            nudCapacity.Value = 1;
            cmbStatus.SelectedIndex = -1;
            txtDescription.Clear();
            dgvRooms.ClearSelection();
        }

        // ==================== EVENT HANDLERS ====================

        private void BtnAddRoom_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
                AddRoom();
        }

        private void BtnUpdateRoom_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
                UpdateRoom();
        }

        private void BtnDeleteRoom_Click(object sender, EventArgs e)
        {
            DeleteRoom();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void DgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value?.ToString();
                cmbRoomType.SelectedItem = row.Cells["RoomType"].Value?.ToString();
                nudCapacity.Value = Convert.ToDecimal(row.Cells["Capacity"].Value);
                cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Please enter room number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbRoomType.SelectedItem == null)
            {
                MessageBox.Show("Please select room type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            contentPanel.Size = new Size(this.ClientSize.Width, this.ClientSize.Height);
            statsPanel.Width = contentPanel.Width - 40;
            grpRoomDetails.Width = contentPanel.Width - 40;
            dgvRooms.Width = contentPanel.Width - 40;
            dgvRooms.Height = contentPanel.Height - 500;
        }
    }
}