using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace GSP_Hostel_Management
{
    public partial class Reports : Form
    {
        // UI Controls
        private Panel headerPanel;
        private Panel filterPanel;
        private Panel reportDisplayPanel;
        private Panel statsPanel;

        // Report Type Selection
        private ComboBox cmbReportType;
        private Label lblSelectReport;

        // Filter Controls
        private Label lblFromDate;
        private DateTimePicker dtpFromDate;
        private Label lblToDate;
        private DateTimePicker dtpToDate;
        private Button btnGenerateReport;
        private Button btnPrintReport;
        private Button btnExportExcel;
        //private Button btnExportPdf;

        // Statistics Labels
        private Label lblTotalStudents;
        private Label lblTotalWardens;
        private Label lblTotalRooms;
        private Label lblTotalAllocations;
        private Label lblAvailableRooms;
        private Label lblOccupiedRooms;
        private Label lblTotalComplaints;

        // Data GridView for report
        private DataGridView dgvReport;

        // Print related variables
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;
        private string reportTitle = "";
        private int currentRow = 0;
        private int pageNumber = 1;

        // Database connection
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        public Reports()
        {
            InitializeComponent();
            SetupPrinting();
            SetupForm();
            LoadStatistics();
            this.Resize += Reports_Resize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupPrinting()
        {
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
            printDocument.BeginPrint += PrintDocument_BeginPrint;

            printPreviewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                WindowState = FormWindowState.Maximized,
                PrintPreviewControl = { Zoom = 1.0 }
            };
        }

        private void SetupForm()
        {
            // Header Panel
            headerPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(this.ClientSize.Width - 20, 70),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTitle = new Label
            {
                Text = "Reports Dashboard",
                Location = new Point(20, 15),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Size = new Size(300, 40),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            Label lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy | hh:mm:ss tt"),
                Location = new Point(headerPanel.Width - 350, 25),
                Font = new Font("Segoe UI", 10),
                Size = new Size(330, 25),
                ForeColor = Color.FromArgb(100, 100, 100),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblDateTime);

            // Statistics Panel (Top Stats Cards)
            statsPanel = new Panel
            {
                Location = new Point(10, 90),
                Size = new Size(this.ClientSize.Width - 20, 120),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            CreateStatsCards();

            // Filter Panel
            filterPanel = new Panel
            {
                Location = new Point(10, 220),
                Size = new Size(this.ClientSize.Width - 20, 100),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            SetupFilterPanel();

            // Report Display Panel (with DataGridView)
            reportDisplayPanel = new Panel
            {
                Location = new Point(10, 330),
                Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 350),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            SetupReportDisplay();

            // Add all controls to form
            this.Controls.Add(headerPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(reportDisplayPanel);
        }

        private void CreateStatsCards()
        {
            int cardWidth = (statsPanel.Width - 80) / 7;
            int xPos = 10;

            // Total Students Card
            Panel card1 = CreateStatCard("Total Students", "0", "👥", Color.FromArgb(52, 152, 219), xPos);
            lblTotalStudents = (Label)card1.Controls[2];
            statsPanel.Controls.Add(card1);
            xPos += cardWidth + 10;

            // Total Wardens Card
            Panel card2 = CreateStatCard("Total Wardens", "0", "👤", Color.FromArgb(46, 204, 113), xPos);
            lblTotalWardens = (Label)card2.Controls[2];
            statsPanel.Controls.Add(card2);
            xPos += cardWidth + 10;

            // Total Rooms Card
            Panel card3 = CreateStatCard("Total Rooms", "0", "🏠", Color.FromArgb(155, 89, 182), xPos);
            lblTotalRooms = (Label)card3.Controls[2];
            statsPanel.Controls.Add(card3);
            xPos += cardWidth + 10;

            // Total Allocations Card
            Panel card4 = CreateStatCard("Allocations", "0", "📋", Color.FromArgb(230, 126, 34), xPos);
            lblTotalAllocations = (Label)card4.Controls[2];
            statsPanel.Controls.Add(card4);
            xPos += cardWidth + 10;

            // Available Rooms Card
            Panel card5 = CreateStatCard("Available Rooms", "0", "✅", Color.FromArgb(39, 174, 96), xPos);
            lblAvailableRooms = (Label)card5.Controls[2];
            statsPanel.Controls.Add(card5);
            xPos += cardWidth + 10;

            // Occupied Rooms Card
            Panel card6 = CreateStatCard("Occupied Rooms", "0", "🔴", Color.FromArgb(192, 57, 43), xPos);
            lblOccupiedRooms = (Label)card6.Controls[2];
            statsPanel.Controls.Add(card6);
            xPos += cardWidth + 10;

            // Total Complaints Card
            Panel card7 = CreateStatCard("Complaints", "0", "⚠️", Color.FromArgb(241, 196, 15), xPos);
            lblTotalComplaints = (Label)card7.Controls[2];
            statsPanel.Controls.Add(card7);
        }

        private Panel CreateStatCard(string title, string value, string icon, Color color, int xPos)
        {
            Panel card = new Panel
            {
                Location = new Point(xPos, 10),
                Size = new Size((statsPanel.Width - 80) / 7, 100),
                BackColor = color,
                BorderStyle = BorderStyle.None
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Location = new Point(10, 15),
                Font = new Font("Segoe UI", 24),
                Size = new Size(50, 50),
                ForeColor = Color.White
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(70, 15),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(card.Width - 80, 25),
                ForeColor = Color.White
            };

            Label lblValue = new Label
            {
                Text = value,
                Location = new Point(70, 45),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Size = new Size(card.Width - 80, 40),
                ForeColor = Color.White
            };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            return card;
        }

        private void SetupFilterPanel()
        {
            // Report Type Selection
            lblSelectReport = new Label
            {
                Text = "Select Report:",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(120, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            cmbReportType = new ComboBox
            {
                Location = new Point(150, 18),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbReportType.Items.AddRange(new object[] {
                "Student Details Report",
                "Room Allocation Report",
                "Room Status Report",
                "Warden Details Report",
                "Vacant Rooms Report",
                "Student by Room Report",
                "Complaints Report"
            });
            cmbReportType.SelectedIndex = 0;
            cmbReportType.SelectedIndexChanged += CmbReportType_SelectedIndexChanged;

            // Date Filters
            lblFromDate = new Label
            {
                Text = "From Date:",
                Location = new Point(380, 20),
                Font = new Font("Segoe UI", 10),
                Size = new Size(70, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            dtpFromDate = new DateTimePicker
            {
                Location = new Point(460, 18),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };

            lblToDate = new Label
            {
                Text = "To Date:",
                Location = new Point(630, 20),
                Font = new Font("Segoe UI", 10),
                Size = new Size(60, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            dtpToDate = new DateTimePicker
            {
                Location = new Point(700, 18),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };

            // Buttons
            btnGenerateReport = new Button
            {
                Text = "Generate Report",
                Location = new Point(880, 15),
                Size = new Size(130, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.Click += BtnGenerateReport_Click;

            btnPrintReport = new Button
            {
                Text = "Print Report",
                Location = new Point(1020, 15),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnPrintReport.FlatAppearance.BorderSize = 0;
            btnPrintReport.Click += BtnPrintReport_Click;

            btnExportExcel = new Button
            {
                Text = "Export Excel",
                Location = new Point(1130, 15),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnExportExcel.FlatAppearance.BorderSize = 0;
            btnExportExcel.Click += BtnExportExcel_Click;

           /* btnExportPdf = new Button
            {
                Text = "Export PDF",
                Location = new Point(1240, 15),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnExportPdf.FlatAppearance.BorderSize = 0;
            btnExportPdf.Click += BtnExportToPdf_Click;*/

            // Add controls to filter panel
            filterPanel.Controls.AddRange(new Control[] {
                lblSelectReport, cmbReportType,
                lblFromDate, dtpFromDate,
                lblToDate, dtpToDate,
                btnGenerateReport, btnPrintReport, btnExportExcel,      //btnExportPdf
            });
        }

        private void SetupReportDisplay()
        {
            // Report Title
            Label lblReportTitle = new Label
            {
                Text = "Report Details",
                Location = new Point(15, 15),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 30),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // DataGridView for report
            dgvReport = new DataGridView
            {
                Location = new Point(15, 50),
                Size = new Size(reportDisplayPanel.Width - 30, reportDisplayPanel.Height - 65),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Style DataGridView
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersHeight = 40;
            dgvReport.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvReport.DefaultCellStyle.Padding = new Padding(5);
            dgvReport.RowTemplate.Height = 35;
            dgvReport.GridColor = Color.FromArgb(230, 230, 230);

            reportDisplayPanel.Controls.Add(lblReportTitle);
            reportDisplayPanel.Controls.Add(dgvReport);
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Students
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM TotalStudents", conn);
                    lblTotalStudents.Text = cmd1.ExecuteScalar().ToString();

                    // Total Wardens
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Warden", conn);
                    lblTotalWardens.Text = cmd2.ExecuteScalar().ToString();

                    // Total Rooms
                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Rooms", conn);
                    lblTotalRooms.Text = cmd3.ExecuteScalar().ToString();

                    // Total Allocations
                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation", conn);
                    lblTotalAllocations.Text = cmd4.ExecuteScalar().ToString();

                    // Available Rooms
                    SqlCommand cmd5 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'", conn);
                    lblAvailableRooms.Text = cmd5.ExecuteScalar().ToString();

                    // Occupied Rooms
                    SqlCommand cmd6 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied'", conn);
                    lblOccupiedRooms.Text = cmd6.ExecuteScalar().ToString();

                    // Total Complaints
                    SqlCommand cmd7 = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE IsActive = 1", conn);
                    lblTotalComplaints.Text = cmd7.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Adjust date filters based on report type
            if (cmbReportType.SelectedIndex == 1 || cmbReportType.SelectedIndex == 6)
            {
                dtpFromDate.Enabled = true;
                dtpToDate.Enabled = true;
            }
            else
            {
                dtpFromDate.Enabled = false;
                dtpToDate.Enabled = false;
            }
        }

        private void BtnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                switch (cmbReportType.SelectedIndex)
                {
                    case 0:
                        LoadStudentReport();
                        break;
                    case 1:
                        LoadAllocationReport();
                        break;
                    case 2:
                        LoadRoomStatusReport();
                        break;
                    case 3:
                        LoadWardenReport();
                        break;
                    case 4:
                        LoadVacantRoomsReport();
                        break;
                    case 5:
                        LoadStudentByRoomReport();
                        break;
                    case 6:
                        LoadComplaintsReport();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== FIXED: LoadStudentReport with Correct Column Names ====================
        private void LoadStudentReport()
        {
            string query = @"SELECT 
                                StudentID, 
                                Student_Name AS StudentName,
                                [Father's_Name] AS FatherName,
                                [Mother's_Name] AS MotherName,
                                Mobile_Number AS Mobile,
                                Email,
                                Course,
                                Batch,
                                Address,
                                Status
                            FROM TotalStudents 
                            ORDER BY StudentID";

            DataTable dt = GetData(query);
            dgvReport.DataSource = dt;
        }

        // ==================== FIXED: LoadAllocationReport with Correct Column Names ====================
        private void LoadAllocationReport()
        {
            string query = @"SELECT 
                                ra.AllocationID, 
                                s.Student_Name AS StudentName,
                                r.RoomNumber, 
                                ra.AllocationDate, 
                                ra.EndDate, 
                                ra.Status
                            FROM RoomAllocation ra
                            INNER JOIN TotalStudents s ON ra.StudentID = s.StudentID
                            INNER JOIN Rooms r ON ra.RoomID = r.RoomID
                            WHERE ra.AllocationDate BETWEEN @FromDate AND @ToDate
                            ORDER BY ra.AllocationDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", dtpFromDate.Value.Date),
                new SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = GetData(query, parameters);
            dgvReport.DataSource = dt;
        }

        private void LoadRoomStatusReport()
        {
            string query = @"SELECT 
                                RoomNumber, 
                                RoomType, 
                                Capacity, 
                                Status
                            FROM Rooms
                            ORDER BY RoomNumber";

            DataTable dt = GetData(query);
            dgvReport.DataSource = dt;
        }

        private void LoadWardenReport()
        {
            string query = @"SELECT 
                                WardenID, 
                                Warden_Name, 
                                Mobile_Number, 
                                Email, 
                                Username, 
                                Role
                            FROM Warden 
                            ORDER BY WardenID";

            DataTable dt = GetData(query);
            dgvReport.DataSource = dt;
        }

        private void LoadVacantRoomsReport()
        {
            string query = @"SELECT 
                                RoomNumber, 
                                RoomType, 
                                Capacity
                            FROM Rooms
                            WHERE Status = 'Available'
                            ORDER BY RoomNumber";

            DataTable dt = GetData(query);
            dgvReport.DataSource = dt;
        }

        private void LoadStudentByRoomReport()
        {
            string query = @"SELECT 
                                r.RoomNumber, 
                                r.RoomType, 
                                r.Capacity,
                                s.Student_Name AS StudentName,
                                s.Mobile_Number AS Mobile,
                                s.Course,
                                s.Batch,
                                ra.AllocationDate
                            FROM Rooms r
                            INNER JOIN RoomAllocation ra ON r.RoomID = ra.RoomID
                            INNER JOIN TotalStudents s ON ra.StudentID = s.StudentID
                            WHERE ra.Status = 'Active'
                            ORDER BY r.RoomNumber";

            DataTable dt = GetData(query);
            dgvReport.DataSource = dt;
        }

        // ==================== FIXED: LoadComplaintsReport with Correct Column Names ====================
        private void LoadComplaintsReport()
        {
            string query = @"SELECT 
                                c.ComplaintID, 
                                s.Student_Name AS StudentName,
                                c.ComplaintDate, 
                                c.Description AS ComplaintText,
                                c.Priority,
                                c.Status,
                                c.ResolutionRemarks
                            FROM Complaint c
                            INNER JOIN TotalStudents s ON c.StudentID = s.StudentID
                            WHERE c.ComplaintDate BETWEEN @FromDate AND @ToDate
                            AND c.IsActive = 1
                            ORDER BY c.ComplaintDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", dtpFromDate.Value.Date),
                new SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = GetData(query, parameters);
            dgvReport.DataSource = dt;
        }

        private DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            currentRow = 0;
            pageNumber = 1;
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                float linesPerPage = 0;
                float yPosition = 0;
                int count = 0;
                float leftMargin = e.MarginBounds.Left;
                float topMargin = e.MarginBounds.Top;

                Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
                Font headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
                Font cellFont = new Font("Segoe UI", 9);
                Font pageFont = new Font("Segoe UI", 8);

                linesPerPage = e.MarginBounds.Height / (cellFont.GetHeight(e.Graphics) + 3);

                // Print Report Title
                string title = reportTitle;
                SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
                float titleX = leftMargin + (e.MarginBounds.Width - titleSize.Width) / 2;
                e.Graphics.DrawString(title, titleFont, Brushes.DarkBlue, titleX, topMargin);

                // Print Date
                string dateStr = "Generated: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
                e.Graphics.DrawString(dateStr, pageFont, Brushes.Gray,
                    e.MarginBounds.Right - 200, topMargin);

                yPosition = topMargin + titleSize.Height + 20;

                // Calculate column widths
                float[] columnWidths = CalculateColumnWidths(e.Graphics, headerFont);
                float xPosition = leftMargin;

                // Draw header background
                RectangleF headerRect = new RectangleF(leftMargin, yPosition - 3,
                    e.MarginBounds.Width, headerFont.GetHeight(e.Graphics) + 6);
                e.Graphics.FillRectangle(Brushes.LightSteelBlue, headerRect);

                // Print headers
                for (int i = 0; i < dgvReport.Columns.Count; i++)
                {
                    string headerText = dgvReport.Columns[i].HeaderText;
                    e.Graphics.DrawString(headerText, headerFont, Brushes.Black,
                        xPosition + 2, yPosition);

                    if (i < dgvReport.Columns.Count - 1)
                    {
                        e.Graphics.DrawLine(Pens.Gray, xPosition + columnWidths[i], yPosition - 3,
                            xPosition + columnWidths[i], yPosition + headerFont.GetHeight(e.Graphics) + 3);
                    }

                    xPosition += columnWidths[i];
                }

                yPosition += headerFont.GetHeight(e.Graphics) + 10;

                // Print rows
                while (count < linesPerPage - 3 && currentRow < dgvReport.Rows.Count)
                {
                    DataGridViewRow row = dgvReport.Rows[currentRow];

                    if (row.IsNewRow)
                    {
                        currentRow++;
                        continue;
                    }

                    xPosition = leftMargin;

                    // Alternate row color
                    if (currentRow % 2 == 0)
                    {
                        RectangleF rowRect = new RectangleF(leftMargin, yPosition - 2,
                            e.MarginBounds.Width, cellFont.GetHeight(e.Graphics) + 4);
                        e.Graphics.FillRectangle(Brushes.LightCyan, rowRect);
                    }

                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                    {
                        string cellValue = row.Cells[i].Value?.ToString() ?? "";

                        if (e.Graphics.MeasureString(cellValue, cellFont).Width > columnWidths[i] - 5)
                        {
                            while (e.Graphics.MeasureString(cellValue + "...", cellFont).Width > columnWidths[i] - 5)
                            {
                                if (cellValue.Length > 3)
                                    cellValue = cellValue.Substring(0, cellValue.Length - 1);
                                else
                                    break;
                            }
                            cellValue += "...";
                        }

                        e.Graphics.DrawString(cellValue, cellFont, Brushes.Black,
                            xPosition + 2, yPosition);

                        e.Graphics.DrawLine(Pens.LightGray, xPosition, yPosition - 2,
                            xPosition, yPosition + cellFont.GetHeight(e.Graphics) + 2);

                        xPosition += columnWidths[i];
                    }

                    e.Graphics.DrawLine(Pens.LightGray, leftMargin, yPosition + cellFont.GetHeight(e.Graphics) + 2,
                        e.MarginBounds.Right, yPosition + cellFont.GetHeight(e.Graphics) + 2);

                    yPosition += cellFont.GetHeight(e.Graphics) + 5;
                    count++;
                    currentRow++;
                }

                // Draw outer border
                e.Graphics.DrawRectangle(Pens.Black, leftMargin - 1, topMargin - 1,
                    e.MarginBounds.Width + 2, yPosition - topMargin + 10);

                // Print page number
                string pageText = $"Page {pageNumber}";
                e.Graphics.DrawString(pageText, pageFont, Brushes.Gray,
                    e.MarginBounds.Right - 50, e.MarginBounds.Bottom - 20);

                pageNumber++;

                if (currentRow < dgvReport.Rows.Count)
                {
                    e.HasMorePages = true;
                }
                else
                {
                    e.HasMorePages = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during printing: " + ex.Message, "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private float[] CalculateColumnWidths(Graphics g, Font headerFont)
        {
            float[] widths = new float[dgvReport.Columns.Count];
            float totalWidth = 0;
            float marginWidth = 800;

            for (int i = 0; i < dgvReport.Columns.Count; i++)
            {
                string headerText = dgvReport.Columns[i].HeaderText;
                float headerWidth = g.MeasureString(headerText, headerFont).Width;
                widths[i] = Math.Max(widths[i], headerWidth + 20);
            }

            for (int i = 0; i < dgvReport.Columns.Count; i++)
            {
                for (int j = 0; j < Math.Min(10, dgvReport.Rows.Count); j++)
                {
                    if (dgvReport.Rows[j].Cells[i].Value != null)
                    {
                        string cellValue = dgvReport.Rows[j].Cells[i].Value.ToString();
                        float cellWidth = g.MeasureString(cellValue, new Font("Segoe UI", 9)).Width;
                        widths[i] = Math.Max(widths[i], cellWidth + 20);
                    }
                }
            }

            foreach (float w in widths)
            {
                totalWidth += w;
            }

            if (totalWidth > marginWidth)
            {
                float scale = marginWidth / totalWidth;
                for (int i = 0; i < widths.Length; i++)
                {
                    widths[i] = widths[i] * scale;
                }
            }
            else if (totalWidth < marginWidth)
            {
                float remaining = marginWidth - totalWidth;
                float extraPerColumn = remaining / widths.Length;
                for (int i = 0; i < widths.Length; i++)
                {
                    widths[i] += extraPerColumn;
                }
            }

            return widths;
        }

        private void BtnPrintReport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to print. Please generate a report first.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            switch (cmbReportType.SelectedIndex)
            {
                case 0: reportTitle = "Student Details Report"; break;
                case 1: reportTitle = "Room Allocation Report"; break;
                case 2: reportTitle = "Room Status Report"; break;
                case 3: reportTitle = "Warden Details Report"; break;
                case 4: reportTitle = "Vacant Rooms Report"; break;
                case 5: reportTitle = "Student by Room Report"; break;
                case 6: reportTitle = "Complaints Report"; break;
            }

            if (cmbReportType.SelectedIndex == 1 || cmbReportType.SelectedIndex == 6)
            {
                reportTitle += $" ({dtpFromDate.Value:dd/MM/yyyy} - {dtpToDate.Value:dd/MM/yyyy})";
            }

            printPreviewDialog.ShowDialog();
        }

        private void BtnExportToPdf_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please generate a report first.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                Title = "Save Report as PDF",
                FileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    printDocument.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    printDocument.PrinterSettings.PrintToFile = true;
                    printDocument.PrinterSettings.PrintFileName = saveFileDialog.FileName;

                    currentRow = 0;
                    pageNumber = 1;

                    switch (cmbReportType.SelectedIndex)
                    {
                        case 0: reportTitle = "Student Details Report"; break;
                        case 1: reportTitle = "Room Allocation Report"; break;
                        case 2: reportTitle = "Room Status Report"; break;
                        case 3: reportTitle = "Warden Details Report"; break;
                        case 4: reportTitle = "Vacant Rooms Report"; break;
                        case 5: reportTitle = "Student by Room Report"; break;
                        case 6: reportTitle = "Complaints Report"; break;
                    }

                    printDocument.Print();

                    MessageBox.Show("PDF exported successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting to PDF: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please generate a report first.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                Title = "Export Report",
                FileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveFileDialog.FileName))
                    {
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            sw.Write(dgvReport.Columns[i].HeaderText);
                            if (i < dgvReport.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                if (row.Cells[i].Value != null)
                                {
                                    string value = row.Cells[i].Value.ToString().Replace(",", ";");
                                    sw.Write(value);
                                }
                                if (i < dgvReport.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }

                    MessageBox.Show("Report exported successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting report: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Reports_Resize(object sender, EventArgs e)
        {
            headerPanel.Width = this.ClientSize.Width - 20;
            statsPanel.Width = this.ClientSize.Width - 20;
            filterPanel.Width = this.ClientSize.Width - 20;
            reportDisplayPanel.Width = this.ClientSize.Width - 20;
            reportDisplayPanel.Height = this.ClientSize.Height - 350;

            if (headerPanel.Controls.Count > 1)
            {
                headerPanel.Controls[1].Location = new Point(headerPanel.Width - 350, 25);
            }

            statsPanel.Controls.Clear();
            CreateStatsCards();
            LoadStatistics();
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Now.AddMonths(-1);
            dtpToDate.Value = DateTime.Now;

            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;

            LoadStudentReport();
        }
    }
}