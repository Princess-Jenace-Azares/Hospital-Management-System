namespace HospitalLogIn
{
    partial class LandingPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblLogOut = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTransferRoom = new System.Windows.Forms.Label();
            this.lblMedicalRecord = new System.Windows.Forms.Label();
            this.lblReports = new System.Windows.Forms.Label();
            this.lblDischarge = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblBilling = new System.Windows.Forms.Label();
            this.lblPatientServices = new System.Windows.Forms.Label();
            this.lblAdmission = new System.Windows.Forms.Label();
            this.lblPatientManagement = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.lblLogOut);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1351, 51);
            this.panel1.TabIndex = 0;
            // 
            // lblLogOut
            // 
            this.lblLogOut.AutoSize = true;
            this.lblLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogOut.ForeColor = System.Drawing.Color.White;
            this.lblLogOut.Location = new System.Drawing.Point(1285, 19);
            this.lblLogOut.Name = "lblLogOut";
            this.lblLogOut.Size = new System.Drawing.Size(53, 15);
            this.lblLogOut.TabIndex = 2;
            this.lblLogOut.Text = "LogOut";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(368, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "HOSPITAL MANAGEMENT SYSTEM";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.lblTransferRoom);
            this.panel2.Controls.Add(this.lblMedicalRecord);
            this.panel2.Controls.Add(this.lblReports);
            this.panel2.Controls.Add(this.lblDischarge);
            this.panel2.Controls.Add(this.lblPayment);
            this.panel2.Controls.Add(this.lblBilling);
            this.panel2.Controls.Add(this.lblPatientServices);
            this.panel2.Controls.Add(this.lblAdmission);
            this.panel2.Controls.Add(this.lblPatientManagement);
            this.panel2.Location = new System.Drawing.Point(0, 48);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1351, 43);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblTransferRoom
            // 
            this.lblTransferRoom.AutoSize = true;
            this.lblTransferRoom.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransferRoom.Location = new System.Drawing.Point(760, 17);
            this.lblTransferRoom.Name = "lblTransferRoom";
            this.lblTransferRoom.Size = new System.Drawing.Size(102, 15);
            this.lblTransferRoom.TabIndex = 8;
            this.lblTransferRoom.Text = "Transfer Room";
            // 
            // lblMedicalRecord
            // 
            this.lblMedicalRecord.AutoSize = true;
            this.lblMedicalRecord.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicalRecord.Location = new System.Drawing.Point(1065, 17);
            this.lblMedicalRecord.Name = "lblMedicalRecord";
            this.lblMedicalRecord.Size = new System.Drawing.Size(108, 15);
            this.lblMedicalRecord.TabIndex = 7;
            this.lblMedicalRecord.Text = "Medical Record";
            // 
            // lblReports
            // 
            this.lblReports.AutoSize = true;
            this.lblReports.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports.Location = new System.Drawing.Point(1261, 17);
            this.lblReports.Name = "lblReports";
            this.lblReports.Size = new System.Drawing.Size(58, 15);
            this.lblReports.TabIndex = 6;
            this.lblReports.Text = "Reports";
            // 
            // lblDischarge
            // 
            this.lblDischarge.AutoSize = true;
            this.lblDischarge.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDischarge.Location = new System.Drawing.Point(927, 17);
            this.lblDischarge.Name = "lblDischarge";
            this.lblDischarge.Size = new System.Drawing.Size(74, 15);
            this.lblDischarge.TabIndex = 5;
            this.lblDischarge.Text = "Discharge";
            this.lblDischarge.Click += new System.EventHandler(this.lblDischarge_Click);
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayment.Location = new System.Drawing.Point(626, 17);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(64, 15);
            this.lblPayment.TabIndex = 4;
            this.lblPayment.Text = "Payment";
            this.lblPayment.Click += new System.EventHandler(this.lblPayment_Click_1);
            // 
            // lblBilling
            // 
            this.lblBilling.AutoSize = true;
            this.lblBilling.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBilling.Location = new System.Drawing.Point(514, 18);
            this.lblBilling.Name = "lblBilling";
            this.lblBilling.Size = new System.Drawing.Size(48, 15);
            this.lblBilling.TabIndex = 3;
            this.lblBilling.Text = "Billing";
            // 
            // lblPatientServices
            // 
            this.lblPatientServices.AutoSize = true;
            this.lblPatientServices.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientServices.Location = new System.Drawing.Point(291, 17);
            this.lblPatientServices.Name = "lblPatientServices";
            this.lblPatientServices.Size = new System.Drawing.Size(179, 15);
            this.lblPatientServices.TabIndex = 2;
            this.lblPatientServices.Text = "Patient Services / Charges";
            // 
            // lblAdmission
            // 
            this.lblAdmission.AutoSize = true;
            this.lblAdmission.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmission.Location = new System.Drawing.Point(180, 17);
            this.lblAdmission.Name = "lblAdmission";
            this.lblAdmission.Size = new System.Drawing.Size(74, 15);
            this.lblAdmission.TabIndex = 1;
            this.lblAdmission.Text = "Admission";
            this.lblAdmission.Click += new System.EventHandler(this.lblAdmission_Click_1);
            // 
            // lblPatientManagement
            // 
            this.lblPatientManagement.AutoSize = true;
            this.lblPatientManagement.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientManagement.Location = new System.Drawing.Point(5, 17);
            this.lblPatientManagement.Name = "lblPatientManagement";
            this.lblPatientManagement.Size = new System.Drawing.Size(141, 15);
            this.lblPatientManagement.TabIndex = 0;
            this.lblPatientManagement.Text = "Patient Management";
            // 
            // panelContent
            // 
            this.panelContent.Location = new System.Drawing.Point(12, 97);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1326, 620);
            this.panelContent.TabIndex = 2;
            // 
            // LandingPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "LandingPage";
            this.Text = "LandingPage";
            this.Load += new System.EventHandler(this.LandingPage_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblBilling;
        private System.Windows.Forms.Label lblPatientServices;
        private System.Windows.Forms.Label lblAdmission;
        private System.Windows.Forms.Label lblPatientManagement;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblDischarge;
        private System.Windows.Forms.Label lblReports;
        private System.Windows.Forms.Label lblLogOut;
        private System.Windows.Forms.Label lblTransferRoom;
        private System.Windows.Forms.Label lblMedicalRecord;
    }
}