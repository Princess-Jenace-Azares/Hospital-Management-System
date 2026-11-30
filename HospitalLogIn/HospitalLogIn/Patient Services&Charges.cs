
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Patient_Services_Charges : Form
    {
        private decimal selectedUnitPrice = 0m;
        private int selectedAdmissionID = 0;

        public Patient_Services_Charges()
        {
            InitializeComponent();

            btnAddService.Click += btnAddService_Click;
            btnClear.Click += btnClear_Click;
            btnSearchPatient.Click += btnSearchPatient_Click;

            cmbPatientName.Enabled = true;
            cmbPatientName.DropDownStyle = ComboBoxStyle.DropDown;
            cmbPatientName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbPatientName.AutoCompleteSource = AutoCompleteSource.ListItems;

            cmbService.SelectedIndexChanged +=
                cmbService_SelectedIndexChanged;

            cmbAdmissionID.SelectedIndexChanged +=
                cmbAdmissionID_SelectedIndexChanged;

            txtQuantity.TextChanged += txtQuantity_TextChanged;

            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.Enabled = false;

            this.Shown += Patient_Services_Charges_Shown;
        }

        // FORM LOAD
        private void Patient_Services_Charges_Shown(
            object sender, EventArgs e)
        {
            LoadActiveAdmissions();
            LoadServices();
        }

        // LOAD ACTIVE ADMISSIONS
        private void LoadActiveAdmissions()
        {
            try
            {
                using (SqlConnection con =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            a.AdmissionID,
                            a.PatientID,
                            p.PatientName,
                            CAST(a.AdmissionID AS VARCHAR(20))
                            + ' - ' + p.PatientName AS AdmissionInfo
                        FROM Admission_Records a
                        INNER JOIN Patient_Records p
                            ON a.PatientID = p.PatientID
                        WHERE a.Status IN ('Active', 'Admitted')
                        ORDER BY a.AdmissionID DESC";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbAdmissionID.DataSource = dt;
                    cmbAdmissionID.DisplayMember = "AdmissionInfo";
                    cmbAdmissionID.ValueMember = "AdmissionID";
                    cmbAdmissionID.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load active admissions.\n" + ex.Message,
                    "Database Error");
            }
        }

        // WHEN AN ADMISSION IS SELECTED
        private void cmbAdmissionID_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbAdmissionID.SelectedIndex >= 0)
            {
                DataRowView row =
                    cmbAdmissionID.SelectedItem as DataRowView;

                if (row != null)
                {
                    selectedAdmissionID =
                        Convert.ToInt32(row["AdmissionID"]);

                    txtPatientID.Text =
                        row["PatientID"].ToString();

                    string patientName =
                        row["PatientName"].ToString();

                    // Automatically display patient name
                    cmbPatientName.Text = patientName;

                    LoadAdmissionServices(selectedAdmissionID);
                }
            }
            else
            {
                selectedAdmissionID = 0;
                txtPatientID.Clear();
                cmbService.Items.Clear();
                cmbService.Text = "";
                txtQuantity.Clear();
                txtTotalAmount.Clear();
                selectedUnitPrice = 0m;
            }
        }

        // AUTO-LOAD SERVICES FROM ADMISSION
        private void LoadAdmissionServices(int admissionID)
        {
            cmbService.Items.Clear();
            cmbService.Text = "";
            txtQuantity.Clear();
            txtTotalAmount.Clear();
            selectedUnitPrice = 0m;

            try
            {
                using (SqlConnection con =
                    DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 1
                        ServiceName,
                        Quantity,
                        UnitPrice,
                        TotalAmount
                      FROM Services_Charges
                      WHERE AdmissionID = @AdmissionID
                      ORDER BY ServiceID DESC", con))
                {
                    cmd.Parameters.Add("@AdmissionID",
                        SqlDbType.Int).Value = admissionID;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string serviceName =
                                Convert.ToString(reader["ServiceName"]);

                            cmbService.Items.Add(serviceName);
                            cmbService.SelectedIndex = 0;

                            int quantity =
                                Convert.ToInt32(reader["Quantity"]);

                            selectedUnitPrice =
                                Convert.ToDecimal(reader["UnitPrice"]);

                            decimal total =
                                Convert.ToDecimal(reader["TotalAmount"]);

                            txtQuantity.Text = quantity.ToString();
                            txtTotalAmount.Text = total.ToString("0.00");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load admission service.\n" + ex.Message,
                    "Database Error");
            }
        }

        // SEARCH PATIENT BY NAME
        private void btnSearchPatient_Click(
            object sender, EventArgs e)
        {
            string searchName = cmbPatientName.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchName))
            {
                MessageBox.Show(
                    "Please enter a patient name to search.");

                // Keep cmbPatientName blank after searching
                cmbPatientName.Text = "";
                cmbPatientName.SelectedIndex = -1;
                return;
            }

            try
            {
                using (SqlConnection con =
                    DatabaseConnection.GetConnection())
                {
                    // Find the latest active admission
                    string admissionQuery = @"
                        SELECT TOP 1
                            a.AdmissionID,
                            a.PatientID,
                            p.PatientName,
                            CAST(a.AdmissionID AS VARCHAR(20))
                                + ' - ' + p.PatientName AS AdmissionInfo
                        FROM Admission_Records a
                        INNER JOIN Patient_Records p
                            ON a.PatientID = p.PatientID
                        WHERE a.Status IN ('Active', 'Admitted')
                          AND p.PatientName LIKE @Search
                        ORDER BY a.AdmissionID DESC";

                    DataTable selectedAdmission = new DataTable();

                    using (SqlCommand admissionCmd =
                        new SqlCommand(admissionQuery, con))
                    {
                        admissionCmd.Parameters.AddWithValue(
                            "@Search", "%" + searchName + "%");

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(admissionCmd))
                        {
                            adapter.Fill(selectedAdmission);
                        }
                    }

                    if (selectedAdmission.Rows.Count == 0)
                    {
                        selectedAdmissionID = 0;
                        txtPatientID.Clear();

                        MessageBox.Show(
                            "No active or admitted patient found.",
                            "Patient Not Found");

                        return;
                    }

                    DataRow patientRow =
                        selectedAdmission.Rows[0];

                    selectedAdmissionID =
                        Convert.ToInt32(patientRow["AdmissionID"]);

                    int patientID =
                        Convert.ToInt32(patientRow["PatientID"]);

                    string foundPatientName =
                        patientRow["PatientName"].ToString();

                    // Put the searched patient at the top
                    cmbPatientName.Items.Remove(foundPatientName);
                    cmbPatientName.Items.Insert(0, foundPatientName);
                    cmbPatientName.SelectedIndex = 0;

                    // Automatically fill patient ID
                    txtPatientID.Text = patientID.ToString();

                    // Automatically select the admission
                    DataTable admissions = new DataTable();

                    string allAdmissionsQuery = @"
                        SELECT
                            a.AdmissionID,
                            a.PatientID,
                            p.PatientName,
                            CAST(a.AdmissionID AS VARCHAR(20))
                                + ' - ' + p.PatientName AS AdmissionInfo
                        FROM Admission_Records a
                        INNER JOIN Patient_Records p
                            ON a.PatientID = p.PatientID
                        WHERE a.Status IN ('Active', 'Admitted')
                        ORDER BY a.AdmissionID DESC";

                    using (SqlCommand cmd =
                        new SqlCommand(allAdmissionsQuery, con))
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(admissions);
                    }

                    cmbAdmissionID.DataSource = admissions;
                    cmbAdmissionID.DisplayMember = "AdmissionInfo";
                    cmbAdmissionID.ValueMember = "AdmissionID";

                    // Select the searched patient's admission
                    cmbAdmissionID.SelectedValue = selectedAdmissionID;

                    // Load the patient's services
                    LoadAdmissionServices(selectedAdmissionID);

                    // Display service records for this patient
                    string servicesQuery = @"
                        SELECT
                            S.ServiceID,
                            S.AdmissionID,
                            S.PatientID,
                            P.PatientName,
                            S.ServiceName,
                            S.Quantity,
                            S.UnitPrice,
                            S.TotalAmount,
                            S.ServiceDate
                        FROM Services_Charges S
                        INNER JOIN Patient_Records P
                            ON S.PatientID = P.PatientID
                        WHERE S.PatientID = @PatientID
                        ORDER BY S.ServiceID DESC";

                    using (SqlCommand servicesCmd =
                        new SqlCommand(servicesQuery, con))
                    {
                        servicesCmd.Parameters.Add("@PatientID",
                            SqlDbType.Int).Value = patientID;

                        DataTable services = new DataTable();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(servicesCmd))
                        {
                            adapter.Fill(services);
                        }

                        dgvServices.AutoGenerateColumns = true;
                        dgvServices.DataSource = services;
                        dgvServices.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;
                        dgvServices.ReadOnly = true;
                        dgvServices.AllowUserToAddRows = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Patient search failed.\n" + ex.Message,
                    "Database Error");
            }
        }

        // LOAD SERVICE RECORDS
        private void LoadServices()
        {
            try
            {
                using (SqlConnection con =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            S.ServiceID,
                            S.AdmissionID,
                            S.PatientID,
                            P.PatientName,
                            S.ServiceName,
                            S.Quantity,
                            S.UnitPrice,
                            S.TotalAmount,
                            S.ServiceDate
                        FROM Services_Charges S
                        INNER JOIN Patient_Records P
                            ON S.PatientID = P.PatientID
                        ORDER BY S.ServiceID DESC";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvServices.DataSource = null;
                    dgvServices.AutoGenerateColumns = true;
                    dgvServices.DataSource = dt;
                    dgvServices.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                    dgvServices.ReadOnly = true;
                    dgvServices.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load service records.\n" + ex.Message,
                    "Database Error");
            }
        }

        // SERVICE IS AUTO-LOADED
        private void cmbService_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            // Service is loaded automatically from the admission.
        }

        // QUANTITY CHANGED
        private void txtQuantity_TextChanged(
            object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // CALCULATE TOTAL AMOUNT
        private void CalculateTotal()
        {
            if (selectedUnitPrice > 0 &&
                int.TryParse(txtQuantity.Text, out int quantity) &&
                quantity > 0)
            {
                decimal total = selectedUnitPrice * quantity;
                txtTotalAmount.Text = total.ToString("0.00");
            }
            else
            {
                txtTotalAmount.Clear();
            }
        }

        // ADD SERVICE
        private void btnAddService_Click(
            object sender, EventArgs e)
        {
            MessageBox.Show(
                "The selected service was automatically saved during admission.\n" +
                "It is already included in the patient's service charges, " +
                "so it will not be added again.",
                "Service Already Added");

            return;
        }

        // CLEAR BUTTON
        private void btnClear_Click(
            object sender, EventArgs e)
        {
            ClearFields();
        }

        // CLEAR ALL FIELDS
        private void ClearFields()
        {
            selectedAdmissionID = 0;

            cmbAdmissionID.SelectedIndex = -1;

            txtPatientID.Clear();
            cmbPatientName.Text = "";
            cmbService.Items.Clear();
            cmbService.Text = "";
            txtQuantity.Clear();
            txtTotalAmount.Clear();

            selectedUnitPrice = 0m;
        }

        private void Patient_Services_Charges_Load(
            object sender, EventArgs e)
        {
        }

        private void panel1_Paint(
            object sender, PaintEventArgs e)
        {
        }
    }
}
