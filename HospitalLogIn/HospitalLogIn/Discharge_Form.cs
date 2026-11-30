using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Discharge_Form : Form
    {
        private bool loading = false;

        public Discharge_Form()
        {
            InitializeComponent();

            txtPatientID.ReadOnly = true;
            txtPatientName.ReadOnly = true;
            txtTotalBill.ReadOnly = true;
            txtBalance.ReadOnly = true;

            cmbAdmissionID.DropDownStyle =
                ComboBoxStyle.DropDownList;

            btnDischarge.Click += btnDischarge_Click;
            btnRefresh.Click += btnRefresh_Click;

            cmbAdmissionID.SelectedIndexChanged +=
                cmbAdmissionID_SelectedIndexChanged;

            this.Shown += Discharge_Form_Shown;
        }

        private void Discharge_Form_Shown(
            object sender,
            EventArgs e)
        {
            LoadAdmissions();
            LoadDischargedPatients();
        }

        private void LoadAdmissions()
        {
            try
            {
                loading = true;

                DataTable dt = Db.GetTable(@"
                    SELECT
                        a.AdmissionID,
                        CAST(a.AdmissionID AS VARCHAR(20))
                            + ' - ' + p.PatientName AS AdmissionInfo
                    FROM Admission_Records a
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    WHERE a.Status = 'Admitted'
                    ORDER BY a.AdmissionID DESC");

                cmbAdmissionID.DataSource = null;
                cmbAdmissionID.DisplayMember = "AdmissionInfo";
                cmbAdmissionID.ValueMember = "AdmissionID";
                cmbAdmissionID.DataSource = dt;
                cmbAdmissionID.SelectedIndex = -1;

                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load admissions.",
                    ex);
            }
            finally
            {
                loading = false;
            }
        }

        private void cmbAdmissionID_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (loading)
                return;

            int admissionID;

            if (!int.TryParse(
                Convert.ToString(cmbAdmissionID.SelectedValue),
                out admissionID))
            {
                ClearFields();
                return;
            }

            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        a.PatientID,
                        p.PatientName,
                        b.NetAmount,
                        b.Balance
                    FROM Admission_Records a
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    LEFT JOIN Bill_Records b
                        ON b.AdmissionID = a.AdmissionID
                    WHERE a.AdmissionID = @id
                      AND a.Status = 'Admitted'",
                    Db.P("@id", admissionID));

                if (dt.Rows.Count == 0)
                {
                    ClearFields();
                    return;
                }

                DataRow r = dt.Rows[0];

                txtPatientID.Text =
                    Convert.ToString(r["PatientID"]);

                txtPatientName.Text =
                    Convert.ToString(r["PatientName"]);

                if (r["NetAmount"] == DBNull.Value)
                {
                    txtTotalBill.Text = "0.00";
                    txtBalance.Text = "No bill";
                }
                else
                {
                    txtTotalBill.Text =
                        Convert.ToDecimal(r["NetAmount"])
                        .ToString("N2");

                    txtBalance.Text =
                        Convert.ToDecimal(r["Balance"])
                        .ToString("N2");
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to retrieve the admission information.",
                    ex);
            }
        }

        private void btnDischarge_Click(
            object sender,
            EventArgs e)
        {
            int admissionID;

            if (!int.TryParse(
                Convert.ToString(cmbAdmissionID.SelectedValue),
                out admissionID))
            {
                UiHelper.Warn("Please select an admission.");
                return;
            }

            if (txtReasonOfDischarge.Text.Trim().Length == 0)
            {
                UiHelper.Warn(
                    "Please enter the reason of discharge.");

                txtReasonOfDischarge.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to discharge this patient?",
                "Confirm Discharge",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con =
                    DatabaseConnection.GetConnection())
                using (SqlCommand cmd =
                    new SqlCommand("dbo.DischargePatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        "@AdmissionID",
                        SqlDbType.Int).Value = admissionID;

                    cmd.Parameters.Add(
                        "@Reason",
                        SqlDbType.VarChar,
                        500).Value =
                        txtReasonOfDischarge.Text.Trim();

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                UiHelper.Info(
                    "Patient discharged successfully!",
                    "Success");

                txtReasonOfDischarge.Clear();

                LoadAdmissions();
                LoadDischargedPatients();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Discharge Error.",
                    ex);
            }
        }

        private void LoadDischargedPatients()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        d.DischargeID,
                        d.AdmissionID,
                        a.PatientID,
                        p.PatientName,
                        d.DischargeDate,
                        d.FinalBill,
                        d.DischargeStatus,
                        d.Reason
                    FROM Discharge_Records d
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = d.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY d.DischargeID DESC");

                UiHelper.BindGrid(
                    dgvDischargedPatients,
                    dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load discharge records.",
                    ex);
            }
        }

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            txtReasonOfDischarge.Clear();

            LoadAdmissions();
            LoadDischargedPatients();
        }

        private void ClearFields()
        {
            txtPatientID.Clear();
            txtPatientName.Clear();
            txtTotalBill.Clear();
            txtBalance.Clear();
        }

        private void Discharge_Form_Load(
            object sender,
            EventArgs e)
        {
        }

        private void panel1_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void dgvDischargedPatients_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}