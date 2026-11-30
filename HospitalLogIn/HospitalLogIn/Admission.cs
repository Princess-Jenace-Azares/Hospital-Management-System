
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Attendant__Nurse_Dashboard : Form
    {
        private DataTable admissionTable = new DataTable();

        // Medicine prices are stored internally.
        private readonly Dictionary<string, decimal> medicinePrices =
            new Dictionary<string, decimal>()
        {
            { "Paracetamol", 5.00m },
            { "Ibuprofen", 8.00m },
            { "Mefenamic Acid", 10.00m },
            { "Cetirizine", 6.00m },
            { "Loratadine", 8.00m },
            { "Diphenhydramine", 7.00m },
            { "Omeprazole", 12.00m },
            { "Famotidine", 10.00m },
            { "Antacid", 8.00m },
            { "Oral Rehydration Solution", 20.00m },
            { "Vitamin C", 5.00m },
            { "Multivitamins", 10.00m },
            { "Amlodipine", 8.00m },
            { "Losartan", 10.00m },
            { "Metformin", 8.00m },
            { "Salbutamol Nebule", 25.00m },
            { "Amoxicillin", 15.00m },
            { "Cefalexin", 20.00m },
            { "Cefuroxime", 35.00m },
            { "Azithromycin", 30.00m },
            { "Ciprofloxacin", 20.00m },
            { "Co-Amoxiclav", 35.00m },
            { "Dextrose 5% - 500mL", 80.00m },
            { "Dextrose 5% - 1L", 120.00m },
            { "Dextrose 10% - 500mL", 100.00m },
            { "Dextrose 10% - 1L", 150.00m },
            { "Normal Saline - 500mL", 75.00m },
            { "Normal Saline - 1L", 110.00m },
            { "Lactated Ringer's - 500mL", 85.00m },
            { "Lactated Ringer's - 1L", 125.00m },
            { "Sterile Water - 500mL", 60.00m },
            { "Syringe 3mL", 5.00m },
            { "Syringe 5mL", 7.00m },
            { "Syringe 10mL", 10.00m },
            { "IV Set", 45.00m },
            { "Disposable Gloves", 10.00m },
            { "Gauze", 15.00m },
            { "Cotton", 10.00m },
            { "Medical Alcohol", 25.00m }
        };

        // Service prices are internal and are not displayed in cmbServices.
        // Sample project rates; adjust these values as needed.
        private readonly Dictionary<string, decimal> servicePrices =
            new Dictionary<string, decimal>()
        {
            { "Consultation", 500.00m },
            { "Laboratory", 1000.00m },
            { "X-Ray", 1500.00m },
            { "Medical Checkup", 800.00m },
            { "Medication", 300.00m },
            { "Room Service", 2000.00m },
            { "Blood Test (CBC)", 650.00m },
            { "Urinalysis", 250.00m },
            { "Fecalysis", 250.00m },
            { "Blood Chemistry", 1200.00m },
            { "ECG", 900.00m },
            { "Ultrasound", 1800.00m },
            { "CT Scan", 4500.00m },
            { "MRI", 8500.00m },
            { "2D Echo", 2500.00m },
            { "Oxygen Therapy", 700.00m },
            { "Nebulization", 350.00m },
            { "Wound Dressing", 500.00m },
            { "Physical Therapy", 1000.00m },
            { "Surgical Supplies", 1500.00m }
        };

        public Attendant__Nurse_Dashboard()
        {
            InitializeComponent();

            ConfigureMedicineComboBox();
            LoadMedicines();

            LoadPatients();
            LoadDoctors();
            LoadNurses();
            LoadServices();

            LoadAdmissionRecords();
            LoadRoomChoices();

            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;

            btnRoomSearch.Click -= btnRoomSearch_Click;
            btnRoomSearch.Click += btnRoomSearch_Click;

            btnSearchMed.Click -= btnSearchMed_Click;
            btnSearchMed.Click += btnSearchMed_Click;

            cmbMedicine.SelectedIndexChanged -=
                cmbMedicine_SelectedIndexChanged;

            cmbMedicine.SelectedIndexChanged +=
                cmbMedicine_SelectedIndexChanged;

            dgvAdmission.CellClick -= dgvAdmission_CellClick;
            dgvAdmission.CellClick += dgvAdmission_CellClick;

            cmbRoom.DropDown -= cmbRoom_DropDown;
            cmbRoom.DropDown += cmbRoom_DropDown;

            cmbWard.DropDown -= cmbWard_DropDown;
            cmbWard.DropDown += cmbWard_DropDown;

            cmbICU.DropDown -= cmbICU_DropDown;
            cmbICU.DropDown += cmbICU_DropDown;
        }

        // =====================================================
        // DATABASE CONNECTION
        // =====================================================

        private SqlConnection GetConnection()
        {
            return DatabaseConnection.GetConnection();
        }

        // =====================================================
        // MEDICINE FUNCTIONS
        // =====================================================

        private void ConfigureMedicineComboBox()
        {
            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDown;

            cmbMedicine.AutoCompleteMode =
                AutoCompleteMode.SuggestAppend;

            cmbMedicine.AutoCompleteSource =
                AutoCompleteSource.ListItems;
        }

        private void LoadMedicines()
        {
            cmbMedicine.BeginUpdate();

            try
            {
                cmbMedicine.Items.Clear();

                foreach (string medicine in medicinePrices.Keys)
                {
                    cmbMedicine.Items.Add(medicine);
                }
            }
            finally
            {
                cmbMedicine.EndUpdate();
            }
        }

        private void btnSearchMed_Click(object sender, EventArgs e)
        {
            string searchText = cmbMedicine.Text.Trim();

            cmbMedicine.BeginUpdate();

            try
            {
                cmbMedicine.Items.Clear();

                foreach (string medicine in medicinePrices.Keys)
                {
                    if (medicine.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        cmbMedicine.Items.Add(medicine);
                    }
                }
            }
            finally
            {
                cmbMedicine.EndUpdate();
            }

            if (cmbMedicine.Items.Count == 0)
            {
                MessageBox.Show("No medicine found.");

                LoadMedicines();
                cmbMedicine.Text = searchText;
                return;
            }

            cmbMedicine.Text = searchText;
            cmbMedicine.DroppedDown = true;
            cmbMedicine.SelectionStart = cmbMedicine.Text.Length;
            cmbMedicine.SelectionLength = 0;
        }

        private void cmbMedicine_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbMedicine.SelectedItem != null)
            {
                cmbMedicine.Text =
                    cmbMedicine.SelectedItem.ToString();
            }
        }

        private decimal GetMedicinePrice(string medicineName)
        {
            decimal price;

            if (medicinePrices.TryGetValue(
                medicineName.Trim(), out price))
            {
                return price;
            }

            return 0;
        }

        private bool ValidateMedicine()
        {
            if (string.IsNullOrWhiteSpace(cmbMedicine.Text))
                return true;

            string medicineName = cmbMedicine.Text.Trim();

            if (!medicinePrices.ContainsKey(medicineName))
            {
                MessageBox.Show("Please select a valid medicine.");
                return false;
            }

            int quantity;

            if (!int.TryParse(txtMedQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Please enter a valid medicine quantity.");
                txtMedQuantity.Focus();
                return false;
            }

            return true;
        }

        // =====================================================
        // LOAD PATIENTS
        // =====================================================

        private void LoadPatients()
        {
            try
            {
                cmbPatientName.Items.Clear();

                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT PatientName FROM Patient_Records ORDER BY PatientName",
                    con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbPatientName.Items.Add(
                                reader["PatientName"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patients: " + ex.Message);
            }
        }

        // =====================================================
        // LOAD DOCTORS
        // =====================================================

        private void LoadDoctors()
        {
            try
            {
                cmbDoctor.Items.Clear();

                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT DoctorName FROM Doctors ORDER BY DoctorName",
                    con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbDoctor.Items.Add(
                                reader["DoctorName"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message);
            }
        }

        // =====================================================
        // LOAD NURSES
        // =====================================================

        private void LoadNurses()
        {
            try
            {
                cmbNurse.Items.Clear();

                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT NurseName FROM Nurses ORDER BY NurseName",
                    con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbNurse.Items.Add(
                                reader["NurseName"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading nurses: " + ex.Message);
            }
        }

        // =====================================================
        // LOAD SERVICES
        // =====================================================

        private void LoadServices()
        {
            cmbServices.BeginUpdate();

            try
            {
                cmbServices.Items.Clear();

                foreach (string serviceName in servicePrices.Keys)
                {
                    // The ComboBox displays only the service name.
                    cmbServices.Items.Add(serviceName);
                }
            }
            finally
            {
                cmbServices.EndUpdate();
            }
        }

        private decimal GetServicePrice(string serviceName)
        {
            decimal price;

            if (!string.IsNullOrWhiteSpace(serviceName) &&
                servicePrices.TryGetValue(serviceName.Trim(), out price))
            {
                return price;
            }

            return 0m;
        }

        private bool ValidateSelectedService()
        {
            if (string.IsNullOrWhiteSpace(cmbServices.Text))
                return true; // Selecting a service is optional.

            if (!servicePrices.ContainsKey(cmbServices.Text.Trim()))
            {
                MessageBox.Show("Please select a valid hospital service.");
                cmbServices.Focus();
                return false;
            }

            return true;
        }

        // Saves one selected cmbServices item into Services_Charges.
        // The existing Billing Form can include it in its AdmissionID total.
        private void InsertAdmissionServiceCharge(
            SqlConnection con,
            SqlTransaction transaction,
            int admissionID,
            int patientID,
            string serviceName)
        {
            decimal unitPrice = GetServicePrice(serviceName);

            if (unitPrice <= 0m)
                return;

            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Services_Charges
                  (AdmissionID, PatientID, ServiceName,
                   Quantity, UnitPrice, TotalAmount)
                  VALUES
                  (@AdmissionID, @PatientID, @ServiceName,
                   1, @UnitPrice, @TotalAmount)",
                con, transaction))
            {
                cmd.Parameters.Add("@AdmissionID", SqlDbType.Int)
                    .Value = admissionID;
                cmd.Parameters.Add("@PatientID", SqlDbType.Int)
                    .Value = patientID;
                cmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 150)
                    .Value = serviceName;

                SqlParameter unitPriceParameter =
                    cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                unitPriceParameter.Precision = 10;
                unitPriceParameter.Scale = 2;
                unitPriceParameter.Value = unitPrice;

                SqlParameter totalParameter =
                    cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal);
                totalParameter.Precision = 10;
                totalParameter.Scale = 2;
                totalParameter.Value = unitPrice;

                cmd.ExecuteNonQuery();
            }
        }

        // ROOM MANAGEMENT
        // =====================================================

        private void LoadRoomChoices()
        {
            LoadPrivateRooms();
            LoadWardRooms();
            LoadICURooms();
        }

        private void LoadPrivateRooms()
        {
            cmbRoom.Items.Clear();

            for (int number = 201; number <= 230; number++)
            {
                string room = "Room " + number;

                if (!IsRoomOccupied(room))
                    cmbRoom.Items.Add(room);
            }
        }

        private void LoadWardRooms()
        {
            cmbWard.Items.Clear();

            for (int ward = 101; ward <= 103; ward++)
            {
                for (int bed = 1; bed <= 6; bed++)
                {
                    string room = "Ward " + ward + " B" + bed;

                    if (!IsRoomOccupied(room))
                        cmbWard.Items.Add(room);
                }
            }
        }

        private void LoadICURooms()
        {
            cmbICU.Items.Clear();

            for (int number = 1; number <= 10; number++)
            {
                string room = "ICU " + number;

                if (!IsRoomOccupied(room))
                    cmbICU.Items.Add(room);
            }
        }

        private void cmbRoom_DropDown(object sender, EventArgs e)
        {
            LoadPrivateRooms();
        }

        private void cmbWard_DropDown(object sender, EventArgs e)
        {
            LoadWardRooms();
        }

        private void cmbICU_DropDown(object sender, EventArgs e)
        {
            LoadICURooms();
        }

        private string NormalizeRoom(string room)
        {
            if (string.IsNullOrWhiteSpace(room))
                return "";

            room = room.Trim();

            if (room.StartsWith(
                "Ward ", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = room.Split(
                    new char[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 3)
                {
                    int number;

                    if (int.TryParse(parts[1], out number) &&
                        number >= 1 && number <= 3)
                    {
                        room = "Ward " + (100 + number) +
                               " " + parts[2];
                    }
                }
            }

            return room;
        }

        private string GetSelectedRoom()
        {
            if (cmbRoom.SelectedItem != null)
                return NormalizeRoom(cmbRoom.SelectedItem.ToString());

            if (!string.IsNullOrWhiteSpace(cmbRoom.Text))
                return NormalizeRoom(cmbRoom.Text);

            if (cmbWard.SelectedItem != null)
                return NormalizeRoom(cmbWard.SelectedItem.ToString());

            if (!string.IsNullOrWhiteSpace(cmbWard.Text))
                return NormalizeRoom(cmbWard.Text);

            if (cmbICU.SelectedItem != null)
                return NormalizeRoom(cmbICU.SelectedItem.ToString());

            if (!string.IsNullOrWhiteSpace(cmbICU.Text))
                return NormalizeRoom(cmbICU.Text);

            return "";
        }

        private void ClearRoomSelections()
        {
            cmbRoom.SelectedIndex = -1;
            cmbWard.SelectedIndex = -1;
            cmbICU.SelectedIndex = -1;

            cmbRoom.Text = "";
            cmbWard.Text = "";
            cmbICU.Text = "";
        }

        private bool IsRoomOccupied(
            string room, int excludeAdmissionID = 0)
        {
            room = NormalizeRoom(room);

            try
            {
                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*)
                      FROM Admission_Records
                      WHERE Status = 'Active'
                      AND AdmissionID <> @AdmissionID
                      AND (
                          Room = @Room
                          OR TransferredRoom = @Room
                      )", con))
                {
                    cmd.Parameters.AddWithValue(
                        "@AdmissionID", excludeAdmissionID);

                    cmd.Parameters.AddWithValue("@Room", room);

                    con.Open();

                    return Convert.ToInt32(
                        cmd.ExecuteScalar()) > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking room: " + ex.Message);
                return true;
            }
        }
        // =====================================
        // HIDDEN ROOM AND DOCTOR OPERATION FEES
        // =====================================

        // Doctor's fee is PER OPERATION, not per day.
        private decimal GetDoctorOperationFee(string doctorName)
        {
            if (string.IsNullOrWhiteSpace(doctorName))
                return 0m;

            string name = doctorName.Trim().ToLower();

            if (name.Contains("azares"))
                return 10000m; // Highest

            if (name.Contains("sunga"))
                return 7000m;  // Medium

            if (name.Contains("lejano"))
                return 5000m;  // Lowest

            return 0m;
        }


        // Room rates are PER DAY.
        private decimal GetRoomDailyRate(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName))
                return 0m;

            string room = roomName.Trim().ToLower();

            if (room.StartsWith("room"))
                return 1500m;  // Private room

            if (room.StartsWith("ward"))
                return 500m;   // Ward bed

            if (room.StartsWith("icu"))
                return 3500m;  // ICU bed

            return 0m;
        }


        // Calculate the number of hospital days.
        // Minimum charge is one day.
        private int GetHospitalDays(DateTime admissionDate, DateTime dischargeDate)
        {
            int days = (dischargeDate.Date - admissionDate.Date).Days;

            if (days < 1)
                days = 1;

            return days;
        }


        // Calculate room charge.
        private decimal CalculateRoomCharge(
            string roomName,
            DateTime admissionDate,
            DateTime dischargeDate)
        {
            decimal dailyRate = GetRoomDailyRate(roomName);

            int days = GetHospitalDays(admissionDate, dischargeDate);

            return dailyRate * days;
        }


        // Calculate doctor operation charge.
        private decimal CalculateOperationCharge(string doctorName)
        {
            return GetDoctorOperationFee(doctorName);
        }

        // =====================================================
        // GET DATABASE IDS
        // =====================================================

        private int GetRecordID(
            string tableName,
            string idColumn,
            string nameColumn,
            string name)
        {
            // Only internal, fixed table/column names are passed here.
            string query = "SELECT " + idColumn +
                           " FROM " + tableName +
                           " WHERE " + nameColumn + " = @Name";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Name", name);

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt32(result);
            }
        }

        private int GetPatientID(string name)
        {
            return GetRecordID(
                "Patient_Records", "PatientID", "PatientName", name);
        }

        private int GetDoctorID(string name)
        {
            return GetRecordID(
                "Doctors", "DoctorID", "DoctorName", name);
        }

        private int GetNurseID(string name)
        {
            return GetRecordID(
                "Nurses", "NurseID", "NurseName", name);
        }

        private string GetDoctorName(int id)
        {
            return GetRecordName("Doctors", "DoctorName", "DoctorID", id);
        }

        private string GetNurseName(int id)
        {
            return GetRecordName("Nurses", "NurseName", "NurseID", id);
        }

        private string GetRecordName(
            string tableName,
            string nameColumn,
            string idColumn,
            int id)
        {
            if (id <= 0)
                return "";

            string query = "SELECT " + nameColumn +
                           " FROM " + tableName +
                           " WHERE " + idColumn + " = @ID";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null || result == DBNull.Value
                    ? ""
                    : result.ToString();
            }
        }

        // =====================================================
        // INSERT MEDICINE CHARGE
        // =====================================================

        private void InsertMedicineCharge(
            SqlConnection con,
            SqlTransaction transaction,
            int admissionID,
            int patientID,
            string medicineName,
            int quantity)
        {
            decimal unitPrice = GetMedicinePrice(medicineName);
            decimal totalAmount = unitPrice * quantity;

            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Services_Charges
                (AdmissionID, PatientID, ServiceName,
                 Quantity, UnitPrice, TotalAmount)
                VALUES
                (@AdmissionID, @PatientID, @ServiceName,
                 @Quantity, @UnitPrice, @TotalAmount)",
                con, transaction))
            {
                cmd.Parameters.AddWithValue("@AdmissionID", admissionID);
                cmd.Parameters.AddWithValue("@PatientID", patientID);
                cmd.Parameters.AddWithValue("@ServiceName", medicineName);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                cmd.ExecuteNonQuery();
            }
        }

        // =====================================================
        // ADD ADMISSION
        // =====================================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbPatientName.SelectedItem == null ||
                cmbDoctor.SelectedItem == null ||
                cmbNurse.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a patient, doctor, and nurse.");
                return;
            }

            string room = GetSelectedRoom();

            if (string.IsNullOrWhiteSpace(room))
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            if (!ValidateMedicine())
                return;

            if (!ValidateSelectedService())
                return;

            room = NormalizeRoom(room);

            if (IsRoomOccupied(room))
            {
                MessageBox.Show(
                    "This room is already occupied. Please select another room.");

                LoadRoomChoices();
                return;
            }

            string patientName = cmbPatientName.SelectedItem.ToString();
            string doctorName = cmbDoctor.SelectedItem.ToString();
            string nurseName = cmbNurse.SelectedItem.ToString();

            int patientID = GetPatientID(patientName);
            int doctorID = GetDoctorID(doctorName);
            int nurseID = GetNurseID(nurseName);

            if (patientID == 0 || doctorID == 0 || nurseID == 0)
            {
                MessageBox.Show(
                    "Unable to find the selected patient, doctor, or nurse.");
                return;
            }

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            int admissionID;

                            string query = @"
                                INSERT INTO Admission_Records
                                (
                                    PatientID,
                                    AdmissionDate,
                                    PatientName,
                                    Room,
                                    Status,
                                    ReasonOfAdmission,
                                    DoctorID,
                                    NurseID,
                                    TransferredRoom,
                                    DateOfTransfer
                                )
                                VALUES
                                (
                                    @PatientID,
                                    @AdmissionDate,
                                    @PatientName,
                                    @Room,
                                    'Active',
                                    @Reason,
                                    @DoctorID,
                                    @NurseID,
                                    @TransferredRoom,
                                    @DateOfTransfer
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(
                                query, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@PatientID", patientID);

                                cmd.Parameters.AddWithValue(
                                    "@AdmissionDate",
                                    dtpAdmissionDate.Value.Date);

                                cmd.Parameters.AddWithValue(
                                    "@PatientName", patientName);

                                cmd.Parameters.AddWithValue("@Room", room);

                                cmd.Parameters.AddWithValue(
                                    "@Reason",
                                    txtReasonOfAdmission.Text.Trim());

                                cmd.Parameters.AddWithValue(
                                    "@DoctorID", doctorID);

                                cmd.Parameters.AddWithValue(
                                    "@NurseID", nurseID);

                                cmd.Parameters.AddWithValue(
                                    "@TransferredRoom",
                                    DBNull.Value);

                                cmd.Parameters.AddWithValue(
                                    "@DateOfTransfer",
                                    DBNull.Value);

                                admissionID = Convert.ToInt32(
                                    cmd.ExecuteScalar());
                            }

                            if (!string.IsNullOrWhiteSpace(cmbMedicine.Text))
                            {
                                string medicineName = cmbMedicine.Text.Trim();
                                int quantity = Convert.ToInt32(txtMedQuantity.Text);

                                InsertMedicineCharge(
                                    con,
                                    transaction,
                                    admissionID,
                                    patientID,
                                    medicineName,
                                    quantity);
                            }

                            // Save the selected cmbServices charge during admission.
                            // Service quantity is 1 for this admission selection.
                            if (!string.IsNullOrWhiteSpace(cmbServices.Text))
                            {
                                InsertAdmissionServiceCharge(
                                    con,
                                    transaction,
                                    admissionID,
                                    patientID,
                                    cmbServices.Text.Trim());
                            }

                            transaction.Commit();

                            MessageBox.Show(
                                "Patient successfully admitted. Status: Active.");

                            ClearFields();
                            LoadAdmissionRecords();
                            LoadRoomChoices();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding admission: " + ex.Message);
            }
        }

        // =====================================================
        // UPDATE ADMISSION
        // =====================================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int admissionID;

            if (!int.TryParse(txtAdmissionID.Text, out admissionID))
            {
                MessageBox.Show("Please select an admission record.");
                return;
            }

            if (cmbPatientName.SelectedItem == null ||
                cmbDoctor.SelectedItem == null ||
                cmbNurse.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a patient, doctor, and nurse.");
                return;
            }

            string room = GetSelectedRoom();

            if (string.IsNullOrWhiteSpace(room))
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            room = NormalizeRoom(room);

            if (IsRoomOccupied(room, admissionID))
            {
                MessageBox.Show("This room is occupied by another patient.");
                return;
            }

            string patientName = cmbPatientName.SelectedItem.ToString();

            int patientID = GetPatientID(patientName);
            int doctorID = GetDoctorID(cmbDoctor.SelectedItem.ToString());
            int nurseID = GetNurseID(cmbNurse.SelectedItem.ToString());

            if (patientID == 0 || doctorID == 0 || nurseID == 0)
            {
                MessageBox.Show("Unable to find the selected records.");
                return;
            }

            try
            {
                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE Admission_Records
                      SET PatientID = @PatientID,
                          AdmissionDate = @AdmissionDate,
                          PatientName = @PatientName,
                          Room = @Room,
                          ReasonOfAdmission = @Reason,
                          DoctorID = @DoctorID,
                          NurseID = @NurseID,
                          TransferredRoom = @TransferredRoom,
                          DateOfTransfer = @DateOfTransfer
                      WHERE AdmissionID = @AdmissionID", con))
                {
                    cmd.Parameters.AddWithValue("@PatientID", patientID);
                    cmd.Parameters.AddWithValue(
                        "@AdmissionDate", dtpAdmissionDate.Value.Date);
                    cmd.Parameters.AddWithValue("@PatientName", patientName);
                    cmd.Parameters.AddWithValue("@Room", room);
                    cmd.Parameters.AddWithValue(
                        "@Reason", txtReasonOfAdmission.Text.Trim());
                    cmd.Parameters.AddWithValue("@DoctorID", doctorID);
                    cmd.Parameters.AddWithValue("@NurseID", nurseID);

                    cmd.Parameters.AddWithValue(
                        "@TransferredRoom",
                        string.IsNullOrWhiteSpace(txtTransferredRoom.Text)
                            ? (object)DBNull.Value
                            : NormalizeRoom(txtTransferredRoom.Text));

                    cmd.Parameters.AddWithValue(
                        "@DateOfTransfer",
                        dtpDateOfTransfer.Checked
                            ? (object)dtpDateOfTransfer.Value.Date
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue(
                        "@AdmissionID", admissionID);

                    con.Open();

                    int affected = cmd.ExecuteNonQuery();

                    if (affected == 0)
                    {
                        MessageBox.Show("No admission record was updated.");
                        return;
                    }
                }

                MessageBox.Show("Admission successfully updated.");

                LoadAdmissionRecords();
                LoadRoomChoices();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating admission: " + ex.Message);
            }
        }

        // =====================================================
        // DELETE ADMISSION
        // =====================================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int admissionID;

            if (!int.TryParse(txtAdmissionID.Text, out admissionID))
            {
                MessageBox.Show("Please select an admission record.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this admission?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM Services_Charges WHERE AdmissionID = @ID",
                                con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ID", admissionID);
                                cmd.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM Admission_Records WHERE AdmissionID = @ID",
                                con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ID", admissionID);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Admission successfully deleted.");

                ClearFields();
                LoadAdmissionRecords();
                LoadRoomChoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting admission: " + ex.Message);
            }
        }
        private void InsertOperationCharge(
    SqlConnection con,
    SqlTransaction transaction,
    int admissionID,
    int patientID,
    string doctorName,
    string operationName)
        {
            decimal operationFee = GetDoctorOperationFee(doctorName);

            if (operationFee <= 0)
                return;

            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Services_Charges
          (
              AdmissionID,
              PatientID,
              ServiceName,
              Quantity,
              UnitPrice,
              TotalAmount
          )
          VALUES
          (
              @AdmissionID,
              @PatientID,
              @ServiceName,
              1,
              @UnitPrice,
              @TotalAmount
          )",
                con,
                transaction))
            {
                cmd.Parameters.Add("@AdmissionID", SqlDbType.Int)
                    .Value = admissionID;

                cmd.Parameters.Add("@PatientID", SqlDbType.Int)
                    .Value = patientID;

                cmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar)
                    .Value = "Operation - " + operationName
                             + " - Dr. " + doctorName;

                cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal)
                    .Value = operationFee;

                cmd.Parameters["@UnitPrice"].Precision = 18;
                cmd.Parameters["@UnitPrice"].Scale = 2;

                cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal)
                    .Value = operationFee;

                cmd.Parameters["@TotalAmount"].Precision = 18;
                cmd.Parameters["@TotalAmount"].Scale = 2;

                cmd.ExecuteNonQuery();
            }
        }
        // =====================================================
        // LOAD ADMISSION RECORDS
        // =====================================================

        private void LoadAdmissionRecords()
        {
            try
            {
                DataTable table = new DataTable();

                using (SqlConnection con = GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT
                        AdmissionID,
                        PatientID,
                        AdmissionDate,
                        PatientName,
                        Room,
                        Status,
                        ReasonOfAdmission,
                        DoctorID,
                        NurseID,
                        TransferredRoom,
                        DateOfTransfer
                      FROM Admission_Records
                      ORDER BY AdmissionID DESC", con))
                {
                    adapter.Fill(table);
                }

                admissionTable = table;

                dgvAdmission.AutoGenerateColumns = true;
                dgvAdmission.DataSource = admissionTable;

                if (dgvAdmission.Columns.Contains("DateOfTransfer"))
                {
                    dgvAdmission.Columns["DateOfTransfer"].HeaderText =
                        "Date of Transfer";
                }

                dgvAdmission.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading admission records: " + ex.Message);
            }
        }


        // =====================================================
        // SEARCH PATIENT BY NAME
        // =====================================================

        private void btnRoomSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtRoomSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter the patient's name.");
                LoadAdmissionRecords();
                return;
            }

            try
            {
                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT
                        AdmissionID,
                        PatientID,
                        AdmissionDate,
                        PatientName,
                        Room,
                        Status,
                        ReasonOfAdmission,
                        DoctorID,
                        NurseID,
                        TransferredRoom,
                        DateOfTransfer
                      FROM Admission_Records
                      WHERE PatientName LIKE @Search
                      ORDER BY AdmissionID DESC", con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Search", "%" + searchText + "%");

                    DataTable result = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(result);
                    }

                    dgvAdmission.AutoGenerateColumns = true;
                    dgvAdmission.DataSource = result;
                    dgvAdmission.Refresh();

                    if (result.Rows.Count == 0)
                    {
                        MessageBox.Show("No patient found with that name.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Patient search failed: " + ex.Message);
            }
        }

        // =====================================================
        // DATAGRIDVIEW CELL CLICK
        // =====================================================

        private void dgvAdmission_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAdmission.Rows[e.RowIndex];

            if (row.IsNewRow)
                return;

            txtAdmissionID.Text =
                Convert.ToString(row.Cells["AdmissionID"].Value);

            txtPatientID.Text =
                Convert.ToString(row.Cells["PatientID"].Value);

            cmbPatientName.Text =
                Convert.ToString(row.Cells["PatientName"].Value);

            if (row.Cells["AdmissionDate"].Value != DBNull.Value)
            {
                dtpAdmissionDate.Value =
                    Convert.ToDateTime(row.Cells["AdmissionDate"].Value);
            }

            txtReasonOfAdmission.Text =
                row.Cells["ReasonOfAdmission"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(
                        row.Cells["ReasonOfAdmission"].Value);

            int doctorID = row.Cells["DoctorID"].Value == DBNull.Value
                ? 0
                : Convert.ToInt32(row.Cells["DoctorID"].Value);

            int nurseID = row.Cells["NurseID"].Value == DBNull.Value
                ? 0
                : Convert.ToInt32(row.Cells["NurseID"].Value);

            cmbDoctor.Text = GetDoctorName(doctorID);
            cmbNurse.Text = GetNurseName(nurseID);

            txtTransferredRoom.Text =
                row.Cells["TransferredRoom"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(
                        row.Cells["TransferredRoom"].Value);

            if (row.Cells["DateOfTransfer"].Value == DBNull.Value)
            {
                dtpDateOfTransfer.Checked = false;
                dtpDateOfTransfer.Value = DateTime.Today;
            }
            else
            {
                dtpDateOfTransfer.Checked = true;

                dtpDateOfTransfer.Value =
                    Convert.ToDateTime(
                        row.Cells["DateOfTransfer"].Value);
            }

            ClearRoomSelections();

            string selectedRoom =
                Convert.ToString(row.Cells["Room"].Value);

            if (selectedRoom.StartsWith(
                "Room ", StringComparison.OrdinalIgnoreCase))
            {
                cmbRoom.Text = selectedRoom;
            }
            else if (selectedRoom.StartsWith(
                "Ward ", StringComparison.OrdinalIgnoreCase))
            {
                cmbWard.Text = selectedRoom;
            }
            else if (selectedRoom.StartsWith(
                "ICU ", StringComparison.OrdinalIgnoreCase))
            {
                cmbICU.Text = selectedRoom;
            }
        }

        // =====================================================
        // REFRESH
        // =====================================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearFields();

            LoadMedicines();
            LoadPatients();
            LoadDoctors();
            LoadNurses();
            LoadServices();

            LoadAdmissionRecords();
            LoadRoomChoices();
        }

        // =====================================================
        // CLEAR FIELDS
        // =====================================================

        private void ClearFields()
        {
            txtAdmissionID.Clear();
            txtPatientID.Clear();
            txtReasonOfAdmission.Clear();
            txtRoomSearch.Clear();
            txtTransferredRoom.Clear();
            txtMedQuantity.Clear();

            cmbPatientName.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            cmbNurse.SelectedIndex = -1;
            cmbServices.SelectedIndex = -1;
            cmbMedicine.SelectedIndex = -1;

            cmbPatientName.Text = "";
            cmbDoctor.Text = "";
            cmbNurse.Text = "";
            cmbServices.Text = "";
            cmbMedicine.Text = "";

            ClearRoomSelections();

            dtpAdmissionDate.Value = DateTime.Today;

            dtpDateOfTransfer.Checked = false;
            dtpDateOfTransfer.Value = DateTime.Today;
        }
    }
}
