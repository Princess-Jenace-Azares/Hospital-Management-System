using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();

            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[]
            {
                "Male",
                "Female"
            });

            cmbCivilStatus.Items.Clear();
            cmbCivilStatus.Items.AddRange(new object[]
            {
                "Single",
                "Married",
                "Widowed",
                "Separated"
            });

            cmbBloodType.Items.Clear();
            cmbBloodType.Items.AddRange(new object[]
            {
                "A+", "A-", "B+", "B-",
                "AB+", "AB-", "O+", "O-"
            });

            txtPatientID.ReadOnly = true;
            dtpDateOfBirth.MaxDate = DateTime.Today;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;
            dgvPatients.CellClick += dgvPatients_CellClick;

            this.Shown += Admin_Dashboard_Shown;
        }

        private void Admin_Dashboard_Shown(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void LoadPatients()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        PatientID,
                        PatientName,
                        DateOfBirth,
                        Age,
                        Gender,
                        CivilStatus,
                        Address,
                        BloodType,
                        Allergy,
                        Height,
                        Weight,
                        Temperature,
                        BroughtBy,
                        Relation,
                        RegistrationDate
                    FROM Patient_Records
                    ORDER BY PatientID DESC");

                UiHelper.BindGrid(dgvPatients, dt);

                dgvPatients.Columns["PatientID"].HeaderText = "Patient ID";
                dgvPatients.Columns["PatientName"].HeaderText = "Patient Name";
                dgvPatients.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                dgvPatients.Columns["CivilStatus"].HeaderText = "Civil Status";
                dgvPatients.Columns["BloodType"].HeaderText = "Blood Type";
                dgvPatients.Columns["RegistrationDate"].HeaderText = "Registration Date";

                dgvPatients.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load patient records.", ex);
            }
        }

        private bool ValidatePatient()
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                UiHelper.Warn("Please enter the patient's name.");
                txtPatientName.Focus();
                return false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                UiHelper.Warn("Please select the patient's gender.");
                cmbGender.Focus();
                return false;
            }

            if (dtpDateOfBirth.Value.Date > DateTime.Today)
            {
                UiHelper.Warn("Date of birth cannot be in the future.");
                return false;
            }

            return true;
        }

        private bool TryGetMeasurements(
            out object height,
            out object weight,
            out object temperature)
        {
            height = DBNull.Value;
            weight = DBNull.Value;
            temperature = DBNull.Value;

            decimal number;

            if (txtHeight.Text.Trim().Length > 0)
            {
                if (!decimal.TryParse(txtHeight.Text.Trim(), out number) ||
                    number <= 0 || number > 300)
                {
                    UiHelper.Warn("Please enter a valid height in centimeters.");
                    txtHeight.Focus();
                    return false;
                }

                height = number;
            }

            if (txtWeight.Text.Trim().Length > 0)
            {
                if (!decimal.TryParse(txtWeight.Text.Trim(), out number) ||
                    number <= 0 || number > 500)
                {
                    UiHelper.Warn("Please enter a valid weight in kilograms.");
                    txtWeight.Focus();
                    return false;
                }

                weight = number;
            }

            if (txtTemperature.Text.Trim().Length > 0)
            {
                if (!decimal.TryParse(txtTemperature.Text.Trim(), out number) ||
                    number < 30 || number > 45)
                {
                    UiHelper.Warn("Please enter a valid body temperature.");
                    txtTemperature.Focus();
                    return false;
                }

                temperature = number;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidatePatient())
                return;

            object height;
            object weight;
            object temperature;

            if (!TryGetMeasurements(
                out height,
                out weight,
                out temperature))
                return;

            try
            {
                string sql = @"
                    INSERT INTO Patient_Records
                    (
                        PatientName,
                        DateOfBirth,
                        Gender,
                        CivilStatus,
                        Address,
                        BloodType,
                        Allergy,
                        Height,
                        Weight,
                        Temperature,
                        BroughtBy,
                        Relation
                    )
                    VALUES
                    (
                        @name,
                        @dob,
                        @gender,
                        @civil,
                        @address,
                        @blood,
                        @allergy,
                        @height,
                        @weight,
                        @temperature,
                        @brought,
                        @relation
                    )";

                Db.Execute(
                    sql,
                    Db.P("@name", txtPatientName.Text.Trim()),
                    Db.P("@dob", dtpDateOfBirth.Value.Date),
                    Db.P("@gender", cmbGender.Text),
                    Db.P("@civil", UiHelper.NullIfEmpty(cmbCivilStatus.Text)),
                    Db.P("@address", UiHelper.NullIfEmpty(txtAddress.Text)),
                    Db.P("@blood", UiHelper.NullIfEmpty(cmbBloodType.Text)),
                    Db.P("@allergy", UiHelper.NullIfEmpty(txtAllergy.Text)),
                    Db.P("@height", height),
                    Db.P("@weight", weight),
                    Db.P("@temperature", temperature),
                    Db.P("@brought", UiHelper.NullIfEmpty(txtBroughtBy.Text)),
                    Db.P("@relation", UiHelper.NullIfEmpty(txtRelation.Text))
                );

                UiHelper.Info("Patient added successfully.", "Success");

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to add patient.", ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int patientID;

            if (!int.TryParse(txtPatientID.Text, out patientID))
            {
                UiHelper.Warn("Please select a patient from the table first.");
                return;
            }

            if (!ValidatePatient())
                return;

            object height;
            object weight;
            object temperature;

            if (!TryGetMeasurements(
                out height,
                out weight,
                out temperature))
                return;

            try
            {
                string sql = @"
                    UPDATE Patient_Records
                    SET
                        PatientName = @name,
                        DateOfBirth = @dob,
                        Gender = @gender,
                        CivilStatus = @civil,
                        Address = @address,
                        BloodType = @blood,
                        Allergy = @allergy,
                        Height = @height,
                        Weight = @weight,
                        Temperature = @temperature,
                        BroughtBy = @brought,
                        Relation = @relation
                    WHERE PatientID = @id";

                int result = Db.Execute(
                    sql,
                    Db.P("@name", txtPatientName.Text.Trim()),
                    Db.P("@dob", dtpDateOfBirth.Value.Date),
                    Db.P("@gender", cmbGender.Text),
                    Db.P("@civil", UiHelper.NullIfEmpty(cmbCivilStatus.Text)),
                    Db.P("@address", UiHelper.NullIfEmpty(txtAddress.Text)),
                    Db.P("@blood", UiHelper.NullIfEmpty(cmbBloodType.Text)),
                    Db.P("@allergy", UiHelper.NullIfEmpty(txtAllergy.Text)),
                    Db.P("@height", height),
                    Db.P("@weight", weight),
                    Db.P("@temperature", temperature),
                    Db.P("@brought", UiHelper.NullIfEmpty(txtBroughtBy.Text)),
                    Db.P("@relation", UiHelper.NullIfEmpty(txtRelation.Text)),
                    Db.P("@id", patientID)
                );

                if (result > 0)
                    UiHelper.Info("Patient updated successfully.", "Success");
                else
                    UiHelper.Warn("Patient record was not found.");

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to update patient.", ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int patientID;

            if (!int.TryParse(txtPatientID.Text, out patientID))
            {
                UiHelper.Warn("Please select a patient first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Permanently delete this patient and all related hospital records?\n\n" +
                "This includes admissions, room transfers, services, medicines, " +
                "bills, payments, and discharge records.\n\n" +
                "This action cannot be undone.",
                "Confirm Permanent Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int result = Db.Execute(
                    "DELETE FROM Patient_Records WHERE PatientID = @id",
                    Db.P("@id", patientID));

                if (result > 0)
                {
                    UiHelper.Info(
                        "Patient and related records were permanently deleted.",
                        "Deletion Successful");
                }
                else
                {
                    UiHelper.Warn("Patient record was not found.");
                }

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to delete patient. Check the database foreign-key relationships.",
                    ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPatients();
            ClearFields();
        }

        private void dgvPatients_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPatients.Rows[e.RowIndex];

            txtPatientID.Text =
                Convert.ToString(row.Cells["PatientID"].Value);

            txtPatientName.Text =
                Convert.ToString(row.Cells["PatientName"].Value);

            if (row.Cells["DateOfBirth"].Value != DBNull.Value)
            {
                dtpDateOfBirth.Value =
                    Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            }

            cmbGender.Text =
                Convert.ToString(row.Cells["Gender"].Value);

            cmbCivilStatus.Text =
                Convert.ToString(row.Cells["CivilStatus"].Value);

            txtAddress.Text =
                Convert.ToString(row.Cells["Address"].Value);

            cmbBloodType.Text =
                Convert.ToString(row.Cells["BloodType"].Value);

            txtAllergy.Text =
                Convert.ToString(row.Cells["Allergy"].Value);

            txtHeight.Text =
                UiHelper.FormatValue(row.Cells["Height"].Value);

            txtWeight.Text =
                UiHelper.FormatValue(row.Cells["Weight"].Value);

            txtTemperature.Text =
                UiHelper.FormatValue(row.Cells["Temperature"].Value);

            txtBroughtBy.Text =
                Convert.ToString(row.Cells["BroughtBy"].Value);

            txtRelation.Text =
                Convert.ToString(row.Cells["Relation"].Value);
        }

        private void ClearFields()
        {
            txtPatientID.Clear();
            txtPatientName.Clear();
            txtAddress.Clear();
            txtAllergy.Clear();
            txtHeight.Clear();
            txtWeight.Clear();
            txtTemperature.Clear();
            txtBroughtBy.Clear();
            txtRelation.Clear();

            cmbGender.SelectedIndex = -1;
            cmbCivilStatus.SelectedIndex = -1;
            cmbBloodType.SelectedIndex = -1;

            dtpDateOfBirth.Value = DateTime.Today;

            dgvPatients.ClearSelection();
        }

        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}