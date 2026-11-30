
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Patient_Services_Charges : Form
    {
        private decimal selectedServicePrice = 0;
        private decimal selectedMedicinePrice = 0;
        private bool loading = false;

        public Patient_Services_Charges()
        {
            InitializeComponent();

            txtPatientName.ReadOnly = true;
            txtTotalAmount.ReadOnly = true;

            cmbAdmissionID.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAddService.Click += btnAddService_Click;
            btnAddMedication.Click += btnAddMedication_Click;
            btnClear.Click += btnClear_Click;

            cmbAdmissionID.SelectedIndexChanged += cmbAdmissionID_SelectedIndexChanged;
            cmbService.SelectedIndexChanged += cmbService_SelectedIndexChanged;
            cmbMedicine.SelectedIndexChanged += cmbMedicine_SelectedIndexChanged;
            txtQuantity.TextChanged += txtQuantity_TextChanged;

            this.Load += Patient_Services_Charges_Load;
        }

        private void Patient_Services_Charges_Load(object sender, EventArgs e)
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
                loading = true;

                DataTable dt = Db.GetTable(@"
                    SELECT
                        a.AdmissionID,
                        a.PatientID,
                        p.PatientName,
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

                txtPatientName.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load active admissions.", ex);
            }
            finally
            {
                loading = false;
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

                selectedServicePrice = 0;
                txtTotalAmount.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load service catalog.", ex);
            }
        }

        private void LoadMedicineCatalog()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT MedicineID, MedicineName, UnitPrice, Stock
                    FROM Medicine_Catalog
                    WHERE Stock > 0
                    ORDER BY MedicineName");

                cmbMedicine.DataSource = null;
                cmbMedicine.DisplayMember = "MedicineName";
                cmbMedicine.ValueMember = "MedicineID";
                cmbMedicine.DataSource = dt;
                cmbMedicine.SelectedIndex = -1;

                selectedMedicinePrice = 0;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load medicine catalog.", ex);
            }
        }

        private void cmbAdmissionID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            DataRowView row = cmbAdmissionID.SelectedItem as DataRowView;

            if (row == null)
            {
                txtPatientName.Clear();
                return;
            }

            txtPatientName.Text = Convert.ToString(row["PatientName"]);

            LoadServices();
            LoadMedications();
        }

        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedServicePrice = 0;

            DataRowView row = cmbService.SelectedItem as DataRowView;

            if (row != null)
                selectedServicePrice = Convert.ToDecimal(row["UnitPrice"]);

            CalculateServiceTotal();
        }

        private void cmbMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedMedicinePrice = 0;

            DataRowView row = cmbMedicine.SelectedItem as DataRowView;

            if (row != null)
                selectedMedicinePrice = Convert.ToDecimal(row["UnitPrice"]);
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateServiceTotal();
        }

        private void CalculateServiceTotal()
        {
            int quantity;

            if (selectedServicePrice <= 0 ||
                !int.TryParse(txtQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                txtTotalAmount.Text = "";
                return;
            }

            txtTotalAmount.Text =
                (selectedServicePrice * quantity).ToString("N2");
        }

        private bool GetSelectedAdmission(out int admissionID)
        {
            admissionID = 0;

            if (!int.TryParse(Convert.ToString(cmbAdmissionID.SelectedValue), out admissionID))
            {
                UiHelper.Warn("Please select an active admission first.");
                return false;
            }

            return true;
        }

        private void LoadServices()
        {
            try
            {
                string sql = @"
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
                    ORDER BY s.ServiceID DESC";

                DataTable dt = Db.GetTable(sql);
                UiHelper.BindGrid(dgvServices, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load service records.", ex);
            }
        }

        private void LoadMedications()
        {
            try
            {
                string sql = @"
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
                    ORDER BY m.MedicationID DESC";

                DataTable dt = Db.GetTable(sql);
                UiHelper.BindGrid(dgvMedications, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to load medication records.", ex);
            }
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            int admissionID;
            int quantity;

            if (!GetSelectedAdmission(out admissionID))
                return;

            if (cmbService.SelectedIndex < 0)
            {
                UiHelper.Warn("Please select a service.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                UiHelper.Warn("Please enter a quantity greater than zero.");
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
                        @admissionID,
                        ServiceName,
                        @quantity,
                        UnitPrice
                    FROM Service_Catalog
                    WHERE ServiceName = @serviceName",
                    Db.P("@admissionID", admissionID),
                    Db.P("@quantity", quantity),
                    Db.P("@serviceName", Convert.ToString(cmbService.SelectedValue))
                );

                if (rows == 0)
                {
                    UiHelper.Warn("The selected service was not found in the service catalog.");
                    return;
                }

                UiHelper.Info("Service charge added successfully.", "Success");

                LoadServices();

                txtQuantity.Clear();
                txtTotalAmount.Clear();
                cmbService.SelectedIndex = -1;
                selectedServicePrice = 0;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to add service charge.", ex);
            }
        }

        private void btnAddMedication_Click(object sender, EventArgs e)
        {
            int admissionID;
            int medicineID;
            int quantity;

            if (!GetSelectedAdmission(out admissionID))
                return;

            if (!int.TryParse(Convert.ToString(cmbMedicine.SelectedValue), out medicineID))
            {
                UiHelper.Warn("Please select a medicine.");
                return;
            }

            if (!int.TryParse(txtMedQuantity.Text, out quantity) || quantity <= 0)
            {
                UiHelper.Warn("Please enter a valid medicine quantity.");
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            decimal unitPrice;
                            string medicineName;
                            int availableStock;

                            using (SqlCommand getMedicine = new SqlCommand(@"
                                SELECT MedicineName, UnitPrice, Stock
                                FROM Medicine_Catalog WITH (UPDLOCK, ROWLOCK)
                                WHERE MedicineID = @id",
                                con, transaction))
                            {
                                getMedicine.Parameters.Add("@id", SqlDbType.Int).Value = medicineID;

                                using (SqlDataReader reader = getMedicine.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new Exception("Medicine was not found.");

                                    medicineName = Convert.ToString(reader["MedicineName"]);
                                    unitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                                    availableStock = Convert.ToInt32(reader["Stock"]);
                                }
                            }

                            if (availableStock < quantity)
                                throw new Exception("Not enough stock. Available stock: " + availableStock);

                            using (SqlCommand updateStock = new SqlCommand(@"
                                UPDATE Medicine_Catalog
                                SET Stock = Stock - @quantity
                                WHERE MedicineID = @id
                                  AND Stock >= @quantity",
                                con, transaction))
                            {
                                updateStock.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                                updateStock.Parameters.Add("@id", SqlDbType.Int).Value = medicineID;

                                if (updateStock.ExecuteNonQuery() == 0)
                                    throw new Exception("Unable to update medicine stock.");
                            }

                            using (SqlCommand insertMedicine = new SqlCommand(@"
                                INSERT INTO Medication_Records
                                (
                                    AdmissionID,
                                    MedicineID,
                                    MedicineName,
                                    Quantity,
                                    UnitPrice
                                )
                                VALUES
                                (
                                    @admissionID,
                                    @medicineID,
                                    @medicineName,
                                    @quantity,
                                    @unitPrice
                                )",
                                con, transaction))
                            {
                                insertMedicine.Parameters.Add("@admissionID", SqlDbType.Int).Value = admissionID;
                                insertMedicine.Parameters.Add("@medicineID", SqlDbType.Int).Value = medicineID;
                                insertMedicine.Parameters.Add("@medicineName", SqlDbType.VarChar, 150).Value = medicineName;
                                insertMedicine.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;

                                SqlParameter price = insertMedicine.Parameters.Add("@unitPrice", SqlDbType.Decimal);
                                price.Precision = 10;
                                price.Scale = 2;
                                price.Value = unitPrice;

                                insertMedicine.ExecuteNonQuery();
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

                UiHelper.Info("Medication added and medicine stock updated.", "Success");

                LoadMedicineCatalog();
                LoadMedications();
                txtMedQuantity.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Unable to add medication.", ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbService.SelectedIndex = -1;
            cmbMedicine.SelectedIndex = -1;
            txtQuantity.Clear();
            txtMedQuantity.Clear();
            txtTotalAmount.Clear();

            selectedServicePrice = 0;
            selectedMedicinePrice = 0;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
