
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
            this.Text = "Hospital Management System - " + role;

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

            // Remove and reconnect to prevent duplicate click events.
            lblAdmission.Click -= lblAdmission_Click_1;
            lblAdmission.Click += lblAdmission_Click_1;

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

        private void OpenFormInPanel(Form childForm, params string[] fullAccessRoles)
        {
            try
            {
                if (childForm == null)
                    return;

                // Remove the previous child form.
                if (activeChildForm != null)
                {
                    panelContent.Controls.Remove(activeChildForm);
                    activeChildForm.Close();
                    activeChildForm.Dispose();
                    activeChildForm = null;
                }

                // Apply read-only access when the role cannot edit this form.
                if (!HasAccess(fullAccessRoles))
                    RoleAccessHelper.SetViewOnly(childForm);

                // These properties are essential for embedding a form in a panel.
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

                panelContent.SuspendLayout();
                panelContent.Controls.Clear();
                panelContent.Controls.Add(childForm);

                activeChildForm = childForm;

                panelContent.Visible = true;
                panelContent.BringToFront();

                childForm.Show();
                childForm.BringToFront();

                panelContent.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                panelContent.ResumeLayout(true);

                MessageBox.Show(
                    "Unable to display the selected form.\n\n" + ex.Message,
                    "Form Display Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lblPatientManagement_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new Admin_Dashboard(), "Admin");
        }

        private void lblAdmission_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new Attendant__Nurse_Dashboard(), "Admin");
        }

        private void lblTransferRoom_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new Transfer_Room(), "Admin");
        }

        private void lblMedicalRecord_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new MedicalRecord(), "Admin", "Billing", "Cashier");
        }

        private void lblPatientServices_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new Patient_Services_Charges(), "Billing");
        }

        private void lblBilling_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new BIllingStaff(), "Billing");
        }

        private void lblPayment_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new Payment_Form(), "Cashier");
        }

        private void lblDischarge_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new Discharge_Form(), "Admin", "Cashier");
        }

        private void lblReports_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new Reports_Form(), "Admin", "Billing", "Cashier");
        }

        private void lblLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoggedOut = true;
                this.Close();
            }
        }

        private void LandingPage_Load(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm.Dispose();
                activeChildForm = null;
            }

            base.OnFormClosed(e);
        }

        private static class RoleAccessHelper
        {
            public static void SetViewOnly(Form form)
            {
                SetControlsViewOnly(form.Controls);
            }

            private static void SetControlsViewOnly(Control.ControlCollection controls)
            {
                foreach (Control control in controls)
                {
                    DataGridView grid = control as DataGridView;
                    TextBox text = control as TextBox;
                    Button button = control as Button;

                    if (grid != null)
                    {
                        grid.ReadOnly = true;
                        grid.AllowUserToAddRows = false;
                        grid.AllowUserToDeleteRows = false;
                    }
                    else if (text != null)
                    {
                        text.ReadOnly = true;
                    }
                    else if (control is ComboBox ||
                             control is DateTimePicker ||
                             control is NumericUpDown ||
                             control is CheckBox ||
                             control is RadioButton)
                    {
                        control.Enabled = false;
                    }
                    else if (button != null)
                    {
                        button.Enabled =
                            button.Name.StartsWith(
                                "btnRefresh",
                                StringComparison.OrdinalIgnoreCase
                            ) ||
                            button.Name.StartsWith(
                                "btnSearch",
                                StringComparison.OrdinalIgnoreCase
                            ) ||
                            button.Name.StartsWith(
                                "btnPrint",
                                StringComparison.OrdinalIgnoreCase
                            ) ||
                            button.Name.StartsWith(
                                "btnLoadReport",
                                StringComparison.OrdinalIgnoreCase
                            );
                    }

                    if (control.HasChildren)
                        SetControlsViewOnly(control.Controls);
                }
            }
        }
    }
}
