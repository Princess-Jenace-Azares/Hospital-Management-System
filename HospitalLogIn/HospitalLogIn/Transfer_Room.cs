using System;
using System.Data;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Transfer_Room : Form
    {
        private bool loading = false;

        public Transfer_Room()
        {
            InitializeComponent();

            txtPatientName.ReadOnly = true;
            txtCurrentRoom.ReadOnly = true;

            cmbAdmissionID.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbNewRoom.DropDownStyle =
                ComboBoxStyle.DropDownList;

            dtpDateOfTransfer.MaxDate = DateTime.Today;

            btnTransfer.Click += btnTransfer_Click;
            btnRefresh.Click += btnRefresh_Click;

            cmbAdmissionID.SelectedIndexChanged +=
                cmbAdmissionID_SelectedIndexChanged;

            this.Shown += Transfer_Room_Shown;
        }

        private void Transfer_Room_Shown(
            object sender,
            EventArgs e)
        {
            LoadAdmissions();
            LoadTransfers();
        }

        private void LoadAdmissions()
        {
            try
            {
                loading = true;

                DataTable dt = Db.GetTable(@"
                    SELECT
                        a.AdmissionID,
                        p.PatientName,
                        a.Room,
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

            DataRowView row =
                cmbAdmissionID.SelectedItem as DataRowView;

            if (cmbAdmissionID.SelectedIndex == -1 ||
                row == null)
            {
                ClearDetails();
                return;
            }

            txtPatientName.Text =
                Convert.ToString(row["PatientName"]);

            txtCurrentRoom.Text =
                Convert.ToString(row["Room"]);

            LoadRooms(txtCurrentRoom.Text);
        }

        private void LoadRooms(string currentRoom)
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT RoomName, Display
                    FROM vw_RoomAvailability
                    WHERE RoomName <> @cur
                      AND Available > 0
                    ORDER BY RoomName",
                    Db.P("@cur", currentRoom));

                cmbNewRoom.DataSource = null;
                cmbNewRoom.DisplayMember = "Display";
                cmbNewRoom.ValueMember = "RoomName";
                cmbNewRoom.DataSource = dt;
                cmbNewRoom.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the available rooms.",
                    ex);
            }
        }

        private void LoadTransfers()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        t.TransferID,
                        t.AdmissionID,
                        p.PatientName,
                        t.FromRoom,
                        t.ToRoom,
                        t.TransferDate,
                        t.Reason
                    FROM Room_Transfers t
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = t.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY t.TransferID DESC");

                UiHelper.BindGrid(dgvTransfers, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load transfer history.",
                    ex);
            }
        }

        private void btnTransfer_Click(
            object sender,
            EventArgs e)
        {
            int admissionID;

            if (!int.TryParse(
                    Convert.ToString(cmbAdmissionID.SelectedValue),
                    out admissionID) ||
                cmbNewRoom.SelectedIndex == -1)
            {
                UiHelper.Warn(
                    "Please select an admission and the new room.");

                return;
            }

            if (txtReasonOfTransfer.Text.Trim().Length == 0)
            {
                UiHelper.Warn(
                    "Please enter the reason of transfer.");

                return;
            }

            try
            {
                Db.Execute(
                    @"EXEC dbo.sp_TransferRoom
                        @AdmissionID = @a,
                        @NewRoom = @r,
                        @TransferDate = @d,
                        @Reason = @why",
                    Db.P("@a", admissionID),
                    Db.P("@r", Convert.ToString(cmbNewRoom.SelectedValue)),
                    Db.P("@d", dtpDateOfTransfer.Value.Date),
                    Db.P("@why", txtReasonOfTransfer.Text.Trim()));

                UiHelper.Info(
                    "Patient transferred successfully!\n\n" +
                    "Billing must click Update on the bill to include the new room.",
                    "Success");

                txtReasonOfTransfer.Clear();

                LoadAdmissions();
                LoadTransfers();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Transfer Error.", ex);
            }
        }

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            txtReasonOfTransfer.Clear();

            LoadAdmissions();
            LoadTransfers();
        }

        private void ClearDetails()
        {
            txtPatientName.Clear();
            txtCurrentRoom.Clear();

            cmbNewRoom.DataSource = null;
            cmbNewRoom.Items.Clear();
        }

        private void Transfer_Room_Load(object sender, EventArgs e)
        {
            // The Shown event already loads the admissions and transfer history.
        }
      
    }
}