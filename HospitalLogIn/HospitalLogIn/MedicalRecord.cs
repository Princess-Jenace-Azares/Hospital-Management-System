using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class MedicalRecord : Form
    {
        private int currentPatientID = 0;

        private DataTable admissionsTable;
        private DataTable servicesTable;
        private DataTable medicationsTable;

        private readonly PrintDocument printDocument =
            new PrintDocument();

        private List<string> printLines =
            new List<string>();

        private int printLineIndex = 0;

        public MedicalRecord()
        {
            InitializeComponent();

            txtPatientID.ReadOnly = true;
            txtPatientName.ReadOnly = true;
            txtBirthday.ReadOnly = true;
            txtBloodType.ReadOnly = true;
            txtAllergy.ReadOnly = true;

            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnPrint.Click += btnPrint_Click;

            txtSearch.KeyDown += txtSearch_KeyDown;

            printDocument.PrintPage +=
                printDocument_PrintPage;
        }

        private void txtSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch.PerformClick();
            }
        }

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            string term = txtSearch.Text.Trim();

            if (term.Length == 0)
            {
                UiHelper.Warn(
                    "Enter a patient ID or patient name to search.");

                return;
            }

            int id;

            if (!int.TryParse(term, out id))
                id = -1;

            try
            {
                DataTable matches = Db.GetTable(@"
                    SELECT PatientID
                    FROM Patient_Records
                    WHERE PatientID = @id
                       OR PatientName LIKE @name
                    ORDER BY
                        CASE WHEN PatientID = @id THEN 0 ELSE 1 END,
                        PatientName",
                    Db.P("@id", id),
                    Db.P("@name", "%" + term + "%"));

                if (matches.Rows.Count == 0)
                {
                    UiHelper.Warn("No patient found.");
                    return;
                }

                if (matches.Rows.Count > 1)
                {
                    UiHelper.Info(
                        matches.Rows.Count +
                        " patients matched. Showing the first one. " +
                        "Type more of the name or the ID to narrow it down.",
                        "Search");
                }

                LoadRecord(
                    Convert.ToInt32(matches.Rows[0]["PatientID"]));
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Search error.", ex);
            }
        }

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            if (currentPatientID > 0)
                LoadRecord(currentPatientID);
            else
                ClearAll();
        }

        private void LoadRecord(int patientID)
        {
            try
            {
                DataTable patient = Db.GetTable(
                    @"SELECT
                        PatientID,
                        PatientName,
                        DateOfBirth,
                        BloodType,
                        Allergy
                      FROM Patient_Records
                      WHERE PatientID = @id",
                    Db.P("@id", patientID));

                if (patient.Rows.Count == 0)
                {
                    UiHelper.Warn("Patient not found.");
                    ClearAll();
                    return;
                }

                DataRow p = patient.Rows[0];

                currentPatientID = patientID;

                txtPatientID.Text =
                    Convert.ToString(p["PatientID"]);

                txtPatientName.Text =
                    Convert.ToString(p["PatientName"]);

                txtBirthday.Text =
                    Convert.ToDateTime(p["DateOfBirth"])
                    .ToString("MMMM dd, yyyy");

                txtBloodType.Text =
                    Convert.ToString(p["BloodType"]);

                txtAllergy.Text =
                    Convert.ToString(p["Allergy"]);

                admissionsTable = Db.GetTable(@"
                    SELECT
                        a.AdmissionID,
                        a.AdmissionDate,
                        a.Room,
                        d.DoctorName AS Doctor,
                        n.NurseName AS Nurse,
                        a.Consciousness,
                        a.ReasonOfAdmission,
                        a.Status,
                        dis.DischargeDate,
                        dis.Reason AS DischargeReason
                    FROM Admission_Records a
                    LEFT JOIN Doctors d
                        ON d.DoctorID = a.DoctorID
                    LEFT JOIN Nurses n
                        ON n.NurseID = a.NurseID
                    LEFT JOIN Discharge_Records dis
                        ON dis.AdmissionID = a.AdmissionID
                    WHERE a.PatientID = @id
                    ORDER BY a.AdmissionID DESC",
                    Db.P("@id", patientID));

                servicesTable = Db.GetTable(@"
                    SELECT
                        s.AdmissionID,
                        s.ServiceName,
                        s.Quantity,
                        s.UnitPrice,
                        s.TotalAmount,
                        s.ServiceDate
                    FROM Services_Charges s
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = s.AdmissionID
                    WHERE a.PatientID = @id
                    ORDER BY s.ServiceID DESC",
                    Db.P("@id", patientID));

                medicationsTable = Db.GetTable(@"
                    SELECT
                        m.AdmissionID,
                        m.MedicineName,
                        m.Quantity,
                        m.UnitPrice,
                        m.TotalAmount,
                        m.DateGiven
                    FROM Medication_Records m
                    INNER JOIN Admission_Records a
                        ON a.AdmissionID = m.AdmissionID
                    WHERE a.PatientID = @id
                    ORDER BY m.MedicationID DESC",
                    Db.P("@id", patientID));

                UiHelper.BindGrid(
                    dgvAdmissions,
                    admissionsTable);

                UiHelper.BindGrid(
                    dgvServices,
                    servicesTable);

                UiHelper.BindGrid(
                    dgvMedications,
                    medicationsTable);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(
                    "Unable to load the medical record.",
                    ex);
            }
        }

        private void ClearAll()
        {
            currentPatientID = 0;

            txtPatientID.Clear();
            txtPatientName.Clear();
            txtBirthday.Clear();
            txtBloodType.Clear();
            txtAllergy.Clear();

            dgvAdmissions.DataSource = null;
            dgvServices.DataSource = null;
            dgvMedications.DataSource = null;

            admissionsTable = null;
            servicesTable = null;
            medicationsTable = null;
        }

        private void AddTable(
            string title,
            DataTable table)
        {
            printLines.Add("");
            printLines.Add(title);

            if (table == null || table.Rows.Count == 0)
            {
                printLines.Add("   (none)");
                return;
            }

            foreach (DataRow row in table.Rows)
            {
                List<string> parts = new List<string>();

                foreach (DataColumn column in table.Columns)
                {
                    string value =
                        UiHelper.FormatValue(row[column]);

                    if (value.Length > 0)
                    {
                        parts.Add(
                            column.ColumnName + ": " + value);
                    }
                }

                printLines.Add(
                    "   " +
                    string.Join("  |  ", parts.ToArray()));
            }
        }

        private void btnPrint_Click(
            object sender,
            EventArgs e)
        {
            if (currentPatientID == 0)
            {
                UiHelper.Warn("Search for a patient first.");
                return;
            }

            printLines = new List<string>();

            printLines.Add("MEDICAL RECORD");
            printLines.Add("");

            printLines.Add(
                "Patient ID: " + txtPatientID.Text);

            printLines.Add(
                "Patient Name: " + txtPatientName.Text);

            printLines.Add(
                "Birthday: " + txtBirthday.Text);

            printLines.Add(
                "Blood Type: " + txtBloodType.Text);

            printLines.Add(
                "Allergy: " + txtAllergy.Text);

            AddTable("ADMISSIONS", admissionsTable);
            AddTable("SERVICES", servicesTable);
            AddTable("MEDICATIONS", medicationsTable);

            printLineIndex = 0;

            try
            {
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
                UiHelper.ShowError("Unable to print.", ex);
            }
        }

        private void printDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            using (Font normal = new Font("Arial", 10))
            using (Font title = new Font(
                "Arial",
                16,
                FontStyle.Bold))
            using (StringFormat format = new StringFormat())
            {
                format.FormatFlags =
                    StringFormatFlags.NoWrap;

                format.Trimming =
                    StringTrimming.EllipsisCharacter;

                float y = e.MarginBounds.Top;
                float x = e.MarginBounds.Left;
                float width = e.MarginBounds.Width;

                while (printLineIndex < printLines.Count)
                {
                    Font font =
                        printLineIndex == 0 ? title : normal;

                    float height =
                        font.GetHeight(e.Graphics) + 4;

                    if (y + height > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    e.Graphics.DrawString(
                        printLines[printLineIndex],
                        font,
                        Brushes.Black,
                        new RectangleF(x, y, width, height),
                        format);

                    y += height;
                    printLineIndex++;
                }
            }

            e.HasMorePages = false;
            printLineIndex = 0;
        }
    }
}