using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Configuration;

namespace GSP_Hostel_Management
{
    public partial class Dashboard : Form
    {
        // Database connection
        private string connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection"].ConnectionString;

        // Main containers
        private Panel cardsContainer;
        private Panel chartsContainer;

        // Labels
        private Label lblStudents;
        private Label lblAvailable;
        private Label lblTotal;
        private Label lblComplaints;

        // Charts
        private Chart chartAllocationStatus;
        private Chart chartRoomStatus;
        private Chart chartAvailableRooms;
        private Chart chartComplaints;

        // Chart panels
        private Panel p1, p2, p3, p4;

        // Timer
        private Timer refreshTimer;

        // Refresh Button
        private Button btnRefresh;

        public Dashboard()
        {
            InitializeDashboard();
            this.Resize += Dashboard_Resize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void InitializeDashboard()
        {
            // Form properties
            this.Text = "Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.MinimumSize = new Size(1000, 600);

            // Create Refresh Button
            CreateRefreshButton();

            // Create containers
            CreateCardsContainer();
            CreateChartsContainer();

            // Load data
            LoadData();

            // Setup refresh timer
            SetupRefreshTimer();
        }

        // ==================== REFRESH BUTTON ====================
        private void CreateRefreshButton()
        {
            btnRefresh = new Button
            {
                Text = "🔄 Refresh",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            // Manual refresh
            LoadData();

            // Show refresh notification
            btnRefresh.BackColor = Color.FromArgb(46, 204, 113);
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += (s, ev) =>
            {
                btnRefresh.BackColor = Color.FromArgb(52, 152, 219);
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private void CreateCardsContainer()
        {
            cardsContainer = new Panel
            {
                Location = new Point(10, 55),
                Size = new Size(this.ClientSize.Width - 20, 140),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent
            };

            CreateCards();
            this.Controls.Add(cardsContainer);
        }

        private void CreateCards()
        {
            cardsContainer.Controls.Clear();

            int cardWidth = (cardsContainer.Width - 50) / 4;
            int cardHeight = 120;
            int yPos = 10;

            // Card 1: Total Students
            Panel card1 = CreateCard(
                "Total Students",
                "👥",
                Color.FromArgb(52, 152, 219),
                10, yPos, cardWidth, cardHeight,
                out lblStudents
            );
            cardsContainer.Controls.Add(card1);

            // Card 2: Available Rooms
            Panel card2 = CreateCard(
                "Available Rooms",
                "✅",
                Color.FromArgb(46, 204, 113),
                cardWidth + 20, yPos, cardWidth, cardHeight,
                out lblAvailable
            );
            cardsContainer.Controls.Add(card2);

            // Card 3: Total Rooms
            Panel card3 = CreateCard(
                "Total Rooms",
                "🏠",
                Color.FromArgb(155, 89, 182),
                (cardWidth * 2) + 30, yPos, cardWidth, cardHeight,
                out lblTotal
            );
            cardsContainer.Controls.Add(card3);

            // Card 4: Complaints
            Panel card4 = CreateCard(
                "Complaints",
                "⚠️",
                Color.FromArgb(241, 196, 15),
                (cardWidth * 3) + 40, yPos, cardWidth, cardHeight,
                out lblComplaints
            );
            cardsContainer.Controls.Add(card4);
        }

        private Panel CreateCard(string title, string icon, Color color, int x, int y, int width, int height, out Label valueLabel)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            // Icon
            Label lblIcon = new Label
            {
                Text = icon,
                Location = new Point(15, 35),
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                Size = new Size(50, 50),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            // Title
            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(75, 20),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(width - 90, 25),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            // Value
            valueLabel = new Label
            {
                Text = "0",
                Location = new Point(75, 50),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                Size = new Size(width - 90, 50),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);

            return card;
        }

        private void CreateChartsContainer()
        {
            chartsContainer = new Panel
            {
                Location = new Point(10, 205),
                Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 215),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            CreateCharts();
            this.Controls.Add(chartsContainer);
        }

        private void CreateCharts()
        {
            chartsContainer.Controls.Clear();

            int chartWidth = (chartsContainer.Width - 40) / 2;
            int chartHeight = 270;
            int yPos = 10;

            // Row 1
            p1 = CreateChartPanel(
                "Room Allocation Status",
                10, yPos, chartWidth, chartHeight,
                out chartAllocationStatus
            );
            chartsContainer.Controls.Add(p1);

            p2 = CreateChartPanel(
                "Room Status",
                chartWidth + 20, yPos, chartWidth, chartHeight,
                out chartRoomStatus
            );
            chartsContainer.Controls.Add(p2);

            // Row 2
            yPos += chartHeight + 15;

            p3 = CreateChartPanel(
                "Available Rooms by Type",
                10, yPos, chartWidth, chartHeight,
                out chartAvailableRooms
            );
            chartsContainer.Controls.Add(p3);

            p4 = CreateChartPanel(
                "Complaints Status",
                chartWidth + 20, yPos, chartWidth, chartHeight,
                out chartComplaints
            );
            chartsContainer.Controls.Add(p4);
        }

        private Panel CreateChartPanel(string title, int x, int y, int width, int height, out Chart chart)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(10, 5),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(width - 20, 25),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            chart = new Chart
            {
                Location = new Point(10, 35),
                Size = new Size(width - 20, height - 45),
                BackColor = Color.White
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(chart);

            return panel;
        }

        private void SetupRefreshTimer()
        {
            refreshTimer = new Timer();
            refreshTimer.Interval = 2000; // 2 seconds auto refresh
            refreshTimer.Tick += (s, e) => LoadData();
            refreshTimer.Start();
        }

        private void LoadData()
        {
            try
            {
                // Card values
                lblStudents.Text = GetTotalStudents().ToString();
                lblAvailable.Text = GetAvailableRooms().ToString();
                lblTotal.Text = GetTotalRooms().ToString();
                lblComplaints.Text = GetTotalComplaints().ToString();

                // Load charts
                LoadAllocationStatusChart();
                LoadRoomStatusChart();
                LoadAvailableRoomsChart();
                LoadComplaintsChart();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading data: " + ex.Message);
            }
        }

        // ========== DATABASE METHODS ==========
        private int GetTotalStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TotalStudents", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        private int GetTotalRooms()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        private int GetAvailableRooms()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        // ==================== FIXED: GetTotalComplaints with INNER JOIN ====================
        private int GetTotalComplaints()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Sirf un complaints ko count karo jinka student exist karta hai
                    SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Complaint c 
                          INNER JOIN TotalStudents s ON c.StudentID = s.StudentID 
                          WHERE c.IsActive = 1", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        private DataTable GetAllocationStatusData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                                        CASE 
                                            WHEN ra.Status = 'Active' THEN 'Active Allocations'
                                            WHEN ra.Status = 'Completed' THEN 'Completed'
                                            ELSE 'Pending'
                                        END as Status,
                                        COUNT(*) as Count
                                     FROM RoomAllocation ra
                                     GROUP BY 
                                        CASE 
                                            WHEN ra.Status = 'Active' THEN 'Active Allocations'
                                            WHEN ra.Status = 'Completed' THEN 'Completed'
                                            ELSE 'Pending'
                                        END";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch
            {
                dt.Columns.Add("Status", typeof(string));
                dt.Columns.Add("Count", typeof(int));
            }
            return dt;
        }

        private DataTable GetRoomStatusData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT Status, COUNT(*) AS Count 
                                    FROM Rooms 
                                    GROUP BY Status";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch
            {
                dt.Columns.Add("Status", typeof(string));
                dt.Columns.Add("Count", typeof(int));
            }
            return dt;
        }

        private DataTable GetAvailableRoomsByType()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT RoomType, COUNT(*) AS Count 
                                    FROM Rooms 
                                    WHERE Status = 'Available'
                                    GROUP BY RoomType";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch
            {
                dt.Columns.Add("RoomType", typeof(string));
                dt.Columns.Add("Count", typeof(int));
            }
            return dt;
        }

        // ==================== FIXED: GetComplaintsStatusData with INNER JOIN ====================
        private DataTable GetComplaintsStatusData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Sirf un complaints ka status count karo jinka student exist karta hai
                    string query = @"SELECT c.Status, COUNT(*) AS Count 
                                    FROM Complaint c
                                    INNER JOIN TotalStudents s ON c.StudentID = s.StudentID
                                    WHERE c.IsActive = 1
                                    GROUP BY c.Status";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch
            {
                dt.Columns.Add("Status", typeof(string));
                dt.Columns.Add("Count", typeof(int));
            }
            return dt;
        }

