namespace ContactManager
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            mtbPhone = new MaskedTextBox();
            cmbGender = new ComboBox();
            dtpBirthDate = new DateTimePicker();
            btnAddContact = new Button();
            btnUpdateContact = new Button();
            btnRemoveSelected = new Button();
            btnCLearAll = new Button();
            cmbFilterGender = new ComboBox();
            txtSearch = new TextBox();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            label6 = new Label();
            label7 = new Label();
            dgContacts = new DataGridView();
            FullName = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            BirthDate = new DataGridViewTextBoxColumn();
            statusStrip = new ToolStrip();
            lblStatus = new ToolStripLabel();
            lblCounts = new ToolStripLabel();
            btnExportCsv = new Button();
            ((System.ComponentModel.ISupportInitialize)dgContacts).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "Full Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 100);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 2;
            label3.Text = "Phone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 140);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 180);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 4;
            label5.Text = "Birth Date";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(120, 20);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(250, 23);
            txtFullName.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 60);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 23);
            txtEmail.TabIndex = 6;
            // 
            // mtbPhone
            // 
            mtbPhone.Location = new Point(120, 100);
            mtbPhone.Mask = "00000000000";
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Size = new Size(250, 23);
            mtbPhone.TabIndex = 7;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Non-Binary", "Prefer not to say" });
            cmbGender.Location = new Point(120, 140);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(250, 23);
            cmbGender.TabIndex = 8;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(120, 180);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(250, 23);
            dtpBirthDate.TabIndex = 9;
            // 
            // btnAddContact
            // 
            btnAddContact.Location = new Point(120, 220);
            btnAddContact.Name = "btnAddContact";
            btnAddContact.Size = new Size(120, 35);
            btnAddContact.TabIndex = 10;
            btnAddContact.Text = "Add Contact";
            btnAddContact.UseVisualStyleBackColor = true;
            // 
            // btnUpdateContact
            // 
            btnUpdateContact.Enabled = false;
            btnUpdateContact.Location = new Point(250, 220);
            btnUpdateContact.Name = "btnUpdateContact";
            btnUpdateContact.Size = new Size(120, 35);
            btnUpdateContact.TabIndex = 11;
            btnUpdateContact.Text = "Update Selected";
            btnUpdateContact.UseVisualStyleBackColor = true;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(20, 280);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(160, 35);
            btnRemoveSelected.TabIndex = 12;
            btnRemoveSelected.Text = "Remove Selected";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            // 
            // btnCLearAll
            // 
            btnCLearAll.Location = new Point(20, 325);
            btnCLearAll.Name = "btnCLearAll";
            btnCLearAll.Size = new Size(160, 35);
            btnCLearAll.TabIndex = 13;
            btnCLearAll.Text = "CLear All";
            btnCLearAll.UseVisualStyleBackColor = true;
            // 
            // cmbFilterGender
            // 
            cmbFilterGender.FormattingEnabled = true;
            cmbFilterGender.Items.AddRange(new object[] { "All", "Male", "Female", "Non-binary", "Prefer not to say" });
            cmbFilterGender.Location = new Point(481, 60);
            cmbFilterGender.Name = "cmbFilterGender";
            cmbFilterGender.Size = new Size(200, 23);
            cmbFilterGender.TabIndex = 14;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(481, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 15;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(481, 100);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(95, 30);
            btnApplyFilter.TabIndex = 16;
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.UseVisualStyleBackColor = true;
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(586, 100);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(95, 30);
            btnResetFilter.TabIndex = 17;
            btnResetFilter.Text = "Reset FIlter";
            btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(390, 20);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 18;
            label6.Text = "Search";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(387, 63);
            label7.Name = "label7";
            label7.Size = new Size(88, 15);
            label7.TabIndex = 19;
            label7.Text = "Search  by filter";
            // 
            // dgContacts
            // 
            dgContacts.AllowUserToAddRows = false;
            dgContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgContacts.Columns.AddRange(new DataGridViewColumn[] { FullName, Email, Phone, Gender, BirthDate });
            dgContacts.Location = new Point(20, 393);
            dgContacts.Name = "dgContacts";
            dgContacts.ReadOnly = true;
            dgContacts.RowHeadersVisible = false;
            dgContacts.RowHeadersWidth = 10;
            dgContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgContacts.Size = new Size(940, 140);
            dgContacts.TabIndex = 20;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.HeaderText = "Full Name";
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Phone";
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // Gender
            // 
            Gender.DataPropertyName = "Gender";
            Gender.HeaderText = "Gender";
            Gender.Name = "Gender";
            Gender.ReadOnly = true;
            // 
            // BirthDate
            // 
            BirthDate.DataPropertyName = "BirthDate";
            BirthDate.HeaderText = "Birth Date";
            BirthDate.Name = "BirthDate";
            BirthDate.ReadOnly = true;
            // 
            // statusStrip
            // 
            statusStrip.Dock = DockStyle.Bottom;
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblCounts });
            statusStrip.Location = new Point(0, 536);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(984, 25);
            statusStrip.TabIndex = 21;
            statusStrip.Text = "toolStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 22);
            lblStatus.Text = "Ready";
            // 
            // lblCounts
            // 
            lblCounts.Name = "lblCounts";
            lblCounts.Size = new Size(45, 22);
            lblCounts.Text = "Total: 0";
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(812, 325);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(160, 35);
            btnExportCsv.TabIndex = 22;
            btnExportCsv.Text = "Export to CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(btnExportCsv);
            Controls.Add(statusStrip);
            Controls.Add(dgContacts);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnResetFilter);
            Controls.Add(btnApplyFilter);
            Controls.Add(txtSearch);
            Controls.Add(cmbFilterGender);
            Controls.Add(btnCLearAll);
            Controls.Add(btnRemoveSelected);
            Controls.Add(btnUpdateContact);
            Controls.Add(btnAddContact);
            Controls.Add(dtpBirthDate);
            Controls.Add(cmbGender);
            Controls.Add(mtbPhone);
            Controls.Add(txtEmail);
            Controls.Add(txtFullName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Contacts Manager";
            ((System.ComponentModel.ISupportInitialize)dgContacts).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private MaskedTextBox mtbPhone;
        private ComboBox cmbGender;
        private DateTimePicker dtpBirthDate;
        private Button btnAddContact;
        private Button btnUpdateContact;
        private Button btnRemoveSelected;
        private Button btnCLearAll;
        private ComboBox cmbFilterGender;
        private TextBox txtSearch;
        private Button btnApplyFilter;
        private Button btnResetFilter;
        private Label label6;
        private Label label7;
        private DataGridView dgContacts;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn BirthDate;
        private ToolStrip statusStrip;
        private ToolStripLabel lblStatus;
        private ToolStripLabel lblCounts;
        private Button btnExportCsv;
    }
}
