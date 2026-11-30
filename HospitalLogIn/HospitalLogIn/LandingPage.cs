using System;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class LandingPage : Form
    {
        private readonly string userRole;
        private Form activeChildForm;

        public bool LoggedOut { get; private set; }

        public LandingPage(string role)
        {
            InitializeComponent();

            userRole = role;
            Text = "Hospital Management System - " + role;

            Label[] menu =
            {
                lblPatientManagement,
                lblAdmission,
                lblTransferRoom,
                lblMedicalRecord,
                lblPatientServices,
                lblBilling,
                lblPayment,
                lblDischarge,
                lblReports,
                lblLogOut
            };

            foreach (Label item in menu)
                item.Cursor = Cursors.Hand;

            // Admission and Discharge are already connected in the Designer.
            lblPatientManagement.Click += lblPatientManagement_Click;
            lblTransferRoom.Click += lblTransferRoom_Click;
            lblMedicalRecord.Click += lblMedicalRecord_Click;
            lblPatientServices.Click += lblPatientServices_Click;
            lblBilling.Click += lblBilling_Click;
            lblPayment.Click += lblPayment_Click;
            lblReports.Click += lblReports_Click;
            lblLogOut.Click += lblLogOut_Click;
        }

        private bool HasAccess(params string[] roles)
        {
            foreach (string role in roles)
            {
                if (string.Equals(
                    userRole,
                    role,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void OpenFormInPanel(
            Form childForm,
            params string[] fullAccessRoles)
        {
            try
            {
                if (activeChildForm != null)
                {
                    panelContent.Controls.Remove(activeChildForm);
                    activeChildForm.Close();
                    activeChildForm.Dispose();
                    activeChildForm = null;
                }

                if (!HasAccess(fullAccessRoles))
                    RoleAccessHelper.SetViewOnly(childForm);

                activeChildForm = childForm;

                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

                panelContent.Controls.Add(childForm);

                childForm.Show();
                childForm.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the form:\n" + ex.Message,
                    "Form Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lblPatientManagement_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Admin_Dashboard(),
                "Admin");
        }

        private void lblAdmission_Click_1(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Attendant__Nurse_Dashboard(),
                "Admin");
        }

        private void lblTransferRoom_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Transfer_Room());
        }

        private void lblMedicalRecord_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new MedicalRecord());
        }

        private void lblPatientServices_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Patient_Services_Charges(),
                "Billing");
        }

        private void lblBilling_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new BIllingStaff(),
                "Billing");
        }

        private void lblPayment_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Payment_Form(),
                "Cashier");
        }

        private void lblDischarge_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Discharge_Form());
        }

        private void lblReports_Click(
            object sender,
            EventArgs e)
        {
            OpenFormInPanel(
                new Reports_Form());
        }

        private void lblLogOut_Click(
            object sender,
            EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }

        private void LandingPage_Load(
            object sender,
            EventArgs e)
        {
        }

        private void panel2_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private static class RoleAccessHelper
        {
            public static void SetViewOnly(Form form)
            {
                SetControlsViewOnly(form.Controls);
            }

            private static void SetControlsViewOnly(
                Control.ControlCollection controls)
            {
                foreach (Control control in controls)
                {
                    DataGridView grid =
                        control as DataGridView;

                    if (grid != null)
                    {
                        grid.ReadOnly = true;
                        grid.AllowUserToAddRows = false;
                        grid.AllowUserToDeleteRows = false;
                    }

                    Button button = control as Button;

                    if (button != null &&
                        IsDataChangingButton(button.Name))
                    {
                        button.Enabled = false;
                    }

                    if (control.HasChildren)
                    {
                        SetControlsViewOnly(
                            control.Controls);
                    }
                }
            }

            private static bool IsDataChangingButton(
                string name)
            {
                string[] blockedButtons =
                {
                    "btnAdd",
                    "btnUpdate",
                    "btnDelete",
                    "btnDischarge",
                    "btnTransfer",
                    "btnAddService",
                    "btnAddMedication",
                    "btnProcessPayment",
                    "btnGenerateBill",
                    "btnAddBill",
                    "btnUpdateBill",
                    "btnDeleteBill"
                };

                foreach (string blocked in blockedButtons)
                {
                    if (string.Equals(
                        name,
                        blocked,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}