
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Payment_Form : Form
    {
        private bool isLoadingBills = false;
        private bool isLoadingDiscount = false;

        private int selectedPatientID = 0;
        private decimal originalTotalBill = 0m;
        private decimal currentAmountPaid = 0m;
        private decimal currentBalance = 0m;

        private const decimal DISCOUNT_PERCENT = 20m;

        public Payment_Form()
        {
            InitializeComponent();

            // Keep patient and bill fields blank when opening.
            txtPatientName.ReadOnly = false;
            txtPatientName.Cursor = Cursors.IBeam;

            txtBillNo.ReadOnly = true;
            txtBillNo.Clear();

            txtPatientName.Clear();

            txtTotalBill.ReadOnly = true;
            txtAlreadyPaid.ReadOnly = true;
            txtBalance.ReadOnly = true;

            txtTotalBill.Clear();
            txtAlreadyPaid.Clear();
            txtBalance.Clear();

            // Discount options
            cmbDiscount.Items.Clear();
            cmbDiscount.Items.Add("None");
            cmbDiscount.Items.Add("PhilHealth");
            cmbDiscount.Items.Add("Senior Citizen");
            cmbDiscount.Items.Add("PWD");
            cmbDiscount.SelectedIndex = 0;

            // Button events
            btnProcessPayment.Click -= btnProcessPayment_Click;
            btnProcessPayment.Click += btnProcessPayment_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;

            btnCheckBill.Click -= btnCheckBill_Click;
            btnCheckBill.Click += btnCheckBill_Click;

            btnPatientSearch.Click -= btnPatientSearch_Click;
            btnPatientSearch.Click += btnPatientSearch_Click;

            // Discount event
            cmbDiscount.SelectedIndexChanged -= cmbDiscount_SelectedIndexChanged;
            cmbDiscount.SelectedIndexChanged += cmbDiscount_SelectedIndexChanged;

            // Grid event
            dgvPayments.CellClick -= dgvPayments_CellClick;
            dgvPayments.CellClick += dgvPayments_CellClick;

            Shown += Payment_Form_Shown;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================

        private void Payment_Form_Shown(object sender, EventArgs e)
        {
            // Do not automatically load the latest bill or patient.
            txtPatientName.Clear();
            txtBillNo.Clear();

            ClearBillInformation();
            LoadPayments();
        }

        // =========================================================
        // SEARCH PATIENT
        // Names starting with the typed letters appear first.
        // =========================================================

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtPatientName.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchName))
            {
                MessageBox.Show(
                    "Please enter a patient name to search.",
                    "Patient Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtPatientName.Focus();
                return;
            }

            try
            {
                DataTable patients = new DataTable();

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT PatientID, PatientName
                        FROM Patient_Records
                        WHERE PatientName LIKE @SearchName
                        ORDER BY
                            CASE
                                WHEN PatientName LIKE @StartsWith THEN 0
                                ELSE 1
                            END,
                            PatientName ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@SearchName",
                            SqlDbType.NVarChar,
                            255).Value = "%" + searchName + "%";

                        cmd.Parameters.Add(
                            "@StartsWith",
                            SqlDbType.NVarChar,
                            255).Value = searchName + "%";

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(patients);
                        }
                    }
                }

                if (patients.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No matching patient found.",
                        "Patient Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                ShowPatientSearchResults(patients);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching for patient.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // DISPLAY PATIENT SEARCH RESULTS
        // =========================================================

        private void ShowPatientSearchResults(DataTable patients)
        {
            using (Form searchForm = new Form())
            {
                searchForm.Text = "Search Patient";
                searchForm.StartPosition = FormStartPosition.CenterParent;
                searchForm.Size = new Size(550, 400);
                searchForm.MinimizeBox = false;
                searchForm.MaximizeBox = false;
                searchForm.FormBorderStyle = FormBorderStyle.FixedDialog;

                DataGridView grid = new DataGridView();

                grid.Dock = DockStyle.Top;
                grid.Height = 290;
                grid.DataSource = patients;
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
                grid.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                grid.RowHeadersVisible = false;

                Button btnSelect = new Button();

                btnSelect.Text = "Select Patient";
                btnSelect.Width = 120;
                btnSelect.Height = 35;
                btnSelect.Left = 390;
                btnSelect.Top = 310;
                btnSelect.Anchor =
                    AnchorStyles.Bottom | AnchorStyles.Right;

                btnSelect.Click += (s, e) =>
                {
                    if (grid.CurrentRow == null)
                    {
                        MessageBox.Show("Please select a patient.");
                        return;
                    }

                    searchForm.DialogResult = DialogResult.OK;
                    searchForm.Close();
                };

                grid.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0)
                    {
                        searchForm.DialogResult = DialogResult.OK;
                        searchForm.Close();
                    }
                };

                searchForm.Controls.Add(grid);
                searchForm.Controls.Add(btnSelect);

                if (searchForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (grid.CurrentRow != null)
                    {
                        int patientID = Convert.ToInt32(
                            grid.CurrentRow.Cells["PatientID"].Value);

                        string patientName = Convert.ToString(
                            grid.CurrentRow.Cells["PatientName"].Value);

                        LoadPatientBill(patientID, patientName);
                    }
                }
            }
        }

        // =========================================================
        // LOAD SELECTED PATIENT'S LATEST BILL
        // =========================================================

        private void LoadPatientBill(int patientID, string patientName)
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT TOP 1 BillNo
                        FROM Bill_Records
                        WHERE PatientID = @PatientID
                        ORDER BY BillNo DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PatientID", patientID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            txtPatientName.Text = patientName;
                            txtBillNo.Clear();

                            ClearBillInformation();
                            selectedPatientID = patientID;

                            MessageBox.Show(
                                "This patient has no bill record yet.",
                                "No Bill Found",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            return;
                        }

                        txtPatientName.Text = patientName;
                        txtBillNo.Text = result.ToString();

                        CheckBill();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load patient's bill.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CHECK BILL
        // =========================================================

        private void CheckBill()
        {
            string billNo = txtBillNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(billNo))
            {
                ClearBillInformation();
                return;
            }

            try
            {
                ClearBillInformation();

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            B.BillNo,
                            B.PatientID,
                            P.PatientName,
                            B.TotalAmount,
                            B.AmountPaid,
                            B.Balance
                        FROM Bill_Records B
                        INNER JOIN Patient_Records P
                            ON B.PatientID = P.PatientID
                        WHERE B.BillNo = @BillNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BillNo", billNo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Bill record not found.",
                                    "Bill Information",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                return;
                            }

                            selectedPatientID =
                                Convert.ToInt32(reader["PatientID"]);

                            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
                            {
                                txtPatientName.Text =
                                    reader["PatientName"].ToString();
                            }

                            originalTotalBill =
                                Convert.ToDecimal(reader["TotalAmount"]);

                            currentAmountPaid =
                                Convert.ToDecimal(reader["AmountPaid"]);

                            currentBalance =
                                Convert.ToDecimal(reader["Balance"]);
                        }
                    }
                }

                LoadSavedDiscount();
                DisplayBillInformation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check bill.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // LOAD SAVED DISCOUNT
        // =========================================================

        private void LoadSavedDiscount()
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT TOP 1 TotalBill, DiscountType
                        FROM Discharge_Records
                        WHERE PatientID = @PatientID
                        ORDER BY DischargeDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PatientID", selectedPatientID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            isLoadingDiscount = true;

                            if (reader.Read())
                            {
                                if (reader["TotalBill"] != DBNull.Value)
                                {
                                    originalTotalBill =
                                        Convert.ToDecimal(reader["TotalBill"]);
                                }

                                string discountType =
                                    reader["DiscountType"] == DBNull.Value
                                    ? "None"
                                    : reader["DiscountType"].ToString();

                                if (cmbDiscount.Items.Contains(discountType))
                                {
                                    cmbDiscount.SelectedItem = discountType;
                                }
                                else
                                {
                                    cmbDiscount.SelectedIndex = 0;
                                }
                            }
                            else
                            {
                                cmbDiscount.SelectedIndex = 0;
                            }

                            isLoadingDiscount = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isLoadingDiscount = false;

                MessageBox.Show(
                    "Unable to load saved discount.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // DISPLAY BILL INFORMATION
        // =========================================================

        private void DisplayBillInformation()
        {
            decimal discountAmount = CalculateDiscountAmount();
            decimal discountedTotal = originalTotalBill - discountAmount;

            currentBalance = discountedTotal - currentAmountPaid;

            if (currentBalance < 0)
                currentBalance = 0;

            txtTotalBill.Text = discountedTotal.ToString("N2");
            txtAlreadyPaid.Text = currentAmountPaid.ToString("N2");
            txtBalance.Text = currentBalance.ToString("N2");
        }

        // =========================================================
        // DISCOUNT CALCULATION
        // =========================================================

        private decimal CalculateDiscountAmount()
        {
            string discountType = cmbDiscount.Text;

            if (discountType == "None" ||
                string.IsNullOrWhiteSpace(discountType))
            {
                return 0m;
            }

            decimal unpaidAmount =
                originalTotalBill - currentAmountPaid;

            if (unpaidAmount <= 0)
                return 0m;

            return unpaidAmount * (DISCOUNT_PERCENT / 100m);
        }

        private void cmbDiscount_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (isLoadingDiscount ||
                selectedPatientID <= 0 ||
                string.IsNullOrWhiteSpace(txtBillNo.Text))
            {
                return;
            }

            ApplyDiscount();
        }

        // =========================================================
        // APPLY DISCOUNT
        // =========================================================

        private void ApplyDiscount()
        {
            try
            {
                decimal discountAmount = CalculateDiscountAmount();

                decimal discountedTotal =
                    originalTotalBill - discountAmount;

                decimal newBalance =
                    discountedTotal - currentAmountPaid;

                if (newBalance < 0)
                    newBalance = 0;

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string billQuery = @"
                                UPDATE Bill_Records
                                SET TotalAmount = @TotalAmount,
                                    Balance = @Balance,
                                    BillStatus = @BillStatus
                                WHERE BillNo = @BillNo";

                            using (SqlCommand cmd = new SqlCommand(
                                billQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@TotalAmount", discountedTotal);

                                cmd.Parameters.AddWithValue(
                                    "@Balance", newBalance);

                                cmd.Parameters.AddWithValue(
                                    "@BillStatus",
                                    GetBillStatus(newBalance, discountedTotal));

                                cmd.Parameters.AddWithValue(
                                    "@BillNo", txtBillNo.Text.Trim());

                                cmd.ExecuteNonQuery();
                            }

                            string dischargeQuery = @"
                                UPDATE Discharge_Records
                                SET DiscountAmount = @DiscountAmount,
                                    DiscountType = @DiscountType,
                                    FinalBill = @FinalBill
                                WHERE DischargeID =
                                (
                                    SELECT TOP 1 DischargeID
                                    FROM Discharge_Records
                                    WHERE PatientID = @PatientID
                                    ORDER BY DischargeDate DESC
                                )";

                            using (SqlCommand cmd = new SqlCommand(
                                dischargeQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@DiscountAmount", discountAmount);

                                cmd.Parameters.AddWithValue(
                                    "@DiscountType", cmbDiscount.Text);

                                cmd.Parameters.AddWithValue(
                                    "@FinalBill", discountedTotal);

                                cmd.Parameters.AddWithValue(
                                    "@PatientID", selectedPatientID);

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

                currentBalance = newBalance;
                DisplayBillInformation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to apply discount.\n" + ex.Message,
                    "Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CHECK BILL BUTTON
        // =========================================================

        private void btnCheckBill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBillNo.Text))
            {
                MessageBox.Show(
                    "Please search and select a patient with a bill.");
                return;
            }

            CheckBill();

            decimal discountAmount = CalculateDiscountAmount();

            MessageBox.Show(
                "BILL INFORMATION\n\n" +
                "Patient: " + txtPatientName.Text + "\n" +
                "Bill No: " + txtBillNo.Text + "\n" +
                "Original Bill: " + originalTotalBill.ToString("N2") + "\n" +
                "Discount Type: " + cmbDiscount.Text + "\n" +
                "Discount Amount: " + discountAmount.ToString("N2") + "\n" +
                "Discounted Total: " + txtTotalBill.Text + "\n" +
                "Already Paid: " + txtAlreadyPaid.Text + "\n" +
                "Remaining Balance: " + txtBalance.Text,
                "Bill Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================================================
        // PROCESS PAYMENT
        // =========================================================

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBillNo.Text) ||
                selectedPatientID <= 0)
            {
                MessageBox.Show(
                    "Please search and select a patient with a bill first.");
                return;
            }

            if (!decimal.TryParse(
                txtAmountPaid.Text.Trim(), out decimal amountPaid) ||
                amountPaid <= 0)
            {
                MessageBox.Show("Please enter a valid payment amount.");
                txtAmountPaid.Focus();
                return;
            }

            if (!decimal.TryParse(txtBalance.Text, out decimal balance))
            {
                MessageBox.Show("Invalid bill balance.");
                return;
            }

            if (balance <= 0)
            {
                MessageBox.Show("This bill has already been fully paid.");
                return;
            }

            if (amountPaid > balance)
            {
                MessageBox.Show(
                    "Payment cannot be greater than the remaining balance.");
                return;
            }

            try
            {
                int newPaymentID = 0;

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string paymentQuery = @"
                                INSERT INTO Payment_Records
                                    (BillNo, AmountPaid, PaymentStatus)
                                VALUES
                                    (@BillNo, @AmountPaid, @PaymentStatus);

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(
                                paymentQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@BillNo", txtBillNo.Text.Trim());

                                cmd.Parameters.AddWithValue(
                                    "@AmountPaid", amountPaid);

                                cmd.Parameters.AddWithValue(
                                    "@PaymentStatus", "Paid");

                                newPaymentID =
                                    Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            decimal newAmountPaid =
                                currentAmountPaid + amountPaid;

                            decimal newBalance = balance - amountPaid;

                            if (newBalance < 0)
                                newBalance = 0;

                            decimal discountedTotal =
                                balance + currentAmountPaid;

                            string updateBillQuery = @"
                                UPDATE Bill_Records
                                SET AmountPaid = @AmountPaid,
                                    Balance = @Balance,
                                    BillStatus = @BillStatus
                                WHERE BillNo = @BillNo";

                            using (SqlCommand cmd = new SqlCommand(
                                updateBillQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@AmountPaid", newAmountPaid);

                                cmd.Parameters.AddWithValue(
                                    "@Balance", newBalance);

                                cmd.Parameters.AddWithValue(
                                    "@BillStatus",
                                    GetBillStatus(newBalance, discountedTotal));

                                cmd.Parameters.AddWithValue(
                                    "@BillNo", txtBillNo.Text.Trim());

                                cmd.ExecuteNonQuery();
                            }

                            string dischargeQuery = @"
                                UPDATE Discharge_Records
                                SET FinalBill = @FinalBill
                                WHERE DischargeID =
                                (
                                    SELECT TOP 1 DischargeID
                                    FROM Discharge_Records
                                    WHERE PatientID = @PatientID
                                    ORDER BY DischargeDate DESC
                                )";

                            using (SqlCommand cmd = new SqlCommand(
                                dischargeQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@FinalBill", discountedTotal);

                                cmd.Parameters.AddWithValue(
                                    "@PatientID", selectedPatientID);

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

                MessageBox.Show(
                    "Payment successfully processed!",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtAmountPaid.Clear();

                LoadPayments();
                CheckBill();

                Receipt_Form receipt = new Receipt_Form(newPaymentID);
                receipt.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to process payment.\n" + ex.Message,
                    "Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // UPDATE BUTTON
        // =========================================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Payment records cannot be edited. Delete the incorrect payment and process it again.",
                "Update Payment",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================================================
        // DELETE PAYMENT
        // =========================================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPayments.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a payment record to delete.");
                return;
            }

            if (!dgvPayments.Columns.Contains("PaymentID") ||
                !dgvPayments.Columns.Contains("BillNo"))
            {
                MessageBox.Show(
                    "PaymentID or BillNo column was not found.");
                return;
            }

            int paymentID = Convert.ToInt32(
                dgvPayments.CurrentRow.Cells["PaymentID"].Value);

            string billNo = Convert.ToString(
                dgvPayments.CurrentRow.Cells["BillNo"].Value);

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this payment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string deleteQuery = @"
                                DELETE FROM Payment_Records
                                WHERE PaymentID = @PaymentID";

                            using (SqlCommand cmd = new SqlCommand(
                                deleteQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@PaymentID", paymentID);

                                cmd.ExecuteNonQuery();
                            }

                            string sumQuery = @"
                                SELECT ISNULL(SUM(AmountPaid), 0)
                                FROM Payment_Records
                                WHERE BillNo = @BillNo";

                            decimal totalPaid;

                            using (SqlCommand cmd = new SqlCommand(
                                sumQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillNo", billNo);

                                totalPaid =
                                    Convert.ToDecimal(cmd.ExecuteScalar());
                            }

                            decimal totalBill = 0m;

                            string totalQuery = @"
                                SELECT TotalAmount
                                FROM Bill_Records
                                WHERE BillNo = @BillNo";

                            using (SqlCommand cmd = new SqlCommand(
                                totalQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillNo", billNo);

                                object result = cmd.ExecuteScalar();

                                if (result != null && result != DBNull.Value)
                                {
                                    totalBill = Convert.ToDecimal(result);
                                }
                            }

                            decimal newBalance = totalBill - totalPaid;

                            if (newBalance < 0)
                                newBalance = 0;

                            string updateQuery = @"
                                UPDATE Bill_Records
                                SET AmountPaid = @AmountPaid,
                                    Balance = @Balance,
                                    BillStatus = @BillStatus
                                WHERE BillNo = @BillNo";

                            using (SqlCommand cmd = new SqlCommand(
                                updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@AmountPaid", totalPaid);

                                cmd.Parameters.AddWithValue(
                                    "@Balance", newBalance);

                                cmd.Parameters.AddWithValue(
                                    "@BillStatus",
                                    GetBillStatus(newBalance, totalBill));

                                cmd.Parameters.AddWithValue(
                                    "@BillNo", billNo);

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

                MessageBox.Show(
                    "Payment record successfully deleted.",
                    "Delete Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPayments();

                if (txtBillNo.Text == billNo)
                {
                    CheckBill();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete payment.\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // REFRESH
        // =========================================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Refresh only the payment records.
            // Do not automatically select a patient or bill.
            LoadPayments();

            txtPatientName.Clear();
            txtBillNo.Clear();

            ClearBillInformation();
        }

        // =========================================================
        // LOAD PAYMENT RECORDS
        // =========================================================

        private void LoadPayments()
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            PaymentID,
                            BillNo,
                            AmountPaid,
                            PaymentStatus,
                            PaymentDate
                        FROM Payment_Records
                        ORDER BY PaymentID DESC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvPayments.DataSource = table;
                        dgvPayments.ReadOnly = true;
                        dgvPayments.AllowUserToAddRows = false;
                        dgvPayments.AllowUserToDeleteRows = false;
                        dgvPayments.SelectionMode =
                            DataGridViewSelectionMode.FullRowSelect;
                        dgvPayments.MultiSelect = false;
                        dgvPayments.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load payment records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // PAYMENT GRID CLICK
        // =========================================================

        private void dgvPayments_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvPayments.Rows[e.RowIndex];

                if (row.Cells["BillNo"].Value != null)
                {
                    txtBillNo.Text =
                        row.Cells["BillNo"].Value.ToString();

                    CheckBill();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load selected payment.\n" + ex.Message,
                    "Payment Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CLEAR BILL INFORMATION
        // =========================================================

        private void ClearBillInformation()
        {
            txtTotalBill.Clear();
            txtAlreadyPaid.Clear();
            txtBalance.Clear();

            selectedPatientID = 0;
            originalTotalBill = 0m;
            currentAmountPaid = 0m;
            currentBalance = 0m;

            isLoadingDiscount = true;

            if (cmbDiscount.Items.Count > 0)
            {
                cmbDiscount.SelectedIndex = 0;
            }

            isLoadingDiscount = false;
        }

        // =========================================================
        // BILL STATUS
        // =========================================================

        private string GetBillStatus(decimal balance, decimal totalBill)
        {
            if (balance <= 0)
                return "Paid";

            if (totalBill > 0 && balance < totalBill)
                return "Partially Paid";

            return "Unpaid";
        }
    }
}
