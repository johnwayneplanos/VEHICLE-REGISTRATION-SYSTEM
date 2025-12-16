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
    public partial class Records : Form
    {
        private string lastLoadedTable = "";
        public Records()
        {
            InitializeComponent();
        }

        private void LoadOwners()
        {

            lastLoadedTable = "Owners";
            label1.Text = "Owners";
            btnDeleteUser.Visible = false;

            DataTable dt = new DataTable();
            dt.Columns.Add("OwnerID", typeof(int));
            dt.Columns.Add("FirstName", typeof(string));
            dt.Columns.Add("LastName", typeof(string));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("ContactNumber", typeof(string));
            dt.Columns.Add("Email", typeof(string));

            using (var db = new VehicleRegistrationDBEntities1())
            {
                foreach (var o in db.Owner.ToList())
                {
                    dt.Rows.Add(o.OwnerID, o.FirstName, o.LastName, o.Address, o.ContactNumber, o.Email);
                }
            }

            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
       
        }
        private void LoadVehicles()
        {
            lastLoadedTable = "Vehicles";
            label1.Text = "Vehicles";

            btnDeleteUser.Visible = false;

            DataTable dt = new DataTable();
            dt.Columns.Add("VehicleID", typeof(int));
            dt.Columns.Add("OwnerID", typeof(int));
            dt.Columns.Add("OwnerName", typeof(string));
            dt.Columns.Add("PlateNumber", typeof(string));
            dt.Columns.Add("Make", typeof(string));
            dt.Columns.Add("Model", typeof(string));
            dt.Columns.Add("Year", typeof(string));
            dt.Columns.Add("Color", typeof(string));
            dt.Columns.Add("Engine", typeof(string));
            dt.Columns.Add("Chassis", typeof(string));

            using (var db = new VehicleRegistrationDBEntities1())
            {
                var owners = db.Owner.ToList();
                var vehicles = db.Vehicle.ToList();

                foreach (var v in vehicles)
                {
                    var owner = owners.FirstOrDefault(o => o.OwnerID == v.OwnerID);
                    string ownerName = owner != null ? owner.FirstName + " " + owner.LastName : "";

                    dt.Rows.Add(v.VehicleID, v.OwnerID, ownerName, v.PlateNumber, v.Make, v.Model, v.Year, v.Color, v.EngineNumber, v.ChassisNumber);
                }
            }

            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
           
        }
        private void LoadRegistrations()
        {
            lastLoadedTable = "Registrations";
            label1.Text = "Registrations";

            btnDeleteUser.Visible = false;

            DataTable dt = new DataTable();
            dt.Columns.Add("RegistrationID", typeof(int));
            dt.Columns.Add("OwnerID", typeof(int));
            dt.Columns.Add("VehicleID", typeof(int));
            dt.Columns.Add("FirstName", typeof(string));
            dt.Columns.Add("LastName", typeof(string));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("ContactNumber", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("PlateNumber", typeof(string));
            dt.Columns.Add("Make", typeof(string));
            dt.Columns.Add("Model", typeof(string));
            dt.Columns.Add("Year", typeof(string));
            dt.Columns.Add("Color", typeof(string));
            dt.Columns.Add("Engine", typeof(string));
            dt.Columns.Add("Chassis", typeof(string));
            dt.Columns.Add("RegistrationDate", typeof(DateTime));
            dt.Columns.Add("ExpirationDate", typeof(DateTime));
            dt.Columns.Add("Status", typeof(string));

            using (var db = new VehicleRegistrationDBEntities1())
            {
                var owners = db.Owner.ToList();
                var vehicles = db.Vehicle.ToList();
                var registrations = db.Registration.ToList();

                foreach (var o in owners)
                {
                    var ownerVehicles = vehicles.Where(v => v.OwnerID == o.OwnerID);
                    foreach (var v in ownerVehicles)
                    {
                        var vehicleRegs = registrations.Where(r => r.VehicleID == v.VehicleID);
                        foreach (var r in vehicleRegs)
                        {
                            dt.Rows.Add(
                                r.RegistrationID, o.OwnerID, v.VehicleID, o.FirstName,o.LastName,o.Address,o.ContactNumber, o.Email, v.PlateNumber, v.Make, v.Model, v.Year, v.Color, v.EngineNumber, v.ChassisNumber, r.RegistrationDate,r.ExpirationDate,r.Status
                            );
                        }
                    }
                }
            }

            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
        }
        private void LoadUsers()
        {
            lastLoadedTable = "Users";
            label1.Text = "Users";

            btnDeleteUser.Visible = true; 
            

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Username", typeof(string));
            dt.Columns.Add("Password", typeof(string));


            using (var db = new VehicleRegistrationDBEntities1())
            {
                foreach (var u in db.Users.ToList())
                {
                    dt.Rows.Add(u.Id, u.Username, u.Password);
                }
            }

            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
        }

        private void btnOwners_Click(object sender, EventArgs e)
        {
            LoadOwners();
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            LoadVehicles(); ;
        }

        private void btnRegistrations_Click(object sender, EventArgs e)
        {
            LoadRegistrations();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete.",
                                "Select User to Delete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this user?",
                                              "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            using (var db = new VehicleRegistrationDBEntities1())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    db.Users.Remove(user);
                    db.SaveChanges();
                    MessageBox.Show("User deleted successfully.",
                                "Deleted Successfully",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                    LoadUsers(); 
                }
            }
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            switch (lastLoadedTable)
            {
                case "Owners":
                    LoadOwners();
                    break;
                case "Vehicles":
                    LoadVehicles();
                    break;
                case "Registrations":
                    LoadRegistrations();
                    break;
                case "Users":
                    LoadUsers();
                    break;
                default:
                    MessageBox.Show("No table loaded yet.",
                                "No Table",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                    break;
            }

            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
           
            string keyword = txtSearch.Text.Trim().Replace("'", "''"); // escape single quotes

            DataTable dt = dataGridView1.DataSource as DataTable;
            if (dt == null) return;

            if (string.IsNullOrEmpty(keyword))
            {
                // If search box is empty, show all rows
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                // Filter only string columns
                string filter = string.Join(" OR ",
                    dt.Columns.Cast<DataColumn>()
                    .Where(c => c.DataType == typeof(string))
                    .Select(c => $"[{c.ColumnName}] LIKE '%{keyword}%'")
                );

                dt.DefaultView.RowFilter = filter;
            }
        }
    }
}

