using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vehicle_Registration_System
{
    public partial class dashboard : Form
    {
        private VehicleRegistrationDBEntities1 database = new VehicleRegistrationDBEntities1();

        public dashboard(String username)
        {
            InitializeComponent();
            lblWelcome.Text = $"Welcome, {username}!";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Login login = new Login();  
            login.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          LoadDashboard();
        }

        private void newRegToolStripMenuItem_Click(object sender, EventArgs e)
        {
            newRegistration newReg = new newRegistration(this);
            newReg.Show();
        }
        public void LoadDashboard()
        {
            using (var db = new VehicleRegistrationDBEntities1()) 
            { 
                lblTotalOwners.Text = db.Owner.Count().ToString();
                lblTotalVehicles.Text = db.Vehicle.Count().ToString();
            }
        }
        private void recordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Records newRecords = new Records();
            newRecords.Show();
        }
    }
}
