using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


/*public partial class AdminDashboard : Form
{
    private string loggedInUserName;
    private string loggedInUserEmail;

    public AdminDashboard(string name, string email)
    {
        InitializeComponent();
        loggedInUserName = name;
        loggedInUserEmail = email;
    }

    private void AdminDashboard_Load(object sender, EventArgs e)
    {
        label2.Text = loggedInUserName; // Yahan user ka naam show hoga
        label3.Text = loggedInUserEmail; // Email bhi dikha sakte hain
    }
}*/
namespace GSP_Hostel_Management
{
    public partial class Student_Dashboard : Form
    {
        private string loggedInUserName;
        private string loggedInUserRole;

        public Student_Dashboard(string userName, string userRole="Admin")
        {
            InitializeComponent();
            loggedInUserName = userName;
            loggedInUserRole = userRole;
            SetWelcomeMessage();
            SetRoleImage();
        }

        private void SetWelcomeMessage()
        {
            // Jis bhi label mein welcome message dikhana hai
            // Maan liya label ka naam lblWelcome hai
            lblWelcome.Text = $"Welcome {loggedInUserRole} - {loggedInUserName}!";

            // Form title bhi set kar do
            this.Text = $"GSP Hostel Management - {loggedInUserRole} Dashboard";
        }

        private void SetRoleImage()
        {
            try
            {
                // PictureBox ka naam maan liya "pictureBoxRole" hai
                if (loggedInUserRole == "Admin")
                {
                    // Admin image set karo
                    pictureBoxRole.Image = GSP_Hostel_Management.Properties.Resources.Admin_login;
                }
                else if (loggedInUserRole == "Warden")
                {
                    // Warden image set karo
                   pictureBoxRole.Image = GSP_Hostel_Management.Properties.Resources.Warden_login;
                }

                // Image size adjust karo
                pictureBoxRole.SizeMode = PictureBoxSizeMode.StretchImage; // Zoom, StretchImage, ya CenterImage
            }
            catch (Exception )
            {
                // Agar image load na ho to default image ya blank
                pictureBoxRole.Image = null;
                pictureBoxRole.BackColor = Color.LightGray;
            }
        }

        private void Student_Dashboard_Load(object sender, EventArgs e)
        {
            // label2.Text = loggedInUserName; // Yahan user ka naam show hoga
            if (loggedInUserRole == "Admin")
            {
                // Admin ke liye sab kuch visible
               // btnAddStudent.Visible = true;
                //btnDeleteStudent.Visible = true;
                kryptonButton10.Visible = true;
            }
            else if (loggedInUserRole == "Warden")
            {
                // Warden ke liye limited access
                // btnAddStudent.Visible = false;
                // btnDeleteStudent.Visible = false;
                kryptonButton10.Visible = false;
                kryptonButton10.Enabled = false;
                kryptonButton10.BackColor = Color.Gray;
            }
        }

        private void kryptonPanel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            kryptonPanel1.Visible= !kryptonPanel1.Visible;
        }

        private void kryptonButton6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void krlvldate_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            krlvldate.Text=DateTime.Now.ToString("dddd, dd MMMM yyyy | hh:mm:ss tt");
        }

        private void kryptonPanel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }
            Students std = new Students();
             std.MdiParent = this;
            
              std.Show();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
              f.Close();
            }
            RoomForm rm = new RoomForm();
            rm.MdiParent = this;
           // kryptonPanel6.Hide();
            rm.Show();
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }
            Dashboard ds = new Dashboard();
            ds.MdiParent = this;
            ds.Show();
            // kryptonPanel6.Visible = !kryptonPanel6.Visible;

        }

        private void kryptonPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton5_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }
            Allocation AD = new Allocation();
            AD.MdiParent = this;
          //  kryptonPanel6.Hide();
            AD.Show();
        }

        private void kryptonButton8_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }
            Complaints cm = new Complaints();
            cm.MdiParent = this;
          //  kryptonPanel6.Hide();
            cm.Show();
        }

        private void kryptonButton10_Click(object sender, EventArgs e)
        {

                foreach (Form f in this.MdiChildren)
                {
                    f.Close();
                }
            if (loggedInUserRole == "Admin")
            {
                Setting1 st = new Setting1();
                st.MdiParent = this;
                // kryptonPanel6.Hide();
                st.Show();
            }
            else if (loggedInUserRole == "Warden")
            {
                MessageBox.Show("This feature is only available for Admin!",
                               "Access Denied",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }
            }

        private void kryptonButton7_Click(object sender, EventArgs e)
        {
            LoginForm lg = new LoginForm();
            lg.Show();
            this.Close();
        }

        private void kryptonPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton6_Click_1(object sender, EventArgs e)
        {
            LoginForm lg = new LoginForm();
            lg.Show();
            this.Close();
        }

        private void kryptonButton9_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }
            Reports rp = new Reports();
            rp.MdiParent = this;
           // kryptonPanel6.Hide();
            rp.Show();
        }

        private void Student_Dashboard_Load_1(object sender, EventArgs e)
        {

        }
    }
}
