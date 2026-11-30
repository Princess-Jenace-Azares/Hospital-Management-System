using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Patient_Services_Charges : Form
    {
        private decimal selectedUnitPrice = 0;
        private decimal selectedMedicinePrice = 0;
        private int selectedMedicineStock = 0;

        public Patient_Services_Charges()
        {
            InitializeComponent();

            txtPatientName.ReadOnly = true;
            txtTotalAmount.ReadOnly = true;

            cmbAdmissionID.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbService.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbMedicine.DropDownStyle =
                ComboBoxStyle.DropDownList;

            btnAddService.Click += btnAddService_Click;
            btnAddMedication.Click += btnAddMedication_Click;
            btnClear.Click += btnClear_Click;

            cmbService.SelectedIndexChanged +=
                cmbService_SelectedIndexChanged;

            cmbAdmissionID.SelectedIndexChanged +=
                cmbAdmissionID_SelectedIndexChanged;

            cmbMedicine.SelectedIndexChanged +=
                cmbMedicine_SelectedIndexChanged;

            txtQuantity.TextChanged +=
                txtQuantity_TextChanged;

            this.Shown += Patient_Services_Charges_Shown;
        }

        private void Patient_Services_Charges_Shown(
            object sender,
            EventArgs e)
        {
            LoadActiveAdmissions();
            LoadServiceCatalog();
            LoadMedicineCatalog();
            LoadServices();
            LoadMedications();
        }

        private void LoadActiveAdmissions()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        a.AdmissionID,
                        a.PatientID,
                        p.PatientName,
                        CAST(a.AdmissionID AS VARCHAR(20))
                            + ' - ' + p.PatientName AS AdmissionInfo
                    FROM Admission_Records a
                    INNER JOIN Patient_Records p
                        ON a.PatientID = p.PatientID
                    WHERE a.Status = 'Admitted'
                    ORDER BY a.AdmissionID DESC");

                cmbAdmissionID.DataSource = null;
                cmbAdmissionID.DisplayMember = "AdmissionInfo";
                cmbAdmissionID.ValueMember = "AdmissionID";
                cmbAdmissionID.DataSource = dt;
                cmbAdmissionID.SelectedIndex = -1;

                txtPatientName.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load active admissions.",
                    ex);
            }
        }

        private void LoadServiceCatalog()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT ServiceName, UnitPrice
                    FROM Service_Catalog
                    ORDER BY ServiceName");

                cmbService.DataSource = null;
                cmbService.DisplayMember = "ServiceName";
                cmbService.ValueMember = "ServiceName";
                cmbService.DataSource = dt;
                cmbService.SelectedIndex = -1;

                selectedUnitPrice = 0;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the service catalog.",
                    ex);
            }
        }

        private void LoadMedicineCatalog()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        MedicineID,
                        MedicineName,
                        UnitPrice,
                        Stock
                    FROM Medicine_Catalog
                    ORDER BY MedicineName");

                cmbMedicine.DataSource = null;
                cmbMedicine.DisplayMember = "MedicineName";
                cmbMedicine.ValueMember = "MedicineID";
                cmbMedicine.DataSource = dt;
                cmbMedicine.SelectedIndex = -1;

                selectedMedicinePrice = 0;
                selectedMedicineStock = 0;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the medicine catalog.",
                    ex);
            }
        }

        private void cmbAdmissionID_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            DataRowView row =
                cmbAdmissionID.SelectedItem as DataRowView;

            if (cmbAdmissionID.SelectedIndex == -1 ||
                row == null)
            {
                txtPatientName.Clear();
                return;
            }

            txtPatientName.Text =
                Convert.ToString(row["PatientName"]);
        }

        private void cmbService_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            selectedUnitPrice = 0;

            DataRowView row =
                cmbService.SelectedItem as DataRowView;

            if (row != null)
            {
                selectedUnitPrice =
                    Convert.ToDecimal(row["UnitPrice"]);
            }

            if (cmbService.SelectedIndex >= 0 &&
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                txtQuantity.Text = "1";
            }

            CalculateTotal();
        }

        private void cmbMedicine_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            selectedMedicinePrice = 0;
            selectedMedicineStock = 0;

            DataRowView row =
                cmbMedicine.SelectedItem as DataRowView;

            if (row != null)
            {
                selectedMedicinePrice =
                    Convert.ToDecimal(row["UnitPrice"]);

                selectedMedicineStock =
                    Convert.ToInt32(row["Stock"]);
            }
        }

        private void txtQuantity_TextChanged(
            object sender,
            EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            int quantity;

            if (selectedUnitPrice > 0 &&
                int.TryParse(txtQuantity.Text, out quantity) &&
                quantity > 0)
            {
                decimal total =
                    selectedUnitPrice * quantity;

                txtTotalAmount.Text =
                    total.ToString("0.00");
            }
            else
            {
                txtTotalAmount.Clear();
            }
        }

        private void LoadServices()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        s.ServiceID,
                        s.AdmissionID,
                        p.PatientName,
                        s.ServiceName,
                        s.Quantity,
                        s.UnitPrice,
                        s.TotalAmount,
                        s.ServiceDate
                    FROM Services_Charges s
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = s.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY s.ServiceID DESC");

                UiHelper.BindGrid(dgvServices, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load service records.",
                    ex);
            }
        }

        private void LoadMedications()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        m.MedicationID,
                        m.AdmissionID,
                        p.PatientName,
                        m.MedicineName,
                        m.Quantity,
                        m.UnitPrice,
                        m.TotalAmount,
                        m.DateGiven
                    FROM Medication_Records m
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = m.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY m.MedicationID DESC");

                UiHelper.BindGrid(dgvMedications, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load medication records.",
                    ex);
            }
        }

        private bool TryGetSelectedAdmission(
            out int admissionID)
        {
            admissionID = 0;

            if (!int.TryParse(
                Convert.ToString(cmbAdmissionID.SelectedValue),
                out admissionID))
            {
                UiHelper.Warn("Please select an active admission.");
                return false;
            }

            return true;
        }

        private void btnAddService_Click(
            object sender,
            EventArgs e)
        {
            int admissionID;
            int quantity;

            if (!TryGetSelectedAdmission(out admissionID))
                return;

            if (cmbService.SelectedIndex == -1 ||
                selectedUnitPrice <= 0)
            {
                UiHelper.Warn("Please select a service.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                UiHelper.Warn("Please enter a valid quantity.");
                txtQuantity.Focus();
                return;
            }

            try
            {
                int rows = Db.Execute(@"
                    INSERT INTO Services_Charges
                    (
                        AdmissionID,
                        ServiceName,
                        Quantity,
                        UnitPrice
                    )
                    SELECT
                        a.AdmissionID,
                        @service,
                        @quantity,
                        @price
                    FROM Admission_Records a
                    WHERE a.AdmissionID = @admissionID
                      AND a.Status = 'Admitted'",
                    Db.P("@service", Convert.ToString(cmbService.SelectedValue)),
                    Db.P("@quantity", quantity),
                    Db.Dec("@price", selectedUnitPrice),
                    Db.P("@admissionID", admissionID));

                if (rows == 0)
                {
                    UiHelper.Warn(
                        "The selected admission is no longer active. Refresh and select another admission.");

                    LoadActiveAdmissions();
                    return;
                }

                UiHelper.Info(
                    "Service added successfully!\n\n" +
                    "Patient: " + txtPatientName.Text +
                    "\nService: " + Convert.ToString(cmbService.SelectedValue) +
                    "\nQuantity: " + quantity +
                    "\nUnit Price: " + selectedUnitPrice.ToString("N2") +
                    "\nTotal Amount: " +
                    (selectedUnitPrice * quantity).ToString("N2"),
                    "Success");

                LoadServices();
                ClearServiceFields();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Add Service Error.", ex);
            }
        }

        private void btnAddMedication_Click(
            object sender,
            EventArgs e)
        {
            int admissionID;
            int quantity;

            if (!TryGetSelectedAdmission(out admissionID))
                return;

            if (cmbMedicine.SelectedIndex == -1)
            {
                UiHelper.Warn("Please select a medicine.");
                return;
            }

            if (!int.TryParse(txtMedQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                UiHelper.Warn("Please enter a valid medicine quantity.");
                txtMedQuantity.Focus();
                return;
            }

            if (quantity > selectedMedicineStock)
            {
                UiHelper.Warn(
                    "Not enough medicine stock. Available stock: " +
                    selectedMedicineStock);

                return;
            }

            int medicineID =
                Convert.ToInt32(cmbMedicine.SelectedValue);

            string medicineName =
                Convert.ToString(cmbMedicine.Text);

            try
            {
                using (SqlConnection con =
                    DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;

                    UPDATE Medicine_Catalog WITH (UPDLOCK, HOLDLOCK)
                    SET Stock = Stock - @quantity
                    WHERE MedicineID = @medicineID
                      AND Stock >= @quantity;

                    IF @@ROWCOUNT = 0
                        THROW 50070, 'Not enough medicine stock or medicine not found.', 1;

                    INSERT INTO Medication_Records
                    (
                        AdmissionID,
                        MedicineID,
                        MedicineName,
                        Quantity,
                        UnitPrice
                    )
                    SELECT
                        a.AdmissionID,
                        m.MedicineID,
                        m.MedicineName,
                        @quantity,
                        m.UnitPrice
                    FROM Admission_Records a
                    CROSS JOIN Medicine_Catalog m
                    WHERE a.AdmissionID = @admissionID
                      AND a.Status = 'Admitted'
                      AND m.MedicineID = @medicineID;

                    IF @@ROWCOUNT = 0
                        THROW 50071, 'Admission is no longer active.', 1;

                    COMMIT TRANSACTION;", con))
                {
                    cmd.Parameters.Add("@quantity", SqlDbType.Int).Value =
                        quantity;

                    cmd.Parameters.Add("@medicineID", SqlDbType.Int).Value =
                        medicineID;

                    cmd.Parameters.Add("@admissionID", SqlDbType.Int).Value =
                        admissionID;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                UiHelper.Info(
                    "Medication recorded successfully!\n\n" +
                    "Patient: " + txtPatientName.Text +
                    "\nMedicine: " + medicineName +
                    "\nQuantity: " + quantity +
                    "\nUnit Price: " + selectedMedicinePrice.ToString("N2") +
                    "\nTotal: " +
                    (selectedMedicinePrice * quantity).ToString("N2"),
                    "Success");

                LoadMedications();
                LoadMedicineCatalog();

                txtMedQuantity.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to record medication.",
                    ex);
            }
        }

        private void btnClear_Click(
            object sender,
            EventArgs e)
        {
            ClearServiceFields();
            txtMedQuantity.Clear();
            cmbMedicine.SelectedIndex = -1;
        }

        private void ClearServiceFields()
        {
            cmbAdmissionID.SelectedIndex = -1;
            cmbService.SelectedIndex = -1;

            txtPatientName.Clear();
            txtQuantity.Clear();
            txtTotalAmount.Clear();

            selectedUnitPrice = 0;
        }

        private void Patient_Services_Charges_Load(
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