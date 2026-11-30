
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

            txtPatientID.ReadOnly = true;
            dtpDateOfBirth.MaxDate = DateTime.Today;

            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[]
            {
                "Male", "Female"
            });

            cmbCivilStatus.Items.Clear();
            cmbCivilStatus.Items.AddRange(new object[]
            {
                "Single", "Married", "Widowed", "Separated"
            });

            cmbBloodType.Items.Clear();
            cmbBloodType.Items.AddRange(new object[]
            {
                "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"
            });

            // BUTTON EVENTS
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;

            // SEARCH EVENTS
            btnSearch.Click += btnSearch_Click;
            txtSearch.KeyDown += txtSearch_KeyDown;

            // DATAGRIDVIEW EVENT
            dgvPatients.CellClick += dgvPatients_CellClick;

            this.Shown += Admin_Dashboard_Shown;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void Admin_Dashboard_Shown(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {
            LoadPatients();
        }

        // ==========================================
        // LOAD ALL PATIENTS
        // ==========================================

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
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load patient records.", ex);
            }
        }

        // ==========================================
        // SEARCH PATIENT
        // ==========================================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchPatients();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchPatients();
            }
        }

        private void SearchPatients()
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadPatients();
                return;
            }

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
                    WHERE
                        CONVERT(VARCHAR(20), PatientID) LIKE @search
                        OR PatientName LIKE @search
                        OR CONVERT(VARCHAR(10), DateOfBirth, 23) LIKE @search
                        OR CONVERT(VARCHAR(10), Age) LIKE @search
                        OR Gender LIKE @search
                        OR CivilStatus LIKE @search
                        OR Address LIKE @search
                        OR BloodType LIKE @search
                        OR Allergy LIKE @search
                        OR BroughtBy LIKE @search
                        OR Relation LIKE @search
                    ORDER BY PatientID DESC",
                    Db.P("@search", "%" + keyword + "%"));

                UiHelper.BindGrid(dgvPatients, dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No patient records found matching your search.",
                        "Search Results",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to search patient records.", ex);
            }
        }

        // ==========================================
        // VALIDATE OPTIONAL DECIMAL
        // ==========================================

        private bool TryOptionalDecimal(
            TextBox box,
            string fieldName,
            out object value)
        {
            value = DBNull.Value;

            if (string.IsNullOrWhiteSpace(box.Text))
                return true;

            decimal number;

            if (!decimal.TryParse(box.Text.Trim(), out number)
                || number < 0)
            {
                MessageBox.Show(
                    fieldName + " must be a valid non-negative number.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                box.Focus();
                return false;
            }

            value = number;
            return true;
        }

        // ==========================================
        // VALIDATE PATIENT INFORMATION
        // ==========================================

        private bool ValidatePatient()
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                UiHelper.Warn(
                    "Please enter the patient's name.");

                txtPatientName.Focus();
                return false;
            }

            if (cmbGender.SelectedIndex < 0)
            {
                UiHelper.Warn(
                    "Please select the patient's gender.");

                cmbGender.Focus();
                return false;
            }

            if (dtpDateOfBirth.Value.Date > DateTime.Today)
            {
                UiHelper.Warn(
                    "Date of birth cannot be in the future.");

                return false;
            }

            return true;
        }

        // ==========================================
        // GET MEASUREMENTS
        // ==========================================

        private bool GetMeasurements(
            out object height,
            out object weight,
            out object temperature)
        {
            if (!TryOptionalDecimal(
                txtHeight, "Height", out height))
            {
                weight = null;
                temperature = null;
                return false;
            }

            if (!TryOptionalDecimal(
                txtWeight, "Weight", out weight))
            {
                temperature = null;
                return false;
            }

            if (!TryOptionalDecimal(
                txtTemperature, "Temperature", out temperature))
            {
                return false;
            }

            return true;
        }

        // ==========================================
        // ADD PATIENT
        // ==========================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidatePatient())
                return;

            object height, weight, temperature;

            if (!GetMeasurements(
                out height, out weight, out temperature))
                return;

            try
            {
                Db.Execute(@"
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
                        @broughtBy,
                        @relation
                    )",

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
                    Db.P("@broughtBy", UiHelper.NullIfEmpty(txtBroughtBy.Text)),
                    Db.P("@relation", UiHelper.NullIfEmpty(txtRelation.Text))
                );

                UiHelper.Info(
                    "Patient added successfully.",
                    "Success");

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to add patient.", ex);
            }
        }

        // ==========================================
        // UPDATE PATIENT
        // ==========================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int patientID;

            if (!int.TryParse(txtPatientID.Text, out patientID))
            {
                UiHelper.Warn(
                    "Please select a patient from the table first.");

                return;
            }

            if (!ValidatePatient())
                return;

            object height, weight, temperature;

            if (!GetMeasurements(
                out height, out weight, out temperature))
                return;

            try
            {
                int rows = Db.Execute(@"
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
                        BroughtBy = @broughtBy,
                        Relation = @relation
                    WHERE PatientID = @id",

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
                    Db.P("@broughtBy", UiHelper.NullIfEmpty(txtBroughtBy.Text)),
                    Db.P("@relation", UiHelper.NullIfEmpty(txtRelation.Text)),
                    Db.P("@id", patientID)
                );

                if (rows > 0)
                {
                    UiHelper.Info(
                        "Patient updated successfully.",
                        "Success");
                }
                else
                {
                    UiHelper.Warn(
                        "Patient record was not found.");
                }

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to update patient.", ex);
            }
        }

        // ==========================================
        // PERMANENTLY DELETE PATIENT
        // ==========================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int patientID;

            if (!int.TryParse(txtPatientID.Text, out patientID))
            {
                UiHelper.Warn(
                    "Please select a patient first.");

                return;
            }

            DialogResult answer = MessageBox.Show(
                "Permanently delete this patient and all related admissions, " +
                "services, medicines, room transfers, bills, payments, " +
                "and discharge records?",
                "Confirm Permanent Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                int rows = Db.Execute(
                    "DELETE FROM Patient_Records WHERE PatientID = @id",
                    Db.P("@id", patientID));

                if (rows > 0)
                {
                    UiHelper.Info(
                        "Patient and related records were permanently deleted.",
                        "Deleted");
                }
                else
                {
                    UiHelper.Warn(
                        "Patient record was not found.");
                }

                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to delete patient.", ex);
            }
        }

        // ==========================================
        // REFRESH PATIENT RECORDS
        // ==========================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            LoadPatients();
            ClearFields();
        }

        // ==========================================
        // SELECT PATIENT FROM DATAGRIDVIEW
        // ==========================================

        private void dgvPatients_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvPatients.Rows[e.RowIndex];

            txtPatientID.Text =
                Convert.ToString(row.Cells["PatientID"].Value);

            txtPatientName.Text =
                Convert.ToString(row.Cells["PatientName"].Value);

            if (row.Cells["DateOfBirth"].Value != DBNull.Value)
            {
                dtpDateOfBirth.Value =
                    Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            }

            UiHelper.SelectItem(
                cmbGender,
                Convert.ToString(row.Cells["Gender"].Value));

            UiHelper.SelectItem(
                cmbCivilStatus,
                Convert.ToString(row.Cells["CivilStatus"].Value));

            UiHelper.SelectItem(
                cmbBloodType,
                Convert.ToString(row.Cells["BloodType"].Value));

            txtAddress.Text =
                Convert.ToString(row.Cells["Address"].Value);

            txtAllergy.Text =
                Convert.ToString(row.Cells["Allergy"].Value);

            txtHeight.Text =
                Convert.ToString(row.Cells["Height"].Value);

            txtWeight.Text =
                Convert.ToString(row.Cells["Weight"].Value);

            txtTemperature.Text =
                Convert.ToString(row.Cells["Temperature"].Value);

            txtBroughtBy.Text =
                Convert.ToString(row.Cells["BroughtBy"].Value);

            txtRelation.Text =
                Convert.ToString(row.Cells["Relation"].Value);
        }

        // ==========================================
        // CLEAR ALL INPUT FIELDS
        // ==========================================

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
    }
}
