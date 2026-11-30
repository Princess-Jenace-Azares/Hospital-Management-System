using System;
using System.Data;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Attendant__Nurse_Dashboard : Form
    {
        private bool loading = false;
        private string selectedRoom = null;
        private string selectedStatus = null;

        public Attendant__Nurse_Dashboard()
        {
            InitializeComponent();

            txtAdmissionID.ReadOnly = true;
            txtPatientID.ReadOnly = true;
            txtBloodType.ReadOnly = true;
            txtAllergy.ReadOnly = true;
            txtHeight.ReadOnly = true;

            cmbPatientName.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNurse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConsciousness.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServices.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbConsciousness.Items.Clear();
            cmbConsciousness.Items.AddRange(new object[]
            {
                "Conscious",
                "Semi-conscious",
                "Unconscious"
            });

            dtpAdmissionDate.MaxDate = DateTime.Today;
            lblRoomAvailability.Text = "";

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnRoomSearch.Click += btnRoomSearch_Click;

            cmbPatientName.SelectedIndexChanged +=
                cmbPatientName_SelectedIndexChanged;

            cmbRoom.SelectedIndexChanged +=
                cmbRoom_SelectedIndexChanged;

            dgvAdmission.CellClick += dgvAdmission_CellClick;

            this.Shown += Attendant__Nurse_Dashboard_Shown;
        }

        private void Attendant__Nurse_Dashboard_Shown(
            object sender,
            EventArgs e)
        {
            LoadLookups();
            LoadAdmissions();
        }

        private static void Bind(
            ComboBox box,
            DataTable table,
            string display,
            string value)
        {
            box.DataSource = null;
            box.DisplayMember = display;
            box.ValueMember = value;
            box.DataSource = table;
            box.SelectedIndex = -1;
        }

        private void LoadLookups()
        {
            try
            {
                loading = true;

                Bind(
                    cmbPatientName,
                    Db.GetTable(
                        "SELECT PatientID, PatientName FROM Patient_Records ORDER BY PatientName"),
                    "PatientName",
                    "PatientID");

                Bind(
                    cmbDoctor,
                    Db.GetTable(
                        "SELECT DoctorID, DoctorName FROM Doctors ORDER BY DoctorName"),
                    "DoctorName",
                    "DoctorID");

                Bind(
                    cmbNurse,
                    Db.GetTable(
                        "SELECT NurseID, NurseName FROM Nurses ORDER BY NurseName"),
                    "NurseName",
                    "NurseID");

                Bind(
                    cmbRoom,
                    Db.GetTable(
                        "SELECT RoomName, Display FROM vw_RoomAvailability ORDER BY RoomName"),
                    "Display",
                    "RoomName");

                Bind(
                    cmbServices,
                    Db.GetTable(
                        "SELECT ServiceName FROM Service_Catalog ORDER BY ServiceName"),
                    "ServiceName",
                    "ServiceName");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load the lists.", ex);
            }
            finally
            {
                loading = false;
            }
        }

        private void LoadAdmissions()
        {
            try
            {
                DataTable table = Db.GetTable(@"
                    SELECT
                        a.AdmissionID,
                        a.PatientID,
                        p.PatientName,
                        a.AdmissionDate,
                        a.Room,
                        d.DoctorName AS Doctor,
                        n.NurseName AS Nurse,
                        a.Consciousness,
                        a.ReasonOfAdmission,
                        a.Status,
                        a.DoctorID,
                        a.NurseID
                    FROM Admission_Records a
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    LEFT JOIN Doctors d
                        ON d.DoctorID = a.DoctorID
                    LEFT JOIN Nurses n
                        ON n.NurseID = a.NurseID
                    ORDER BY a.AdmissionID DESC");

                UiHelper.BindGrid(dgvAdmission, table);

                dgvAdmission.Columns["DoctorID"].Visible = false;
                dgvAdmission.Columns["NurseID"].Visible = false;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load admission records.",
                    ex);
            }
        }

        private void cmbPatientName_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (loading)
                return;

            int patientID;

            if (!int.TryParse(
                Convert.ToString(cmbPatientName.SelectedValue),
                out patientID))
            {
                txtPatientID.Clear();
                txtBloodType.Clear();
                txtAllergy.Clear();
                txtHeight.Clear();
                return;
            }

            try
            {
                DataTable dt = Db.GetTable(
                    @"SELECT PatientID, BloodType, Allergy, Height
                      FROM Patient_Records
                      WHERE PatientID = @id",
                    Db.P("@id", patientID));

                if (dt.Rows.Count == 0)
                    return;

                DataRow r = dt.Rows[0];

                txtPatientID.Text =
                    Convert.ToString(r["PatientID"]);

                txtBloodType.Text =
                    Convert.ToString(r["BloodType"]);

                txtAllergy.Text =
                    Convert.ToString(r["Allergy"]);

                txtHeight.Text =
                    r["Height"] == DBNull.Value
                    ? ""
                    : Convert.ToDecimal(r["Height"]).ToString("0.##");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load patient information.",
                    ex);
            }
        }

        private void cmbRoom_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (loading)
                return;

            if (cmbRoom.SelectedIndex == -1)
            {
                lblRoomAvailability.Text = "";
                return;
            }

            try
            {
                DataTable dt = Db.GetTable(
                    @"SELECT RatePerDay, Available, Capacity
                      FROM vw_RoomAvailability
                      WHERE RoomName = @r",
                    Db.P("@r", Convert.ToString(cmbRoom.SelectedValue)));

                if (dt.Rows.Count == 0)
                    return;

                DataRow r = dt.Rows[0];

                int available = Convert.ToInt32(r["Available"]);

                lblRoomAvailability.Text =
                    (available > 0 ? "Available: " : "FULL: ") +
                    available + " of " + r["Capacity"] +
                    " beds  |  " +
                    UiHelper.Money(Convert.ToDecimal(r["RatePerDay"])) +
                    " per day";
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to check the room.", ex);
            }
        }

        private void btnRoomSearch_Click(
            object sender,
            EventArgs e)
        {
            string term = txtRoomSearch.Text.Trim();

            if (term.Length == 0)
            {
                UiHelper.Warn(
                    "Type a room name or room type (for example: 104 or Private) to search.");

                return;
            }

            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT TOP 1 RoomName
                    FROM vw_RoomAvailability
                    WHERE RoomName LIKE @t
                       OR RoomType LIKE @t
                    ORDER BY
                        CASE WHEN Available > 0 THEN 0 ELSE 1 END,
                        RoomName",
                    Db.P("@t", "%" + term + "%"));

                if (dt.Rows.Count == 0)
                {
                    lblRoomAvailability.Text =
                        "No room matches \"" + term + "\".";

                    return;
                }

                cmbRoom.SelectedValue =
                    Convert.ToString(dt.Rows[0]["RoomName"]);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Room search error.", ex);
            }
        }

        private bool ValidateForm()
        {
            if (cmbRoom.SelectedIndex == -1 ||
                cmbDoctor.SelectedIndex == -1 ||
                cmbNurse.SelectedIndex == -1 ||
                cmbConsciousness.SelectedIndex == -1 ||
                txtReasonOfAdmission.Text.Trim().Length == 0)
            {
                UiHelper.Warn(
                    "Please select the room, doctor, nurse and consciousness, and enter the reason of admission.");

                return false;
            }

            if (dtpAdmissionDate.Value.Date > DateTime.Today)
            {
                UiHelper.Warn(
                    "Admission date cannot be in the future.");

                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int patientID;

            if (!int.TryParse(
                Convert.ToString(cmbPatientName.SelectedValue),
                out patientID))
            {
                UiHelper.Warn("Please select a patient.");
                return;
            }

            if (!ValidateForm())
                return;

            string room =
                Convert.ToString(cmbRoom.SelectedValue);

            try
            {
                object active = Db.GetScalar(
                    @"SELECT COUNT(*)
                      FROM Admission_Records
                      WHERE PatientID = @id
                        AND Status = 'Admitted'",
                    Db.P("@id", patientID));

                if (Convert.ToInt32(active) > 0)
                {
                    UiHelper.Warn(
                        "This patient already has an active admission.");

                    return;
                }

                object free = Db.GetScalar(
                    @"SELECT Available
                      FROM vw_RoomAvailability
                      WHERE RoomName = @r",
                    Db.P("@r", room));

                if (free == null || Convert.ToInt32(free) <= 0)
                {
                    UiHelper.Warn(
                        "That room has no available beds. Please choose another room.");

                    return;
                }

                object service =
                    cmbServices.SelectedIndex == -1
                    ? null
                    : cmbServices.SelectedValue;

                Db.Execute(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;

                    INSERT INTO Admission_Records
                    (
                        PatientID,
                        AdmissionDate,
                        Room,
                        DoctorID,
                        NurseID,
                        Consciousness,
                        ReasonOfAdmission
                    )
                    VALUES
                    (
                        @pid,
                        @date,
                        @room,
                        @doctor,
                        @nurse,
                        @consc,
                        @reason
                    );

                    DECLARE @id INT = SCOPE_IDENTITY();

                    IF @service IS NOT NULL
                    BEGIN
                        INSERT INTO Services_Charges
                        (
                            AdmissionID,
                            ServiceName,
                            Quantity,
                            UnitPrice
                        )
                        SELECT
                            @id,
                            ServiceName,
                            1,
                            UnitPrice
                        FROM Service_Catalog
                        WHERE ServiceName = @service;
                    END;

                    COMMIT TRANSACTION;",
                    Db.P("@pid", patientID),
                    Db.P("@date", dtpAdmissionDate.Value.Date),
                    Db.P("@room", room),
                    Db.P("@doctor", Convert.ToInt32(cmbDoctor.SelectedValue)),
                    Db.P("@nurse", Convert.ToInt32(cmbNurse.SelectedValue)),
                    Db.P("@consc", cmbConsciousness.Text),
                    Db.P("@reason", txtReasonOfAdmission.Text.Trim()),
                    Db.P("@service", service));

                UiHelper.Info(
                    "Admission added successfully!",
                    "Success");

                LoadLookups();
                LoadAdmissions();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Admission Error.", ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int admissionID;

            if (!int.TryParse(txtAdmissionID.Text, out admissionID))
            {
                UiHelper.Warn(
                    "Please select an admission record from the list first.");

                return;
            }

            if (selectedStatus != "Admitted")
            {
                UiHelper.Warn(
                    "Only active (Admitted) admissions can be updated.");

                return;
            }

            if (!ValidateForm())
                return;

            if (Convert.ToString(cmbRoom.SelectedValue) != selectedRoom)
            {
                UiHelper.Warn(
                    "To change the patient's room, please use the Transfer Room page.");

                return;
            }

            try
            {
                int rows = Db.Execute(@"
                    UPDATE Admission_Records
                    SET
                        AdmissionDate = @date,
                        DoctorID = @doctor,
                        NurseID = @nurse,
                        Consciousness = @consc,
                        ReasonOfAdmission = @reason
                    WHERE AdmissionID = @id
                      AND Status = 'Admitted'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM Room_Transfers t
                          WHERE t.AdmissionID = @id
                            AND t.TransferDate < @date
                      )",
                    Db.P("@date", dtpAdmissionDate.Value.Date),
                    Db.P("@doctor", Convert.ToInt32(cmbDoctor.SelectedValue)),
                    Db.P("@nurse", Convert.ToInt32(cmbNurse.SelectedValue)),
                    Db.P("@consc", cmbConsciousness.Text),
                    Db.P("@reason", txtReasonOfAdmission.Text.Trim()),
                    Db.P("@id", admissionID));

                if (rows > 0)
                {
                    UiHelper.Info(
                        "Admission updated successfully!",
                        "Success");
                }
                else
                {
                    UiHelper.Warn(
                        "Nothing was updated. The admission may not be active, or the date is later than a room transfer.");
                }

                LoadAdmissions();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Update Admission Error.",
                    ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int admissionID;

            if (!int.TryParse(txtAdmissionID.Text, out admissionID))
            {
                UiHelper.Warn(
                    "Please select an admission record first.");

                return;
            }

            DialogResult confirm = MessageBox.Show(
                "WARNING: This will permanently delete the admission and ALL related services, medicines, " +
                "transfers, bills, cash payments and discharge records.\n\n" +
                "Are you sure you want to continue?",
                "Confirm Permanent Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int rows = Db.Execute(
                    "DELETE FROM Admission_Records WHERE AdmissionID = @id",
                    Db.P("@id", admissionID));

                if (rows > 0)
                {
                    UiHelper.Info(
                        "Admission and all its related records were permanently deleted!",
                        "Deleted");
                }
                else
                {
                    UiHelper.Warn("Admission record not found.");
                }

                LoadLookups();
                LoadAdmissions();
                ClearFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to delete the admission.",
                    ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLookups();
            LoadAdmissions();
            ClearFields();
        }

        private void dgvAdmission_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAdmission.Rows[e.RowIndex];

            txtAdmissionID.Text =
                Convert.ToString(row.Cells["AdmissionID"].Value);

            selectedRoom =
                Convert.ToString(row.Cells["Room"].Value);

            selectedStatus =
                Convert.ToString(row.Cells["Status"].Value);

            cmbPatientName.SelectedValue =
                Convert.ToInt32(row.Cells["PatientID"].Value);

            if (row.Cells["AdmissionDate"].Value != DBNull.Value)
            {
                dtpAdmissionDate.Value =
                    Convert.ToDateTime(row.Cells["AdmissionDate"].Value);
            }

            cmbRoom.SelectedValue = selectedRoom;

            if (row.Cells["DoctorID"].Value != DBNull.Value)
            {
                cmbDoctor.SelectedValue =
                    Convert.ToInt32(row.Cells["DoctorID"].Value);
            }
            else
            {
                cmbDoctor.SelectedIndex = -1;
            }

            if (row.Cells["NurseID"].Value != DBNull.Value)
            {
                cmbNurse.SelectedValue =
                    Convert.ToInt32(row.Cells["NurseID"].Value);
            }
            else
            {
                cmbNurse.SelectedIndex = -1;
            }

            UiHelper.SelectItem(
                cmbConsciousness,
                Convert.ToString(row.Cells["Consciousness"].Value));

            txtReasonOfAdmission.Text =
                Convert.ToString(row.Cells["ReasonOfAdmission"].Value);

            cmbServices.SelectedIndex = -1;
        }

        private void ClearFields()
        {
            txtAdmissionID.Clear();

            cmbPatientName.SelectedIndex = -1;
            cmbRoom.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            cmbNurse.SelectedIndex = -1;
            cmbConsciousness.SelectedIndex = -1;
            cmbServices.SelectedIndex = -1;

            txtPatientID.Clear();
            txtBloodType.Clear();
            txtAllergy.Clear();
            txtHeight.Clear();

            txtReasonOfAdmission.Clear();
            txtRoomSearch.Clear();

            lblRoomAvailability.Text = "";
            dtpAdmissionDate.Value = DateTime.Today;

            selectedRoom = null;
            selectedStatus = null;

            dgvAdmission.ClearSelection();
        }

        private void Attendant__Nurse_Dashboard_Load(
            object sender,
            EventArgs e)
        {
        }

        private void panel2_Paint(
            object sender,
            PaintEventArgs e)
        {
        }
    }
}