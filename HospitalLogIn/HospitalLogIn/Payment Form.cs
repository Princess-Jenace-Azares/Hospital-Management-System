using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Payment_Form : Form
    {
        private bool loading = false;
        private bool billSelected = false;

        private decimal billTotal = 0;
        private decimal billPaid = 0;
        private decimal billStoredDiscount = 0;
        private decimal currentBalance = 0;

        private readonly Dictionary<string, decimal> discountRates =
            new Dictionary<string, decimal>();

        public Payment_Form()
        {
            InitializeComponent();

            txtPatientName.ReadOnly = true;
            txtTotalBill.ReadOnly = true;
            txtAlreadyPaid.ReadOnly = true;
            txtBalance.ReadOnly = true;
            txtDiscountAmount.ReadOnly = true;
            txtDiscountedTotal.ReadOnly = true;

            cmbBillNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.SelectedIndex = 0;
            cmbPaymentMethod.Enabled = false;

            chkAgreement.Enabled = false;
            txtAgreementName.Enabled = false;

            btnProcessPayment.Click += btnProcessPayment_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;

            cmbBillNo.SelectedIndexChanged +=
                cmbBillNo_SelectedIndexChanged;

            cmbDiscount.SelectedIndexChanged +=
                cmbDiscount_SelectedIndexChanged;

            txtAmountPaid.TextChanged +=
                txtAmountPaid_TextChanged;

            chkAgreement.CheckedChanged +=
                chkAgreement_CheckedChanged;

            dgvPayments.CellClick +=
                dgvPayments_CellClick;

            this.Shown += Payment_Form_Shown;
        }

        private void Payment_Form_Shown(
            object sender,
            EventArgs e)
        {
            LoadDiscounts();
            LoadBills();
            LoadPayments();
        }

        private void LoadDiscounts()
        {
            try
            {
                loading = true;

                DataTable dt = Db.GetTable(@"
                    SELECT DiscountType, Rate
                    FROM Discount_Types
                    ORDER BY
                        CASE WHEN DiscountType = 'None' THEN 0 ELSE 1 END,
                        DiscountType");

                discountRates.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    discountRates[
                        Convert.ToString(row["DiscountType"])] =
                        Convert.ToDecimal(row["Rate"]);
                }

                cmbDiscount.DataSource = null;
                cmbDiscount.DisplayMember = "DiscountType";
                cmbDiscount.ValueMember = "DiscountType";
                cmbDiscount.DataSource = dt;
                cmbDiscount.SelectedIndex =
                    dt.Rows.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the discount types.",
                    ex);
            }
            finally
            {
                loading = false;
            }
        }

        private void LoadBills()
        {
            try
            {
                loading = true;

                DataTable dt = Db.GetTable(@"
                    SELECT
                        b.BillNo,
                        CAST(b.BillNo AS VARCHAR(20))
                            + ' - ' + p.PatientName AS BillInfo
                    FROM Bill_Records b
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = b.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY b.BillNo DESC");

                cmbBillNo.DataSource = null;
                cmbBillNo.DisplayMember = "BillInfo";
                cmbBillNo.ValueMember = "BillNo";
                cmbBillNo.DataSource = dt;
                cmbBillNo.SelectedIndex = -1;

                ClearBillInformation();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the bill numbers.",
                    ex);
            }
            finally
            {
                loading = false;
            }
        }

        private void LoadPayments()
        {
            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        pay.PaymentID,
                        pay.BillNo,
                        p.PatientName,
                        pay.AmountPaid,
                        pay.PaymentMethod,
                        pay.PaymentDate,
                        pay.BalanceAfter,
                        pay.AgreementName
                    FROM Payment_Records pay
                    INNER JOIN Bill_Records b
                        ON b.BillNo = pay.BillNo
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = b.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    ORDER BY pay.PaymentID DESC");

                UiHelper.BindGrid(dgvPayments, dt);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load payment records.",
                    ex);
            }
        }

        private bool TryGetSelectedBill(out int billNo)
        {
            billNo = 0;

            if (cmbBillNo.SelectedIndex == -1)
                return false;

            return int.TryParse(
                Convert.ToString(cmbBillNo.SelectedValue),
                out billNo);
        }

        private void cmbBillNo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (loading)
                return;

            if (cmbBillNo.SelectedIndex == -1)
                ClearBillInformation();
            else
                LoadBillDetails();
        }

        private void LoadBillDetails()
        {
            int billNo;

            if (!TryGetSelectedBill(out billNo))
                return;

            try
            {
                DataTable dt = Db.GetTable(@"
                    SELECT
                        p.PatientName,
                        b.TotalAmount,
                        b.AmountPaid,
                        b.DiscountType,
                        b.DiscountAmount
                    FROM Bill_Records b
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = b.AdmissionID
                    INNER JOIN Patient_Records p
                        ON p.PatientID = a.PatientID
                    WHERE b.BillNo = @b",
                    Db.P("@b", billNo));

                if (dt.Rows.Count == 0)
                {
                    UiHelper.Warn("Bill number not found.");
                    ClearBillInformation();
                    return;
                }

                DataRow r = dt.Rows[0];

                billTotal =
                    Convert.ToDecimal(r["TotalAmount"]);

                billPaid =
                    Convert.ToDecimal(r["AmountPaid"]);

                billStoredDiscount =
                    Convert.ToDecimal(r["DiscountAmount"]);

                billSelected = true;

                txtPatientName.Text =
                    Convert.ToString(r["PatientName"]);

                txtTotalBill.Text =
                    billTotal.ToString("N2");

                txtAlreadyPaid.Text =
                    billPaid.ToString("N2");

                loading = true;

                UiHelper.SelectItem(
                    cmbDiscount,
                    Convert.ToString(r["DiscountType"]));

                cmbDiscount.Enabled = (billPaid == 0);

                loading = false;

                UpdateAmounts();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to retrieve the bill.",
                    ex);
            }
        }

        private void cmbDiscount_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (loading)
                return;

            UpdateAmounts();
        }

        private void UpdateAmounts()
        {
            if (!billSelected)
                return;

            decimal rate;

            if (!discountRates.TryGetValue(
                cmbDiscount.Text,
                out rate))
            {
                rate = 0;
            }

            decimal discount = billPaid > 0
                ? billStoredDiscount
                : Math.Round(
                    billTotal * rate,
                    2,
                    MidpointRounding.AwayFromZero);

            decimal net = billTotal - discount;

            currentBalance = net - billPaid;

            txtDiscountAmount.Text =
                discount.ToString("N2");

            txtDiscountedTotal.Text =
                net.ToString("N2");

            txtBalance.Text =
                currentBalance.ToString("N2");

            UpdateAgreementState();
        }

        private void txtAmountPaid_TextChanged(
            object sender,
            EventArgs e)
        {
            UpdateAgreementState();
        }

        private void chkAgreement_CheckedChanged(
            object sender,
            EventArgs e)
        {
            txtAgreementName.Enabled =
                chkAgreement.Enabled && chkAgreement.Checked;

            if (!chkAgreement.Checked)
                txtAgreementName.Clear();
        }

        private void UpdateAgreementState()
        {
            decimal amount;

            bool partial =
                billSelected &&
                decimal.TryParse(txtAmountPaid.Text, out amount) &&
                amount > 0 &&
                amount < currentBalance;

            chkAgreement.Enabled = partial;

            if (!partial)
            {
                chkAgreement.Checked = false;
                txtAgreementName.Clear();
            }

            txtAgreementName.Enabled =
                partial && chkAgreement.Checked;
        }

        private void btnProcessPayment_Click(
            object sender,
            EventArgs e)
        {
            int billNo;

            if (!TryGetSelectedBill(out billNo) ||
                !billSelected)
            {
                UiHelper.Warn("Please select a Bill No.");
                return;
            }

            decimal amount;

            if (!decimal.TryParse(
                txtAmountPaid.Text,
                out amount) ||
                amount <= 0)
            {
                UiHelper.Warn(
                    "Please enter the cash amount received.");

                txtAmountPaid.Focus();
                return;
            }

            if (Math.Round(amount, 2) != amount)
            {
                UiHelper.Warn(
                    "The cash amount can have at most 2 decimal places.");

                return;
            }

            if (currentBalance <= 0)
            {
                UiHelper.Warn(
                    "This bill is already fully paid.");

                return;
            }

            if (amount > currentBalance)
            {
                UiHelper.Warn(
                    "The cash amount exceeds the remaining balance of " +
                    UiHelper.Money(currentBalance) + ".");

                return;
            }

            string agreement = null;

            if (amount < currentBalance)
            {
                if (!chkAgreement.Checked ||
                    txtAgreementName.Text.Trim().Length == 0)
                {
                    UiHelper.Warn(
                        "This is a partial payment. Please tick the agreement box " +
                        "and enter the name of the person who agrees to pay the remaining balance.");

                    return;
                }

                agreement = txtAgreementName.Text.Trim();
            }

            DialogResult confirm = MessageBox.Show(
                "Receive CASH of " +
                UiHelper.Money(amount) +
                " for Bill No. " + billNo + "?",
                "Confirm Cash Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            int paymentID;

            try
            {
                object result = Db.GetScalar(
                    @"EXEC dbo.sp_ProcessCashPayment
                        @BillNo = @b,
                        @Amount = @a,
                        @DiscountType = @d,
                        @AgreementName = @g",
                    Db.P("@b", billNo),
                    Db.Dec("@a", amount),
                    Db.P("@d", cmbDiscount.Text),
                    Db.P("@g", agreement));

                paymentID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Payment Failed.", ex);
                return;
            }

            txtAmountPaid.Clear();

            LoadBills();

            loading = true;
            cmbBillNo.SelectedValue = billNo;
            loading = false;

            LoadBillDetails();
            LoadPayments();

            using (Receipt_Form receipt =
                new Receipt_Form(paymentID))
            {
                receipt.ShowDialog();
            }
        }

        private void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            MessageBox.Show(
                "Payment editing is disabled to protect the cash records. " +
                "If a payment was entered by mistake, delete it and enter the correct one.",
                "Payment Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            if (dgvPayments.CurrentRow == null ||
                dgvPayments.CurrentRow.Cells["PaymentID"].Value == null)
            {
                UiHelper.Warn(
                    "Please select a payment record first.");

                return;
            }

            int paymentID = Convert.ToInt32(
                dgvPayments.CurrentRow.Cells["PaymentID"].Value);

            int billNo = Convert.ToInt32(
                dgvPayments.CurrentRow.Cells["BillNo"].Value);

            DialogResult confirm = MessageBox.Show(
                "Permanently delete payment #" + paymentID +
                "?\nThe bill balance will be recalculated.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                Db.Execute(
                    "EXEC dbo.sp_DeletePayment @PaymentID = @p",
                    Db.P("@p", paymentID));

                UiHelper.Info(
                    "Payment deleted and the bill balance was updated.",
                    "Success");

                LoadBills();

                loading = true;
                cmbBillNo.SelectedValue = billNo;
                loading = false;

                LoadBillDetails();
                LoadPayments();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Delete Payment Error.",
                    ex);
            }
        }

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            LoadDiscounts();
            LoadBills();
            LoadPayments();

            txtAmountPaid.Clear();
        }

        private void dgvPayments_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            object value =
                dgvPayments.Rows[e.RowIndex]
                    .Cells["BillNo"].Value;

            if (value == null || value == DBNull.Value)
                return;

            cmbBillNo.SelectedValue =
                Convert.ToInt32(value);
        }

        private void ClearBillInformation()
        {
            billSelected = false;

            billTotal = 0;
            billPaid = 0;
            billStoredDiscount = 0;
            currentBalance = 0;

            txtPatientName.Clear();
            txtTotalBill.Clear();
            txtAlreadyPaid.Clear();
            txtBalance.Clear();
            txtDiscountAmount.Clear();
            txtDiscountedTotal.Clear();

            chkAgreement.Checked = false;
            chkAgreement.Enabled = false;

            txtAgreementName.Clear();
            txtAgreementName.Enabled = false;

            cmbDiscount.Enabled = true;
        }

        private void Payment_Form_Load(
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