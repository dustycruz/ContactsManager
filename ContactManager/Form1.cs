using System.ComponentModel;
using System.Net.Mail;

namespace ContactManager
{
    public partial class frmMain : Form
    {
        private readonly BindingList<Contact> _contacts = new();
        private BindingSource _contactsSource;
        private ErrorProvider errorProvider = new ErrorProvider();

        public frmMain()
        {
            InitializeComponent();

            errorProvider.ContainerControl = this;

            Load += frmMain_Load;

            btnAddContact.Click += btnAddContact_Click;
            btnUpdateContact.Click += btnUpdateContact_Click;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            btnCLearAll.Click += btnCLearAll_Click;
            btnApplyFilter.Click += btnApplyFilter_Click;
            btnResetFilter.Click += btnResetFilter_Click;

            dgContacts.SelectionChanged += dgContacts_SelectionChanged;

            txtFullName.TextChanged += InputsChanged;
            txtEmail.TextChanged += InputsChanged;
            mtbPhone.TextChanged += InputsChanged;
            cmbGender.SelectedIndexChanged += InputsChanged;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _contactsSource = new BindingSource();
            _contactsSource.DataSource = _contacts;
            dgContacts.DataSource = _contactsSource;

            cmbFilterGender.SelectedIndex = 0;
            UpdateCounts();
        }

        // ================= HELPERS =================

        private void UpdateCounts()
        {
            lblCounts.Text = $"Visible: {_contactsSource.Count} / Total: {_contacts.Count}";
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            mtbPhone.Clear();
            cmbGender.SelectedIndex = -1;
            dtpBirthDate.Value = DateTime.Today;
            errorProvider.Clear();
        }

        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.All(c => !char.IsDigit(c));
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // ================= ADD =================

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (!IsValidName(name))
            {
                errorProvider.SetError(txtFullName, "Full name required. No digits allowed.");
                lblStatus.Text = "Invalid name.";
                return;
            }

            if (!IsValidEmail(email))
            {
                errorProvider.SetError(txtEmail, "Invalid email format.");
                lblStatus.Text = "Invalid email.";
                return;
            }

            if (_contacts.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                errorProvider.SetError(txtEmail, "Email must be unique.");
                lblStatus.Text = "Duplicate email.";
                return;
            }

            _contacts.Add(new Contact
            {
                FullName = name,
                Email = email,
                Phone = mtbPhone.Text,
                Gender = cmbGender.Text,
                BirthDate = dtpBirthDate.Value
            });

            ClearInputs();
            UpdateCounts();
            lblStatus.Text = $"Added: {name}";
        }

        // ================= UPDATE =================

        private void btnUpdateContact_Click(object sender, EventArgs e)
        {
            if (dgContacts.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No contact selected.";
                return;
            }

            Contact selected = dgContacts.SelectedRows[0].DataBoundItem as Contact;
            if (selected == null) return;

            errorProvider.Clear();

            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (!IsValidName(name))
            {
                errorProvider.SetError(txtFullName, "Invalid name.");
                return;
            }

            if (!IsValidEmail(email))
            {
                errorProvider.SetError(txtEmail, "Invalid email.");
                return;
            }

            if (_contacts.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && c != selected))
            {
                errorProvider.SetError(txtEmail, "Email already exists.");
                return;
            }

            selected.FullName = name;
            selected.Email = email;
            selected.Phone = mtbPhone.Text;
            selected.Gender = cmbGender.Text;
            selected.BirthDate = dtpBirthDate.Value;

            _contactsSource.ResetBindings(false);
            lblStatus.Text = $"Updated: {name}";
        }

        // ================= REMOVE =================

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgContacts.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No contact selected.";
                return;
            }

            foreach (DataGridViewRow row in dgContacts.SelectedRows)
            {
                if (row.DataBoundItem is Contact c)
                    _contacts.Remove(c);
            }

            UpdateCounts();
            lblStatus.Text = "Selected contact(s) removed.";
        }

        // ================= CLEAR ALL =================

        private void btnCLearAll_Click(object sender, EventArgs e)
        {
            if (_contacts.Count == 0) return;

            DialogResult result = MessageBox.Show(
                "Clear all contacts?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _contacts.Clear();
                _contactsSource.DataSource = _contacts;
                UpdateCounts();
                lblStatus.Text = "All contacts cleared.";
            }
        }

        // ================= FILTER =================

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string gender = cmbFilterGender.Text;
            string search = txtSearch.Text.Trim().ToLower();

            var filtered = _contacts.Where(c =>
                (gender == "All" || c.Gender == gender) &&
                (string.IsNullOrEmpty(search) ||
                 c.FullName.ToLower().Contains(search) ||
                 c.Email.ToLower().Contains(search))
            ).ToList();

            _contactsSource.DataSource = new BindingList<Contact>(filtered);
            UpdateCounts();
            lblStatus.Text = "Filter applied.";
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbFilterGender.SelectedIndex = 0;
            txtSearch.Clear();

            _contactsSource.DataSource = _contacts;
            UpdateCounts();
            lblStatus.Text = "Filter reset.";
        }

        // ================= SELECTION =================

        private void dgContacts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgContacts.SelectedRows.Count == 0) return;

            if (dgContacts.SelectedRows[0].DataBoundItem is Contact c)
            {
                lblStatus.Text = $"{c.FullName} | Email: {c.Email}";
                btnUpdateContact.Enabled = true;
            }
        }

        // ================= LIVE VALIDATION =================

        private void InputsChanged(object sender, EventArgs e)
        {
            bool valid =
                IsValidName(txtFullName.Text) &&
                IsValidEmail(txtEmail.Text);

            btnAddContact.Enabled = valid;
            btnUpdateContact.Enabled = valid && dgContacts.SelectedRows.Count > 0;
        }
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_contactsSource.Count == 0)
            {
                lblStatus.Text = "No contacts to export.";
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "contacts.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using StreamWriter writer = new StreamWriter(sfd.FileName);

                // Header
                writer.WriteLine("FullName,Email,Phone,Gender,BirthDate,CreatedAt");

                foreach (Contact c in _contactsSource.List)
                {
                    string line =
                        $"{c.FullName}," +
                        $"{c.Email}," +
                        $"{c.Phone}," +
                        $"{c.Gender}," +
                        $"{c.BirthDate:yyyy-MM-dd}," +
                        $"{c.CreatedAt:yyyy-MM-dd HH:mm:ss}";

                    writer.WriteLine(line);
                }

                lblStatus.Text = "CSV export successful.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error exporting CSV:\n" + ex.Message,
                    "Export Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblStatus.Text = "CSV export failed.";
            }
        }

    }
}
