
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Discharge_Form : Form
    {
        private decimal originalTotalBill = 0m;
        private decimal originalBalance = 0m;

        private bool isLoadingPatients = false;

        public Discharge_Form()
        {
            InitializeComponent();

            txtAdmissionID.ReadOnly = true;

            cmbPatientName.SelectedIndexChanged -=
                cmbPatientName_SelectedIndexChanged;
            cmbPatientName.SelectedIndexChanged +=
                cmbPatientName_SelectedIndexChanged;

            btnSearchPatient.Click -= btnSearchPatient_Click;
            btnSearchPatient.Click += btnSearchPatient_Click;

           

            btnDischarge.Click -= btnDischarge_Click;
            btnDischarge.Click += btnDischarge_Click;

            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;

            this.Shown -= Discharge_Form_Shown;
            this.Shown += Discharge_Form_Shown;
        }

        private void Discharge_Form_Shown(object sender, EventArgs e)
        {
            LoadAdmittedPatients();
            LoadDischargedPatients();
        }

        // ==========================================
        // LOAD ADMITTED PATIENTS
        // ==========================================

        private void LoadAdmittedPatients()
        {
            isLoadingPatients = true;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            A.AdmissionID,
                            P.PatientName
                        FROM Admission_Records A
                        INNER JOIN Patient_Records P
                            ON A.PatientID = P.PatientID
                        WHERE A.Status = 'Admitted'
                        ORDER BY P.PatientName";

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbPatientName.DataSource = null;
                        cmbPatientName.Items.Clear();

                        cmbPatientName.DisplayMember = "PatientName";
                        cmbPatientName.ValueMember = "AdmissionID";
                        cmbPatientName.DataSource = dt;
                        cmbPatientName.SelectedIndex = -1;

                        txtAdmissionID.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading admitted patients:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingPatients = false;
            }
        }

        // ==========================================
        // SEARCH PATIENT
        // ==========================================

        private void btnSearchPatient_Click(object sender, EventArgs e)
        {
            LoadAdmittedPatients();
        }

        // ==========================================
        // SELECT PATIENT
        // ==========================================

        private void cmbPatientName_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isLoadingPatients ||
                cmbPatientName.SelectedIndex == -1 ||
                cmbPatientName.SelectedValue == null ||
                cmbPatientName.SelectedValue is DataRowView)
                return;

            txtAdmissionID.Text =
                cmbPatientName.SelectedValue.ToString();

            LoadAdmissionDetails();
        }

        // ==========================================
        // GET ADMISSION ID
        // ==========================================

        private bool TryGetAdmissionID(out int admissionID)
        {
            admissionID = 0;

            if (!int.TryParse(txtAdmissionID.Text, out admissionID))
            {
                MessageBox.Show(
                    "Please select an admitted patient.",
                    "Missing Patient",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // ==========================================
        // LOAD BILL DETAILS
        // ==========================================

        private void LoadAdmissionDetails()
        {
            int admissionID;

            if (!int.TryParse(txtAdmissionID.Text, out admissionID))
                return;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            ISNULL(SUM(TotalAmount), 0) AS TotalAmount,
                            ISNULL(SUM(Balance), 0) AS Balance
                        FROM Bill_Records
                        WHERE AdmissionID = @AdmissionID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@AdmissionID",
                            SqlDbType.Int).Value = admissionID;

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                originalTotalBill =
                                    Convert.ToDecimal(reader["TotalAmount"]);

                                originalBalance =
                                    Convert.ToDecimal(reader["Balance"]);
                            }
                        }
                    }
                }

                txtBalance.Text = originalBalance.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading bill details:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // CHECK BILL
        // ==========================================

        
        // ==========================================
        // DISCHARGE PATIENT
        // ==========================================

        private void btnDischarge_Click(object sender, EventArgs e)
        {
            int admissionID;

            if (!TryGetAdmissionID(out admissionID))
                return;

            if (string.IsNullOrWhiteSpace(txtReasonOfDischarge.Text))
            {
                MessageBox.Show(
                    "Please enter the reason of discharge.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtReasonOfDischarge.Focus();
                return;
            }

            LoadAdmissionDetails();

            DialogResult result = MessageBox.Show(
                "Discharge this patient?\n\n" +
                "Admission ID: " + admissionID + "\n" +
                "Total Bill: " + originalTotalBill.ToString("0.00") + "\n" +
                "Outstanding Balance: " + originalBalance.ToString("0.00"),
                "Confirm Discharge",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    using (SqlCommand cmd =
                        new SqlCommand("dbo.DischargePatient", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(
                            "@AdmissionID",
                            SqlDbType.Int).Value = admissionID;

                        SqlParameter totalBill =
                            cmd.Parameters.Add(
                                "@TotalBill", SqlDbType.Decimal);

                        totalBill.Precision = 10;
                        totalBill.Scale = 2;
                        totalBill.Value = originalTotalBill;

                        SqlParameter discount =
                            cmd.Parameters.Add(
                                "@DiscountAmount", SqlDbType.Decimal);

                        discount.Precision = 10;
                        discount.Scale = 2;
                        discount.Value = 0m;

                        SqlParameter finalBill =
                            cmd.Parameters.Add(
                                "@FinalBill", SqlDbType.Decimal);

                        finalBill.Precision = 10;
                        finalBill.Scale = 2;
                        finalBill.Value = originalBalance;

                        cmd.Parameters.Add(
                            "@ReasonOfDischarge",
                            SqlDbType.NVarChar,
                            500).Value =
                            txtReasonOfDischarge.Text.Trim();

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Patient discharged successfully!\n\n" +
                    "Please proceed to the Payment Form for discounts and payment.",
                    "Discharge Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadAdmittedPatients();
                LoadDischargedPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error discharging patient:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOAD DISCHARGED PATIENTS
        // ==========================================

        private void LoadDischargedPatients()
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            D.DischargeID,
                            D.AdmissionID,
                            P.PatientName,
                            D.DischargeDate,
                            D.TotalBill,
                            D.DiscountAmount,
                            D.FinalBill,
                            D.PaymentStatus,
                            D.ReasonOfDischarge
                        FROM Discharge_Records D
                        INNER JOIN Patient_Records P
                            ON D.PatientID = P.PatientID
                        ORDER BY D.DischargeDate DESC";

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvDischargedPatients.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading discharge records:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // REFRESH
        // ==========================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAdmittedPatients();
            LoadDischargedPatients();
            ClearFields();
        }

        // ==========================================
        // CLEAR FIELDS
        // ==========================================

        private void ClearFields()
        {
            cmbPatientName.SelectedIndex = -1;

            txtAdmissionID.Clear();
            txtReasonOfDischarge.Clear();
            txtBalance.Clear();

            originalTotalBill = 0m;
            originalBalance = 0m;
        }
    }
}
