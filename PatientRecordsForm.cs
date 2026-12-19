using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SMILE
{
    public class PatientRecordsForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblStatus = new Label();
        private readonly ComboBox cbStatus = new ComboBox();

        public PatientRecordsForm()
        {
            Text = "SMILE - Patient records";
            ClientSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(850, 450);
            Font = new Font("Segoe UI", 10);

            Construire();
            ChargerDemandes();
        }

        private void Construire()
        {
            Panel entete = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(0, 125, 130)
            };

            Label titre = new Label
            {
                Text = "PATIENT & APPOINTMENT REQUESTS",
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18)
            };
            entete.Controls.Add(titre);

            Button btnRefresh = new Button
            {
                Text = "REFRESH",
                Size = new Size(110, 36),
                Location = new Point(960, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 95, 100),
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => ChargerDemandes();
            entete.Controls.Add(btnRefresh);

            Panel actions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Color.FromArgb(245, 247, 248)
            };

            Label lblStatusChoice = new Label
            {
                Text = "Request status:",
                AutoSize = true,
                Location = new Point(14, 17),
                ForeColor = Color.FromArgb(35, 55, 60)
            };
            actions.Controls.Add(lblStatusChoice);

            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Completed", "Cancelled" });
            cbStatus.SelectedIndex = 0;
            cbStatus.Location = new Point(125, 11);
            cbStatus.Size = new Size(145, 30);
            actions.Controls.Add(cbStatus);

            Button btnUpdate = CreerBoutonAction("UPDATE STATUS", 285, 125);
            btnUpdate.Click += MettreAJourStatut;
            actions.Controls.Add(btnUpdate);

            Button btnDelete = CreerBoutonAction("DELETE SELECTED", 420, 140);
            btnDelete.Click += SupprimerDemande;
            actions.Controls.Add(btnDelete);

            Button btnExport = CreerBoutonAction("EXPORT REPORT", 570, 130);
            btnExport.Click += ExporterRapport;
            actions.Controls.Add(btnExport);

            Button btnAdd = CreerBoutonAction("ADD APPOINTMENT", 14, 150);
            btnAdd.Location = new Point(14, 49);
            btnAdd.Click += AjouterDemande;
            actions.Controls.Add(btnAdd);

            Button btnEdit = CreerBoutonAction("EDIT APPOINTMENT", 174, 150);
            btnEdit.Location = new Point(174, 49);
            btnEdit.Click += ModifierDemande;
            actions.Controls.Add(btnEdit);

            Button btnPatients = CreerBoutonAction("MANAGE PATIENTS", 334, 150);
            btnPatients.Location = new Point(334, 49);
            btnPatients.Click += GererPatients;
            actions.Controls.Add(btnPatients);

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 242, 242);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 55, 60);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 235, 238);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            Panel statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(245, 247, 248)
            };
            lblStatus.AutoSize = false;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Padding = new Padding(10, 4, 0, 0);
            lblStatus.ForeColor = Color.FromArgb(80, 90, 95);
            statusPanel.Controls.Add(lblStatus);

            Controls.Add(grid);
            Controls.Add(statusPanel);
            Controls.Add(actions);
            Controls.Add(entete);
        }

        private Button CreerBoutonAction(string texte, int x, int largeur)
        {
            return new Button
            {
                Text = texte,
                Size = new Size(largeur, 34),
                Location = new Point(x, 9),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 95, 100),
                Cursor = Cursors.Hand
            };
        }

        private void ChargerDemandes()
        {
            try
            {
                DataTable demandes = SmileDb.ListerDemandesRendezVous();
                grid.DataSource = demandes;
                DataGridViewColumn? idColumn = grid.Columns["Request ID"];
                if (idColumn != null)
                    idColumn.Visible = false;
                DataGridViewColumn? patientIdColumn = grid.Columns["Patient ID"];
                if (patientIdColumn != null)
                    patientIdColumn.Visible = false;

                int pending = demandes.Rows.Cast<DataRow>().Count(r => r["Status"].ToString() == "Pending");
                int confirmed = demandes.Rows.Cast<DataRow>().Count(r => r["Status"].ToString() == "Confirmed");
                int completed = demandes.Rows.Cast<DataRow>().Count(r => r["Status"].ToString() == "Completed");
                int cancelled = demandes.Rows.Cast<DataRow>().Count(r => r["Status"].ToString() == "Cancelled");
                lblStatus.Text = "Total: " + demandes.Rows.Count + "  |  Pending: " + pending +
                    "  |  Confirmed: " + confirmed + "  |  Completed: " + completed +
                    "  |  Cancelled: " + cancelled + Environment.NewLine +
                    "SQLite: " + SmileDb.CheminBaseDeDonnees;
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Patient records could not be loaded from SQLite.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Database error. Check the message above.";
            }
        }

        private void AjouterDemande(object? sender, EventArgs e)
        {
            using (AppointmentForm form = new AppointmentForm())
                if (form.ShowDialog(this) == DialogResult.OK) ChargerDemandes();
        }

        private void ModifierDemande(object? sender, EventArgs e)
        {
            if (DemandeSelectionneeId() == null || grid.CurrentRow?.DataBoundItem is not DataRowView selected)
            {
                MessageBox.Show("Select an appointment request first.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (AppointmentRequestEditorForm form = new AppointmentRequestEditorForm(selected.Row))
                if (form.ShowDialog(this) == DialogResult.OK) ChargerDemandes();
        }

        private void GererPatients(object? sender, EventArgs e)
        {
            using (PatientDirectoryForm form = new PatientDirectoryForm())
            {
                form.ShowDialog(this);
                ChargerDemandes();
            }
        }

        private int? DemandeSelectionneeId()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Cells["Request ID"].Value == DBNull.Value)
                return null;

            if (int.TryParse(Convert.ToString(grid.CurrentRow.Cells["Request ID"].Value), out int requestId))
                return requestId;

            return null;
        }

        private void MettreAJourStatut(object? sender, EventArgs e)
        {
            int? requestId = DemandeSelectionneeId();
            if (!requestId.HasValue)
            {
                MessageBox.Show("Select an appointment request first.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? statut = cbStatus.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(statut))
            {
                MessageBox.Show("Select a valid request status.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!SmileDb.MettreAJourStatutDemandeRendezVous(requestId.Value, statut))
                {
                    MessageBox.Show("The selected request no longer exists. Refresh the list.", "SMILE",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ChargerDemandes();
                    return;
                }

                ChargerDemandes();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The request status could not be updated.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SupprimerDemande(object? sender, EventArgs e)
        {
            int? requestId = DemandeSelectionneeId();
            if (!requestId.HasValue)
            {
                MessageBox.Show("Select an appointment request first.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Delete the selected appointment request? This cannot be undone.",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes) return;

            try
            {
                if (!SmileDb.SupprimerDemandeRendezVous(requestId.Value))
                {
                    MessageBox.Show("The selected request no longer exists. Refresh the list.", "SMILE",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                ChargerDemandes();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The appointment request could not be deleted.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExporterRapport(object? sender, EventArgs e)
        {
            DataTable? demandes = grid.DataSource as DataTable;
            if (demandes == null)
            {
                MessageBox.Show("Load the appointment requests before exporting a report.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogue = new SaveFileDialog())
            {
                dialogue.Title = "Export appointment request report";
                dialogue.Filter = "CSV report (*.csv)|*.csv";
                dialogue.FileName = "SMILE-appointment-requests-" + DateTime.Today.ToString("yyyyMMdd") + ".csv";
                dialogue.AddExtension = true;
                dialogue.DefaultExt = "csv";

                if (dialogue.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    using (StreamWriter writer = new StreamWriter(dialogue.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine(string.Join(",", demandes.Columns.Cast<DataColumn>()
                            .Select(column => CsvValue(column.ColumnName))));

                        foreach (DataRow row in demandes.Rows)
                        {
                            writer.WriteLine(string.Join(",", demandes.Columns.Cast<DataColumn>()
                                .Select(column => CsvValue(Convert.ToString(row[column])))));
                        }
                    }

                    MessageBox.Show("The Excel-compatible CSV report was exported successfully.", "SMILE",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                           ex is System.Security.SecurityException || ex is ArgumentException)
                {
                    MessageBox.Show("The report could not be exported.\n\n" + ex.Message,
                        "Export error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvValue(string? value)
        {
            return "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";
        }
    }

    internal sealed class PatientDirectoryForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Label status = new Label();

        public PatientDirectoryForm()
        {
            Text = "SMILE - Patient records";
            ClientSize = new Size(900, 560);
            MinimumSize = new Size(700, 400);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5f);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 50, Padding = new Padding(8),
                BackColor = Color.FromArgb(245, 247, 248), WrapContents = false
            };
            actions.Controls.Add(CreateButton("ADD PATIENT", AddPatient));
            actions.Controls.Add(CreateButton("EDIT SELECTED", EditPatient));
            actions.Controls.Add(CreateButton("DELETE SELECTED", DeletePatient));
            actions.Controls.Add(CreateButton("REFRESH", (s, e) => LoadPatients()));

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 242, 242);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            status.Dock = DockStyle.Bottom;
            status.Height = 32;
            status.Padding = new Padding(10, 7, 0, 0);
            Controls.Add(grid);
            Controls.Add(status);
            Controls.Add(actions);
            LoadPatients();
        }

        private static Button CreateButton(string text, EventHandler handler)
        {
            Button button = new Button
            {
                Text = text, Size = new Size(145, 32), FlatStyle = FlatStyle.Flat,
                BackColor = Color.White, ForeColor = Color.FromArgb(0, 95, 100),
                Cursor = Cursors.Hand, Margin = new Padding(4, 0, 4, 0)
            };
            button.Click += handler;
            return button;
        }

        private void LoadPatients()
        {
            try
            {
                grid.DataSource = SmileDb.ListerPatients();
                DataGridViewColumn? idColumn = grid.Columns["Patient ID"];
                if (idColumn != null) idColumn.Visible = false;
                status.Text = "Patients: " + grid.Rows.Count + "  |  SQLite: " + SmileDb.CheminBaseDeDonnees;
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Patients could not be loaded from SQLite.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                status.Text = "Database error. Check the message above.";
            }
        }

        private DataRow? SelectedPatient()
        {
            return grid.CurrentRow?.DataBoundItem is DataRowView selected ? selected.Row : null;
        }

        private void AddPatient(object? sender, EventArgs e) => OpenEditor(null);

        private void EditPatient(object? sender, EventArgs e)
        {
            DataRow? patient = SelectedPatient();
            if (patient == null)
            {
                MessageBox.Show("Select a patient first.", "SMILE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenEditor(patient);
        }

        private void OpenEditor(DataRow? patient)
        {
            using (PatientEditorForm form = new PatientEditorForm(patient))
                if (form.ShowDialog(this) == DialogResult.OK) LoadPatients();
        }

        private void DeletePatient(object? sender, EventArgs e)
        {
            DataRow? patient = SelectedPatient();
            if (patient == null)
            {
                MessageBox.Show("Select a patient first.", "SMILE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(patient["Patient ID"]);
            if (MessageBox.Show("Delete this patient? Related appointments and appointment requests will also be deleted.",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                if (!SmileDb.SupprimerPatient(id))
                    MessageBox.Show("The patient no longer exists. Refresh the list.", "SMILE",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadPatients();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The patient could not be deleted.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal sealed class PatientEditorForm : Form
    {
        private readonly int? patientId;
        private readonly TextBox name = new TextBox();
        private readonly TextBox phone = new TextBox();
        private readonly TextBox email = new TextBox();
        private readonly TextBox address = new TextBox();
        private readonly DateTimePicker birthDate = new DateTimePicker();

        public PatientEditorForm(DataRow? patient)
        {
            patientId = patient == null ? null : Convert.ToInt32(patient["Patient ID"]);
            Text = patientId.HasValue ? "Edit patient" : "Add patient";
            ClientSize = new Size(500, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);
            AddField("Full name:", name, 22);
            AddField("Phone:", phone, 78);
            AddField("Email:", email, 134);
            address.Multiline = true;
            AddField("Address:", address, 190, 54);
            Controls.Add(new Label { Text = "Date of birth:", AutoSize = true, Location = new Point(20, 269) });
            birthDate.Format = DateTimePickerFormat.Custom;
            birthDate.CustomFormat = "dd MMMM yyyy";
            birthDate.ShowCheckBox = true;
            birthDate.Checked = false;
            birthDate.MaxDate = DateTime.Today;
            birthDate.Location = new Point(150, 263);
            birthDate.Size = new Size(320, 28);
            Controls.Add(birthDate);

            Button save = new Button { Text = "SAVE", Location = new Point(260, 340), Size = new Size(100, 36) };
            save.Click += Save;
            Button cancel = new Button { Text = "CANCEL", Location = new Point(370, 340), Size = new Size(100, 36), DialogResult = DialogResult.Cancel };
            Controls.Add(save);
            Controls.Add(cancel);
            AcceptButton = save;
            CancelButton = cancel;

            if (patient != null)
            {
                name.Text = Convert.ToString(patient["Patient"]) ?? string.Empty;
                phone.Text = Convert.ToString(patient["Phone"]) ?? string.Empty;
                email.Text = Convert.ToString(patient["Email"]) ?? string.Empty;
                address.Text = Convert.ToString(patient["Address"]) ?? string.Empty;
                if (DateTime.TryParse(Convert.ToString(patient["Date of birth"]), out DateTime dob))
                {
                    birthDate.Value = dob;
                    birthDate.Checked = true;
                }
            }
        }

        private void AddField(string label, TextBox field, int y, int height = 28)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(20, y + 3) });
            field.Location = new Point(150, y);
            field.Size = new Size(320, height);
            Controls.Add(field);
        }

        private void Save(object? sender, EventArgs e)
        {
            string patientName = name.Text.Trim();
            string patientPhone = phone.Text.Trim();
            string patientEmail = email.Text.Trim();
            if (patientName.Length < 2)
            {
                MessageBox.Show("Enter the patient's full name.", "SMILE");
                name.Focus();
                return;
            }
            if (patientPhone.Count(char.IsDigit) < 8)
            {
                MessageBox.Show("Enter a valid phone number.", "SMILE");
                phone.Focus();
                return;
            }
            if (patientEmail.Length > 0 && !System.Net.Mail.MailAddress.TryCreate(patientEmail, out _))
            {
                MessageBox.Show("Enter a valid email address, or leave it blank.", "SMILE");
                email.Focus();
                return;
            }

            string? dob = birthDate.Checked ? birthDate.Value.ToString("yyyy-MM-dd") : null;
            try
            {
                if (patientId.HasValue)
                {
                    if (!SmileDb.MettreAJourPatient(patientId.Value, patientName, patientPhone, address.Text.Trim(), patientEmail, dob))
                    {
                        MessageBox.Show("The patient no longer exists. Refresh the list.", "SMILE",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    SmileDb.AjouterPatient(patientName, patientPhone, address.Text.Trim(), patientEmail, dob);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The patient could not be saved.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid patient", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    internal sealed class AppointmentRequestEditorForm : Form
    {
        private readonly int requestId;
        private readonly DateTimePicker date = new DateTimePicker();
        private readonly DateTimePicker time = new DateTimePicker();
        private readonly TextBox reason = new TextBox();

        public AppointmentRequestEditorForm(DataRow request)
        {
            requestId = Convert.ToInt32(request["Request ID"]);
            Text = "Edit appointment request";
            ClientSize = new Size(480, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);
            Controls.Add(new Label { Text = "Patient: " + Convert.ToString(request["Patient"]), AutoSize = true, Location = new Point(20, 20) });
            AddLabel("Appointment date:", 68);
            date.Format = DateTimePickerFormat.Custom;
            date.CustomFormat = "dddd d MMMM yyyy";
            date.MinDate = DateTime.Today;
            if (DateTime.TryParse(Convert.ToString(request["Requested date"]), out DateTime parsedDate) && parsedDate.Date >= DateTime.Today)
                date.Value = parsedDate.Date;
            date.Location = new Point(160, 65);
            date.Size = new Size(290, 28);
            Controls.Add(date);
            AddLabel("Appointment time:", 112);
            time.Format = DateTimePickerFormat.Custom;
            time.CustomFormat = "HH:mm";
            time.ShowUpDown = true;
            if (TimeSpan.TryParse(Convert.ToString(request["Requested time"]), out TimeSpan parsedTime))
                time.Value = DateTime.Today.Add(parsedTime);
            time.Location = new Point(160, 109);
            time.Size = new Size(290, 28);
            Controls.Add(time);
            AddLabel("Reason:", 156);
            reason.Multiline = true;
            reason.Location = new Point(160, 153);
            reason.Size = new Size(290, 56);
            reason.Text = Convert.ToString(request["Reason"]) ?? string.Empty;
            Controls.Add(reason);
            Button save = new Button { Text = "SAVE", Location = new Point(250, 230), Size = new Size(90, 34) };
            save.Click += Save;
            Button cancel = new Button { Text = "CANCEL", Location = new Point(360, 230), Size = new Size(90, 34), DialogResult = DialogResult.Cancel };
            Controls.Add(save);
            Controls.Add(cancel);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private void AddLabel(string text, int y)
        {
            Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(20, y + 3) });
        }

        private void Save(object? sender, EventArgs e)
        {
            try
            {
                if (!SmileDb.MettreAJourDemandeRendezVous(requestId, date.Value.Date,
                    time.Value.ToString("HH:mm"), reason.Text.Trim()))
                {
                    MessageBox.Show("This request no longer exists. Refresh the list.", "SMILE",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The appointment request could not be updated.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
