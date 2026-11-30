using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class Reports_Form : Form
    {
        private DataTable reportTable = new DataTable();

        private readonly PrintDocument printDocument =
            new PrintDocument();

        private int printRowIndex = 0;

        public Reports_Form()
        {
            InitializeComponent();

            cmbReportType.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbReportType.Items.Clear();

            cmbReportType.Items.AddRange(new object[]
            {
                "Patient Records",
                "Admission Records",
                "Room Transfers",
                "Services & Charges",
                "Medication Records",
                "Billing Records",
                "Payment Records",
                "Discharge Records"
            });

            cmbReportType.SelectedIndex = 0;

            dtpStartDate.Value =
                DateTime.Today.AddMonths(-1);

            dtpEndDate.Value = DateTime.Today;

            printDocument.DefaultPageSettings.Landscape = true;

            printDocument.PrintPage +=
                printDocument_PrintPage;

            btnLoadReport.Click += btnLoadReport_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnPrintReport.Click += btnPrintReport_Click;
        }

        private void btnLoadReport_Click(
            object sender,
            EventArgs e)
        {
            LoadReport();
        }

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            if (cmbReportType.SelectedIndex == -1)
            {
                UiHelper.Warn("Please select a report type.");
                return;
            }

            if (dtpStartDate.Value.Date >
                dtpEndDate.Value.Date)
            {
                UiHelper.Warn(
                    "Start Date cannot be later than End Date.");

                return;
            }

            string sql;

            switch (cmbReportType.Text)
            {
                case "Patient Records":

                    sql = @"
                        SELECT
                            PatientID,
                            PatientName,
                            DateOfBirth,
                            Age,
                            Gender,
                            CivilStatus,
                            Address,
                            BloodType,
                            Allergy,
                            RegistrationDate
                        FROM Patient_Records
                        WHERE CAST(RegistrationDate AS DATE)
                            BETWEEN @from AND @to
                        ORDER BY PatientID";

                    break;

                case "Admission Records":

                    sql = @"
                        SELECT
                            a.AdmissionID,
                            p.PatientName,
                            a.AdmissionDate,
                            a.Room,
                            d.DoctorName AS Doctor,
                            n.NurseName AS Nurse,
                            a.Consciousness,
                            a.ReasonOfAdmission,
                            a.Status
                        FROM Admission_Records a
                        INNER JOIN Patient_Records p
                            ON p.PatientID = a.PatientID
                        LEFT JOIN Doctors d
                            ON d.DoctorID = a.DoctorID
                        LEFT JOIN Nurses n
                            ON n.NurseID = a.NurseID
                        WHERE a.AdmissionDate
                            BETWEEN @from AND @to
                        ORDER BY a.AdmissionID";

                    break;

                case "Room Transfers":

                    sql = @"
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
                        WHERE t.TransferDate
                            BETWEEN @from AND @to
                        ORDER BY t.TransferID";

                    break;

                case "Services & Charges":

                    sql = @"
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
                        WHERE CAST(s.ServiceDate AS DATE)
                            BETWEEN @from AND @to
                        ORDER BY s.ServiceID";

                    break;

                case "Medication Records":

                    sql = @"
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
                        WHERE CAST(m.DateGiven AS DATE)
                            BETWEEN @from AND @to
                        ORDER BY m.MedicationID";

                    break;

                case "Billing Records":

                    sql = @"
                        SELECT
                            b.BillNo,
                            b.AdmissionID,
                            p.PatientName,
                            b.BillDate,
                            b.DaysStayed,
                            b.RoomCharge,
                            b.ServicesTotal,
                            b.MedicineTotal,
                            b.TotalAmount,
                            b.DiscountType,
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
                        WHERE CAST(b.BillDate AS DATE)
                            BETWEEN @from AND @to
                        ORDER BY b.BillNo";

                    break;

                case "Payment Records":

                    sql = @"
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
                        WHERE CAST(pay.PaymentDate AS DATE)
                            BETWEEN @from AND @to
                        ORDER BY pay.PaymentID";

                    break;

                case "Discharge Records":

                    sql = @"
                        SELECT
                            d.DischargeID,
                            d.AdmissionID,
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
                        WHERE CAST(d.DischargeDate AS DATE)
                            BETWEEN @from AND @to
                        ORDER BY d.DischargeID";

                    break;

                default:

                    UiHelper.Warn("Invalid report type.");
                    return;
            }

            try
            {
                reportTable = Db.GetTable(
                    sql,
                    Db.P("@from", dtpStartDate.Value.Date),
                    Db.P("@to", dtpEndDate.Value.Date));

                UiHelper.BindGrid(
                    dgvReports,
                    reportTable);

                if (reportTable.Rows.Count == 0)
                {
                    UiHelper.Info(
                        "No records found for the selected report and date range.",
                        "Report Information");
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the report.",
                    ex);
            }
        }

        private void btnPrintReport_Click(
            object sender,
            EventArgs e)
        {
            if (reportTable == null ||
                reportTable.Rows.Count == 0)
            {
                UiHelper.Warn(
                    "Please load a report before printing.");

                return;
            }

            try
            {
                printRowIndex = 0;

                using (PrintPreviewDialog preview =
                    new PrintPreviewDialog())
                {
                    preview.Document = printDocument;
                    preview.Width = 1000;
                    preview.Height = 700;
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to print the report.",
                    ex);
            }
        }

        private void printDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            using (Font titleFont =
                new Font("Arial", 16, FontStyle.Bold))
            using (Font headerFont =
                new Font("Arial", 8, FontStyle.Bold))
            using (Font normalFont =
                new Font("Arial", 8))
            using (StringFormat format =
                new StringFormat())
            {
                format.Trimming =
                    StringTrimming.EllipsisCharacter;

                format.FormatFlags =
                    StringFormatFlags.NoWrap;

                float left = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                float x = left;

                e.Graphics.DrawString(
                    "HOSPITAL MANAGEMENT SYSTEM",
                    titleFont,
                    Brushes.Black,
                    x,
                    y);

                y += 32;

                e.Graphics.DrawString(
                    "Report: " + cmbReportType.Text,
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 16;

                e.Graphics.DrawString(
                    "Date Range: " +
                    dtpStartDate.Value.ToShortDateString() +
                    " - " +
                    dtpEndDate.Value.ToShortDateString(),
                    normalFont,
                    Brushes.Black,
                    x,
                    y);

                y += 24;

                if (reportTable.Columns.Count == 0)
                {
                    e.HasMorePages = false;
                    return;
                }

                float columnWidth =
                    (float)e.MarginBounds.Width /
                    reportTable.Columns.Count;

                foreach (DataColumn column in reportTable.Columns)
                {
                    e.Graphics.DrawString(
                        column.ColumnName,
                        headerFont,
                        Brushes.Black,
                        new RectangleF(
                            x,
                            y,
                            columnWidth - 4,
                            18),
                        format);

                    x += columnWidth;
                }

                y += 22;

                e.Graphics.DrawLine(
                    Pens.Black,
                    left,
                    y,
                    e.MarginBounds.Right,
                    y);

                y += 8;

                while (printRowIndex < reportTable.Rows.Count)
                {
                    if (y > e.MarginBounds.Bottom - 20)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    x = left;

                    DataRow row =
                        reportTable.Rows[printRowIndex];

                    foreach (DataColumn column in reportTable.Columns)
                    {
                        string value =
                            UiHelper.FormatValue(row[column]);

                        e.Graphics.DrawString(
                            value,
                            normalFont,
                            Brushes.Black,
                            new RectangleF(
                                x,
                                y,
                                columnWidth - 4,
                                18),
                            format);

                        x += columnWidth;
                    }

                    y += 20;
                    printRowIndex++;
                }

                e.HasMorePages = false;
                printRowIndex = 0;
            }
        }

        private void Reports_Form_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}