        // ========== CHART METHODS ==========
        private void LoadAllocationStatusChart()
        {
            chartAllocationStatus.Series.Clear();
            chartAllocationStatus.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            chartAllocationStatus.ChartAreas.Add(area);

            Series series = new Series
            {
                Name = "Allocations",
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            DataTable dt = GetAllocationStatusData();
            Color[] colors = { Color.FromArgb(52, 152, 219), Color.FromArgb(46, 204, 113), Color.FromArgb(241, 196, 15) };

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                int pointIndex = series.Points.AddXY(row["Status"].ToString(), Convert.ToDouble(row["Count"]));
                series.Points[pointIndex].Color = colors[i % colors.Length];
                i++;
            }

            chartAllocationStatus.Series.Add(series);

            Legend legend = new Legend { Docking = Docking.Bottom };
            chartAllocationStatus.Legends.Clear();
            chartAllocationStatus.Legends.Add(legend);
        }

        private void LoadRoomStatusChart()
        {
            chartRoomStatus.Series.Clear();
            chartRoomStatus.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            chartRoomStatus.ChartAreas.Add(area);

            Series series = new Series
            {
                Name = "Rooms",
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.FromArgb(52, 152, 219),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            DataTable dt = GetRoomStatusData();
            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(row["Status"].ToString(), Convert.ToDouble(row["Count"]));
            }

            chartRoomStatus.Series.Add(series);
        }

