using System;
using System.Data.Entity;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Vehicle_Registration_System;

namespace Vehicle_Registration_System
{
    public partial class newRegistration : Form
    {
        private dashboard dashboard;
        public newRegistration(dashboard dash)
        {
            InitializeComponent();
            dashboard = dash;
        }

        private void LoadRegistrations()
        {
           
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
                                r.RegistrationID,
                                o.OwnerID,
                                v.VehicleID,
                                o.FirstName,
                                o.LastName,
                                o.Address,
                                o.ContactNumber,
                                o.Email,
                                v.PlateNumber,
                                v.Make,
                                v.Model,
                                v.Year,
                                v.Color,
                                v.EngineNumber,
                                v.ChassisNumber,
                                r.RegistrationDate,
                                r.ExpirationDate,
                                r.Status
                            );
                        }
                    }
                }
            }

            dataGridViewRegistration.DataSource = dt;
            dataGridViewRegistration.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRegistration.Columns["RegistrationID"].Visible = false;
            dataGridViewRegistration.Columns["OwnerID"].Visible = false;
            dataGridViewRegistration.Columns["VehicleID"].Visible = false;
        }
        

        private void newRegistration_Load(object sender, EventArgs e)
        {
            LoadRegistrations();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var db = new VehicleRegistrationDBEntities1()) 
            {
               
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string address = txtAddress.Text.Trim();
                string email = txtEmail.Text.Trim();
                string contactText = txtContact.Text.Trim();

                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(contactText))
                {
                    MessageBox.Show("All owner fields must be filled.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string contactNo = contactText;
                if (!contactNo.All(char.IsDigit))
                {
                    MessageBox.Show("Contact number must contain digits only.", "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                string plateNo = txtPlateNo.Text.Trim();
                string make = cmbMake.SelectedItem?.ToString();
                string model = txtModel.Text.Trim();
                string yearText = txtYear.Text.Trim();
                string color = txtColor.Text.Trim();
                string chassisNo = txtChassisNo.Text.Trim();
                string engineNo = txtEngineNo.Text.Trim();

                if (string.IsNullOrWhiteSpace(plateNo) || string.IsNullOrWhiteSpace(make) ||
                    string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(yearText) ||
                    string.IsNullOrWhiteSpace(color) || string.IsNullOrWhiteSpace(chassisNo) ||
                    string.IsNullOrWhiteSpace(engineNo))
                {
                    MessageBox.Show("All vehicle fields must be filled.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(yearText, out int year))
                {
                    MessageBox.Show("Year must be a valid integer.", "Invalid Year", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (year < 1886 || year > DateTime.Now.Year)
                {
                    MessageBox.Show($"Year must be between 1886 and {DateTime.Now.Year}.","Invalid Year",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }

                try
                {
                 
                    Owner newOwner = new Owner
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        Address = address,
                        ContactNumber = contactNo,
                        Email = email,
                       
                    };
                    db.Owner.Add(newOwner);
                    db.SaveChanges();

                   
                    Vehicle newVehicle = new Vehicle
                    {
                        OwnerID = newOwner.OwnerID, 
                        PlateNumber = plateNo,
                        Make = make,
                        Model = model,
                        Year = year,
                        Color = color,
                        ChassisNumber = chassisNo,
                        EngineNumber = engineNo
                    };
                    db.Vehicle.Add(newVehicle);
                    db.SaveChanges();

                    
                    Registration newReg = new Registration
                    {
                        VehicleID = newVehicle.VehicleID, // link to newly created vehicle
                        RegistrationDate = DateTime.Now,
                        ExpirationDate = DateTime.Now.AddYears(3),
                        Status = "Active" 
                    };
                    db.Registration.Add(newReg);
                    db.SaveChanges();

                    MessageBox.Show("Owner, Vehicle, and Registration saved successfully!", "Successfully Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRegistrations();
                    dashboard.LoadDashboard();

                   
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtAddress.Clear();
                    txtContact.Clear();
                    txtEmail.Clear();
                    txtPlateNo.Clear();
                    cmbMake.SelectedIndex = -1;
                    txtModel.Clear();
                    txtYear.Clear();
                    txtColor.Clear();
                    txtChassisNo.Clear();
                    txtEngineNo.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving data: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtPlateNo.Clear();
            cmbMake.SelectedIndex = -1;
            txtModel.Clear();
            txtYear.Clear();
            txtColor.Clear();
            txtChassisNo.Clear();
            txtEngineNo.Clear();
            txtFirstName.Focus();
            btnSave.Enabled = true;
        }

        private void dataGridViewRegistration_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
            // Prevent header clicks
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewRegistration.Rows[e.RowIndex];

            // Fill textbox
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtContact.Text = row.Cells["ContactNumber"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtPlateNo.Text = row.Cells["PlateNumber"].Value?.ToString();
            cmbMake.SelectedItem = row.Cells["Make"].Value?.ToString();
            txtModel.Text = row.Cells["Model"].Value?.ToString();
            txtYear.Text = row.Cells["Year"].Value?.ToString();
            txtColor.Text = row.Cells["Color"].Value?.ToString();
            txtChassisNo.Text = row.Cells["Chassis"].Value?.ToString();
            txtEngineNo.Text = row.Cells["Engine"].Value?.ToString();

            btnSave.Enabled = false;

    }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (dataGridViewRegistration.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to delete.", "Select A Row", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

          
            int registrationID = Convert.ToInt32(dataGridViewRegistration.CurrentRow.Cells["RegistrationID"].Value);
            int vehicleID = Convert.ToInt32(dataGridViewRegistration.CurrentRow.Cells["VehicleID"].Value);
            int ownerID = Convert.ToInt32(dataGridViewRegistration.CurrentRow.Cells["OwnerID"].Value);

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this record and all related data?",
                                              "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            using (var db = new VehicleRegistrationDBEntities1())
            {
                try
                {
                    //  Delete Registration linked to this Vehicle
                    var regs = db.Registration.Where(r => r.VehicleID == vehicleID).ToList();
                    db.Registration.RemoveRange(regs);

                    // Delete Vehicle linked to this Owner
                    var vehicles = db.Vehicle.Where(v => v.OwnerID == ownerID).ToList();
                    db.Vehicle.RemoveRange(vehicles);

                    // Delete owneer
                    var owner = db.Owner.FirstOrDefault(o => o.OwnerID == ownerID);
                    if (owner != null)
                        db.Owner.Remove(owner);

                    db.SaveChanges();

                    MessageBox.Show("Record and related data deleted successfully!", "Info",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    
                    LoadRegistrations();
                    dashboard.LoadDashboard(); 
                    btnClear.PerformClick(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting data: " + ex.Message);
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("MM/dd/yy hh:mm:ss tt");
        }

        
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadRegistrations(); // reload all rows if search box is empty
                return;
            }

            DataTable dt = dataGridViewRegistration.DataSource as DataTable;
            if (dt == null) return;

            // Filter rows
            var filtered = dt.AsEnumerable()
                .Where(row =>
                    row["FirstName"].ToString().ToLower().Contains(keyword) ||
                    row["LastName"].ToString().ToLower().Contains(keyword) ||
                    row["Address"].ToString().ToLower().Contains(keyword) ||
                    row["ContactNumber"].ToString().ToLower().Contains(keyword) ||
                    row["Email"].ToString().ToLower().Contains(keyword) ||
                    row["PlateNumber"].ToString().ToLower().Contains(keyword) ||
                    row["Make"].ToString().ToLower().Contains(keyword) ||
                    row["Model"].ToString().ToLower().Contains(keyword) ||
                    row["Color"].ToString().ToLower().Contains(keyword) ||
                    row["Year"].ToString().ToLower().Contains(keyword) ||
                    row["Engine"].ToString().ToLower().Contains(keyword) ||
                    row["Chassis"].ToString().ToLower().Contains(keyword)
                );

            if (filtered.Any())
            {
                dataGridViewRegistration.DataSource = filtered.CopyToDataTable();
            }
            else
            {
                // If nothing matches, show empty table structure
                dataGridViewRegistration.DataSource = dt.Clone();
            }
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
              LoadRegistrations();
             txtSearch.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (dataGridViewRegistration.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Validate required owner fields
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("All owner fields must be filled.",
                                "Missing Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Validate contact number
            if (!txtContact.Text.All(char.IsDigit))
            {
                MessageBox.Show("Contact number must contain digits only.",
                                "Invalid Contact",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            //  Validate required vehicle fields
            if (string.IsNullOrWhiteSpace(txtPlateNo.Text) ||
                cmbMake.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtColor.Text) ||
                string.IsNullOrWhiteSpace(txtChassisNo.Text) ||
                string.IsNullOrWhiteSpace(txtEngineNo.Text))
            {
                MessageBox.Show("All vehicle fields must be filled.",
                                "Missing Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Validate numeric year
            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Year must be a valid integer.",
                                "Invalid Year",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // Validate year range
            if (year < 1886 || year > DateTime.Now.Year)
            {
                MessageBox.Show($"Year must be between 1886 and {DateTime.Now.Year}.",
                                "Invalid Year",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }



            int ownerID = Convert.ToInt32(dataGridViewRegistration.CurrentRow.Cells["OwnerID"].Value);
            int vehicleID = Convert.ToInt32(dataGridViewRegistration.CurrentRow.Cells["VehicleID"].Value);
            int registrationID = Convert.ToInt32(dataGridViewRegistration.CurrentRow.Cells["RegistrationID"].Value);

            using (var db = new VehicleRegistrationDBEntities1())
            {
                try
                {
                    // Get existing records
                    var owner = db.Owner.FirstOrDefault(o => o.OwnerID == ownerID);
                    var vehicle = db.Vehicle.FirstOrDefault(v => v.VehicleID == vehicleID);
                    var reg = db.Registration.FirstOrDefault(r => r.RegistrationID == registrationID);

                    if (owner == null || vehicle == null || reg == null)
                    {
                        MessageBox.Show("Record not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Update Owner
                    owner.FirstName = txtFirstName.Text.Trim();
                    owner.LastName = txtLastName.Text.Trim();
                    owner.Address = txtAddress.Text.Trim();
                    owner.ContactNumber = txtContact.Text.Trim();
                    owner.Email = txtEmail.Text.Trim();

                    // Update Vehicle
                    vehicle.PlateNumber = txtPlateNo.Text.Trim();
                    vehicle.Make = cmbMake.SelectedItem?.ToString();
                    vehicle.Model = txtModel.Text.Trim();
                    vehicle.Year = int.Parse(txtYear.Text.Trim());
                    vehicle.Color = txtColor.Text.Trim();
                    vehicle.ChassisNumber = txtChassisNo.Text.Trim();
                    vehicle.EngineNumber = txtEngineNo.Text.Trim();

                    // Update Registration 
                    reg.Status = "Active"; 

                    db.SaveChanges();

                    MessageBox.Show("Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh grid and dashboard
                    LoadRegistrations();
                    dashboard.LoadDashboard();

                    btnClear.PerformClick();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}