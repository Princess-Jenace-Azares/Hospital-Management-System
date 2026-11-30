using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class BIllingStaff : Form
    {
        private bool loading = false;
        private int selectedAdmissionID = 0;

        public BIllingStaff()
        {
            InitializeComponent();

            txtBillID.ReadOnly = true;
            txtPatientName.ReadOnly = true;
            txtRoomRate.ReadOnly = true;
            txtDaysStayed.ReadOnly = true;
            txtRoomCharge.ReadOnly = true;
            txtServicesTotal.ReadOnly = true;
            txtMedicineTotal.ReadOnly = true;
            txtAmount.ReadOnly = true;
            txtPaymentStatus.ReadOnly = true;

            cmbAdmissionID.DropDownStyle =
                ComboBoxStyle.DropDownList;

            btnAdd.Click += btnGenerateBill_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;

            cmbAdmissionID.SelectedIndexChanged +=
                cmbAdmissionID_SelectedIndexChanged;

            dgvBilling.CellClick += dgvBilling_CellClick;

            this.Shown += BIllingStaff_Shown;
        }

        private void BIllingStaff_Shown(
            object sender,
            EventArgs e)
        {
            LoadAdmissions();
            LoadBilling();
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

                ClearDetails();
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

            int id;

            if (!int.TryParse(
                Convert.ToString(cmbAdmissionID.SelectedValue),
                out id))
            {
                ClearDetails();
                return;
            }

            selectedAdmissionID = id;
            ShowBilling(id);
        }

        private void ShowBilling(int admissionID)
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        p.PatientName,
                        ISNULL(rm.RatePerDay, 0) AS RoomRate,

                        ISNULL(
                            (
                                SELECT SUM(Days)
                                FROM dbo.fn_RoomStay(a.AdmissionID)
                            ), 0
                        ) AS DaysStayed,

                        ISNULL(
                            (
                                SELECT SUM(Charge)
                                FROM dbo.fn_RoomStay(a.AdmissionID)
                            ), 0
                        ) AS RoomCharge,

                        ISNULL(
                            (
                                SELECT SUM(TotalAmount)
                                FROM Services_Charges
                                WHERE AdmissionID = a.AdmissionID
                            ), 0
                        ) AS ServicesTotal,

                        ISNULL(
                            (
                                SELECT SUM(TotalAmount)
                                FROM Medication_Records
                                WHERE AdmissionID = a.AdmissionID
                            ), 0
                        ) AS MedicineTotal,

                        b.BillNo,
                        b.BillStatus

                    FROM Admission_Records a
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    LEFT JOIN Rooms rm
                        ON rm.RoomName = a.Room
                    LEFT JOIN Bill_Records b
                        ON b.AdmissionID = a.AdmissionID
                    WHERE a.AdmissionID = @id",
                    Db.P("@id", admissionID));

                if (dt.Rows.Count == 0)
                {
                    ClearDetails();
                    return;
                }

                DataRow r = dt.Rows[0];

                decimal room =
                    Convert.ToDecimal(r["RoomCharge"]);

                decimal services =
                    Convert.ToDecimal(r["ServicesTotal"]);

                decimal medicine =
                    Convert.ToDecimal(r["MedicineTotal"]);

                txtPatientName.Text =
                    Convert.ToString(r["PatientName"]);

                txtRoomRate.Text =
                    Convert.ToDecimal(r["RoomRate"]).ToString("N2");

                txtDaysStayed.Text =
                    Convert.ToString(r["DaysStayed"]);

                txtRoomCharge.Text =
                    room.ToString("N2");

                txtServicesTotal.Text =
                    services.ToString("N2");

                txtMedicineTotal.Text =
                    medicine.ToString("N2");

                txtAmount.Text =
                    (room + services + medicine).ToString("N2");

                if (r["BillNo"] == DBNull.Value)
                {
                    txtBillID.Clear();
                    txtPaymentStatus.Text = "No bill yet";
                }
                else
                {
                    txtBillID.Text =
                        Convert.ToString(r["BillNo"]);

                    txtPaymentStatus.Text =
                        Convert.ToString(r["BillStatus"]);
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load billing information.",
                    ex);
            }
        }

        private void LoadBilling()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        b.BillNo,
                        b.AdmissionID,
                        p.PatientName,
                        b.DaysStayed,
                        b.RoomCharge,
                        b.ServicesTotal,
                        b.MedicineTotal,
                        b.TotalAmount,
                        b.DiscountAmount,
                        b.NetAmount,
                        b.AmountPaid,
                        b.Balance,
                        b.BillStatus
                    FROM Bill_Records b
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = b.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY b.BillNo DESC");

                UiHelper.BindGrid(dgvBilling, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load billing records.",
                    ex);
            }
        }

        private int RunGenerateBill(int admissionID)
        {
            using (SqlConnection con =
                DatabaseConnection.GetConnection())
            using (SqlCommand cmd =
                new SqlCommand("dbo.sp_GenerateBill", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(
                    "@AdmissionID",
                    SqlDbType.Int).Value = admissionID;

                SqlParameter bill =
                    cmd.Parameters.Add("@BillNo", SqlDbType.Int);

                bill.Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();

                return Convert.ToInt32(bill.Value);
            }
        }

        private void btnGenerateBill_Click(
            object sender,
            EventArgs e)
        {
            if (selectedAdmissionID == 0)
            {
                UiHelper.Warn("Please select an Admission ID.");
                return;
            }

            if (txtBillID.Text.Trim().Length > 0)
            {
                UiHelper.Warn(
                    "A bill already exists for this admission. " +
                    "Click Update to refresh it with the latest charges.");

                return;
            }

            try
            {
                int billNo =
                    RunGenerateBill(selectedAdmissionID);

                ShowBilling(selectedAdmissionID);
                LoadBilling();

                UiHelper.Info(
                    "Bill generated successfully!\n" +
                    "Bill No: " + billNo +
                    "\nTotal: " + txtAmount.Text,
                    "Success");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to generate the bill.",
                    ex);
            }
        }

        private void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            if (selectedAdmissionID == 0 ||
                txtBillID.Text.Trim().Length == 0)
            {
                UiHelper.Warn(
                    "Please select an admission that already has a bill.");

                return;
            }

            try
            {
                RunGenerateBill(selectedAdmissionID);

                ShowBilling(selectedAdmissionID);
                LoadBilling();

                UiHelper.Info(
                    "Bill updated with the latest room, service and medicine charges.",
                    "Success");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to update the bill.",
                    ex);
            }
        }

        private void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            int billNo;

            if (!int.TryParse(txtBillID.Text, out billNo))
            {
                UiHelper.Warn("Please select a bill first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Permanently delete this bill?\n\nThis cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int rows = Db.Execute(
                    @"DELETE FROM Bill_Records
                      WHERE BillNo = @b
                        AND AmountPaid = 0",
                    Db.P("@b", billNo));

                if (rows == 0)
                {
                    UiHelper.Warn(
                        "This bill cannot be deleted because cash payments " +
                        "were already received for it (or it was not found).");

                    return;
                }

                UiHelper.Info("Bill deleted.", "Success");

                LoadAdmissions();
                LoadBilling();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Delete Billing Error.",
                    ex);
            }
        }

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            LoadAdmissions();
            LoadBilling();
        }

        private void dgvBilling_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int admissionID = Convert.ToInt32(
                dgvBilling.Rows[e.RowIndex]
                    .Cells["AdmissionID"].Value);

            selectedAdmissionID = admissionID;

            loading = true;
            cmbAdmissionID.SelectedValue = admissionID;
            loading = false;

            ShowBilling(admissionID);
        }

        private void ClearDetails()
        {
            selectedAdmissionID = 0;

            txtBillID.Clear();
            txtPatientName.Clear();
            txtRoomRate.Clear();
            txtDaysStayed.Clear();
            txtRoomCharge.Clear();
            txtServicesTotal.Clear();
            txtMedicineTotal.Clear();
            txtAmount.Clear();
            txtPaymentStatus.Clear();
        }

        private void BIllingStaff_Load(
            object sender,
            EventArgs e)
        {
        }

        private void panel1_Paint(
            object sender,
            PaintEventArgs e)
        {
        }
    }
}