        private void LoadAvailableRoomsChart()
        {
            chartAvailableRooms.Series.Clear();
            chartAvailableRooms.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            chartAvailableRooms.ChartAreas.Add(area);

            Series series = new Series
            {
                Name = "Available",
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                Color = Color.FromArgb(46, 204, 113),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            DataTable dt = GetAvailableRoomsByType();
            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(row["RoomType"].ToString(), Convert.ToDouble(row["Count"]));
            }

            chartAvailableRooms.Series.Add(series);
        }

        // ==================== FIXED: LoadComplaintsChart ====================
        private void LoadComplaintsChart()
        {
            chartComplaints.Series.Clear();
            chartComplaints.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            chartComplaints.ChartAreas.Add(area);

            Series series = new Series
            {
                Name = "Complaints",
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            DataTable dt = GetComplaintsStatusData();
            Color[] colors = { Color.FromArgb(241, 196, 15), Color.FromArgb(46, 204, 113), Color.FromArgb(52, 152, 219), Color.FromArgb(231, 76, 60) };

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                int pointIndex = series.Points.AddXY(row["Status"].ToString(), Convert.ToDouble(row["Count"]));
                series.Points[pointIndex].Color = colors[i % colors.Length];
                i++;
            }

            chartComplaints.Series.Add(series);

            Legend legend = new Legend { Docking = Docking.Bottom };
            chartComplaints.Legends.Clear();
            chartComplaints.Legends.Add(legend);
        }

        // ========== RESIZE HANDLER ==========
        private void Dashboard_Resize(object sender, EventArgs e)
        {
            if (cardsContainer == null || chartsContainer == null)
                return;

            // Update refresh button position
            if (btnRefresh != null)
            {
                btnRefresh.Location = new Point(this.ClientSize.Width - 120, 12);
            }

            // Update container sizes
            cardsContainer.Width = this.ClientSize.Width - 20;
            chartsContainer.Width = this.ClientSize.Width - 20;
            chartsContainer.Height = this.ClientSize.Height - 215;

            // Recreate cards with new sizes
            CreateCards();

            // Recreate charts with new sizes
            CreateCharts();

            // Reload chart data
            LoadAllocationStatusChart();
            LoadRoomStatusChart();
            LoadAvailableRoomsChart();
            LoadComplaintsChart();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
            refreshTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}