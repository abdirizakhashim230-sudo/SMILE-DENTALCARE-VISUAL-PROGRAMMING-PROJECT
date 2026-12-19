using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SMILE
{
    public class DentistDashboardForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblSummary = new Label();
        private readonly Label lblTotal = new Label();
        private readonly Label lblPending = new Label();
        private readonly Label lblConfirmed = new Label();
        private readonly Label lblPatients = new Label();
        private readonly Label lblWeek = new Label();
        private readonly Label lblScheduleTitle = new Label();
        private readonly DateTimePicker dtScheduleDate = new DateTimePicker();
        private bool updatingScheduleDate;
        private readonly TableLayoutPanel calendar = new TableLayoutPanel();
        private Panel calendarPanel = new Panel();
        private readonly FlowLayoutPanel upcomingList = new FlowLayoutPanel();
        private readonly TextBox txtSearch = new TextBox();
        private readonly TextBox txtPatientDetails = new TextBox();
        private readonly DateTimePicker dtAppointmentDate = new DateTimePicker();
        private readonly DateTimePicker dtAppointmentTime = new DateTimePicker();
        private readonly TextBox txtNotes = new TextBox();
        private DataTable demandes = new DataTable();
        private DateTime dateSelectionnee = DateTime.Today;
        private DateTime debutSemaine = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));

        public DentistDashboardForm()
        {
            Text = "SMILE - Dentist dashboard";
            ClientSize = new Size(1440, 900);
            MinimumSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            BackgroundImage = resources.GetObject("$this.BackgroundImage") as Image ?? FondImage.Charger();
            BackgroundImageLayout = ImageLayout.Stretch;

            Construire();
            ChargerDemandes();
        }

        private void Construire()
        {
            BackColor = Color.FromArgb(241, 245, 249);

            Panel entete = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.White,
                Padding = new Padding(26, 10, 22, 10)
            };
            Label titre = new Label
            {
                Text = "Dashboard",
                AutoSize = true,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 70),
                Location = new Point(24, 12)
            };
            entete.Controls.Add(titre);

            Label utilisateur = new Label
            {
                Text = "Welcome back, " + (Session.Courant?.FullName ?? "Dentist"),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(26, 46)
            };
            entete.Controls.Add(utilisateur);

            txtSearch.PlaceholderText = "Search patients, appointments...";
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.Size = new Size(300, 36);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(entete.Width - 430, 22);
            txtSearch.TextChanged += (s, e) =>
            {
                ApplySearch();
                ActualiserCalendrier();
                ActualiserUpcoming();
            };
            entete.Controls.Add(txtSearch);

            Button btnRefresh = CreerBouton("REFRESH", Color.FromArgb(0, 125, 130), 0, 0, 100);
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(entete.Width - 118, 20);
            btnRefresh.Click += (s, e) => ChargerDemandes();
            entete.Controls.Add(btnRefresh);

            FlowLayoutPanel cards = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 130,
                Padding = new Padding(18, 12, 18, 12),
                WrapContents = false,
                BackColor = Color.Transparent,
                AutoScroll = true
            };
            cards.Controls.Add(CreerCarteStatistique("APPOINTMENT REQUESTS", lblTotal, Color.FromArgb(0, 150, 145), "All patient requests"));
            cards.Controls.Add(CreerCarteStatistique("PATIENTS", lblPatients, Color.FromArgb(59, 130, 246), "Unique patients"));
            cards.Controls.Add(CreerCarteStatistique("PENDING", lblPending, Color.FromArgb(245, 158, 11), "Need your review"));
            cards.Controls.Add(CreerCarteStatistique("CONFIRMED", lblConfirmed, Color.FromArgb(34, 160, 100), "On your schedule"));

            TabControl tabs = new HiddenTabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Point(14, 6)
            };
            TabPage schedulePage = new TabPage("  WEEKLY SCHEDULE  ")
            {
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(12)
            };
            TabPage requestsPage = new TabPage("  APPOINTMENT REQUESTS  ")
            {
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(12)
            };
            tabs.TabPages.Add(schedulePage);
            tabs.TabPages.Add(requestsPage);

            Panel calendarHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                Padding = new Padding(16, 8, 12, 8)
            };
            lblScheduleTitle.Text = "Weekly schedule";
            lblScheduleTitle.AutoSize = true;
            lblScheduleTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblScheduleTitle.ForeColor = Color.FromArgb(35, 55, 70);
            lblScheduleTitle.Location = new Point(16, 16);
            calendarHeader.Controls.Add(lblScheduleTitle);

            FlowLayoutPanel weekControls = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 390,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 3, 0, 0),
                BackColor = Color.Transparent
            };
            Button btnNext = CreerBouton(">", Color.FromArgb(235, 243, 246), 0, 0, 36);
            btnNext.ForeColor = Color.FromArgb(0, 95, 100);
            btnNext.Click += (s, e) => NaviguerAuJour(dtScheduleDate.Value.AddDays(1));
            Button btnToday = CreerBouton("Today", Color.FromArgb(0, 125, 130), 0, 0, 68);
            btnToday.Click += (s, e) => NaviguerAuJour(DateTime.Today);
            Button btnPrevious = CreerBouton("<", Color.FromArgb(235, 243, 246), 0, 0, 36);
            btnPrevious.ForeColor = Color.FromArgb(0, 95, 100);
            btnPrevious.Click += (s, e) => NaviguerAuJour(dtScheduleDate.Value.AddDays(-1));

            dtScheduleDate.Format = DateTimePickerFormat.Custom;
            dtScheduleDate.CustomFormat = "ddd, dd MMM yyyy";
            dtScheduleDate.Width = 138;
            dtScheduleDate.Value = dateSelectionnee;
            dtScheduleDate.Margin = new Padding(6, 7, 6, 0);
            dtScheduleDate.ValueChanged += (s, e) =>
            {
                if (!updatingScheduleDate)
                    NaviguerAuJour(dtScheduleDate.Value);
            };

            lblWeek.AutoSize = true;
            lblWeek.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblWeek.ForeColor = Color.FromArgb(71, 85, 105);
            lblWeek.TextAlign = ContentAlignment.MiddleCenter;
            lblWeek.Margin = new Padding(6, 8, 6, 0);
            weekControls.Controls.Add(btnNext);
            weekControls.Controls.Add(btnToday);
            weekControls.Controls.Add(btnPrevious);
            weekControls.Controls.Add(dtScheduleDate);
            calendarHeader.Controls.Add(weekControls);

            calendar.Dock = DockStyle.Fill;
            calendar.BackColor = Color.White;
            calendar.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            calendar.ColumnCount = 8;
            calendar.RowCount = 10;
            calendar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            for (int i = 0; i < 7; i++)
                calendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857f));
            calendar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            for (int i = 0; i < 9; i++)
                calendar.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111f));

            calendarPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
            calendarPanel.Controls.Add(calendar);

            Panel upcomingPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14)
            };
            Label upcomingTitle = new Label
            {
                Text = "Upcoming visits",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 70)
            };
            upcomingList.Dock = DockStyle.Fill;
            upcomingList.FlowDirection = FlowDirection.TopDown;
            upcomingList.WrapContents = false;
            upcomingList.AutoScroll = true;
            upcomingList.BackColor = Color.White;
            upcomingPanel.Controls.Add(upcomingList);
            upcomingPanel.Controls.Add(upcomingTitle);

            TableLayoutPanel scheduleLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(4)
            };
            scheduleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73));
            scheduleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27));
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            scheduleLayout.Controls.Add(calendarHeader, 0, 0);
            scheduleLayout.SetColumnSpan(calendarHeader, 2);
            scheduleLayout.Controls.Add(calendarPanel, 0, 1);
            scheduleLayout.Controls.Add(upcomingPanel, 1, 1);
            schedulePage.Controls.Add(scheduleLayout);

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
            grid.SelectionChanged += SelectionChanged;

            Panel requestSummary = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Color.White };
            lblSummary.AutoSize = false;
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Padding = new Padding(10, 8, 0, 0);
            lblSummary.ForeColor = Color.FromArgb(35, 55, 60);
            requestSummary.Controls.Add(lblSummary);

            Panel detailsPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 225,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Label detailsTitle = new Label
            {
                Text = "PATIENT & REQUEST DETAILS",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 95, 100),
                Location = new Point(16, 8)
            };
            detailsPanel.Controls.Add(detailsTitle);

            txtPatientDetails.Multiline = true;
            txtPatientDetails.ReadOnly = true;
            txtPatientDetails.ScrollBars = ScrollBars.Vertical;
            txtPatientDetails.Location = new Point(16, 36);
            txtPatientDetails.Size = new Size(290, 160);
            txtPatientDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtPatientDetails.BackColor = Color.FromArgb(248, 250, 252);
            detailsPanel.Controls.Add(txtPatientDetails);

            Label lblDate = CreerLibelle("CONFIRMED DATE:", 330, 8);
            detailsPanel.Controls.Add(lblDate);
            dtAppointmentDate.Format = DateTimePickerFormat.Custom;
            dtAppointmentDate.CustomFormat = "dddd, dd MMMM yyyy";
            dtAppointmentDate.MinDate = DateTime.Today;
            dtAppointmentDate.Value = DateTime.Today;
            dtAppointmentDate.Location = new Point(330, 32);
            dtAppointmentDate.Width = 215;
            detailsPanel.Controls.Add(dtAppointmentDate);

            Label lblTime = CreerLibelle("CONFIRMED TIME:", 565, 8);
            detailsPanel.Controls.Add(lblTime);
            dtAppointmentTime.Format = DateTimePickerFormat.Custom;
            dtAppointmentTime.CustomFormat = "HH:mm";
            dtAppointmentTime.ShowUpDown = true;
            dtAppointmentTime.Value = DateTime.Today.AddHours(9);
            dtAppointmentTime.Location = new Point(565, 32);
            dtAppointmentTime.Width = 110;
            detailsPanel.Controls.Add(dtAppointmentTime);

            Label lblNotes = CreerLibelle("NOTES FOR THE PATIENT:", 330, 68);
            detailsPanel.Controls.Add(lblNotes);
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Location = new Point(330, 92);
            txtNotes.Size = new Size(500, 52);
            txtNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            detailsPanel.Controls.Add(txtNotes);

            Button btnApprove = CreerBouton("APPROVE & CONFIRM", Color.FromArgb(0, 125, 130), 330, 154, 180);
            btnApprove.Click += (s, e) => EnregistrerDecision("Confirmed");
            detailsPanel.Controls.Add(btnApprove);
            Button btnReject = CreerBouton("REJECT REQUEST", ColorTranslator.FromHtml("#E08FB5"), 520, 154, 160);
            btnReject.Click += RejeterDemande;
            detailsPanel.Controls.Add(btnReject);
            Button btnSaveNotes = CreerBouton("SAVE NOTES", ColorTranslator.FromHtml("#3B82F6"), 690, 154, 140);
            btnSaveNotes.Click += (s, e) => EnregistrerDecision(null);
            detailsPanel.Controls.Add(btnSaveNotes);

            requestsPage.Controls.Add(grid);
            requestsPage.Controls.Add(detailsPanel);
            requestsPage.Controls.Add(requestSummary);

            Panel contenu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(242, 246, 250),
                Padding = new Padding(0)
            };
            contenu.Controls.Add(tabs);
            contenu.Controls.Add(cards);
            contenu.Controls.Add(entete);

            Panel navigation = new Panel
            {
                Dock = DockStyle.Left,
                Width = 205,
                BackColor = Color.FromArgb(0, 112, 118),
                Padding = new Padding(14, 18, 14, 14)
            };
            Label logo = new Label
            {
                Text = "SMILE",
                Size = new Size(170, 52),
                Location = new Point(20, 22),
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            navigation.Controls.Add(logo);

            Label navCaption = new Label
            {
                Text = "WORKSPACE",
                Size = new Size(170, 30),
                Location = new Point(22, 94),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 224, 225),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            navigation.Controls.Add(navCaption);

            Button btnSchedule = CreerNavBouton("Weekly schedule", true);
            btnSchedule.Click += (s, e) => tabs.SelectedIndex = 0;
            navigation.Controls.Add(btnSchedule);
            Button btnRequests = CreerNavBouton("Appointment requests", false);
            btnRequests.Click += (s, e) => tabs.SelectedIndex = 1;
            navigation.Controls.Add(btnRequests);
            Button btnPatientRecords = CreerNavBouton("Patient records", false);
            btnPatientRecords.Location = new Point(14, 240);
            btnPatientRecords.Click += (s, e) =>
            {
                using (PatientRecordsForm form = new PatientRecordsForm())
                    form.ShowDialog(this);
                ChargerDemandes();
            };
            navigation.Controls.Add(btnPatientRecords);

            tabs.SelectedIndexChanged += (s, e) =>
            {
                btnSchedule.BackColor = tabs.SelectedIndex == 0
                    ? Color.FromArgb(0, 145, 151) : Color.Transparent;
                btnRequests.BackColor = tabs.SelectedIndex == 1
                    ? Color.FromArgb(0, 145, 151) : Color.Transparent;
            };

            Controls.Add(contenu);
            Controls.Add(navigation);
        }

        private static Button CreerNavBouton(string texte, bool selectionne)
        {
            return new Button
            {
                Text = "   " + texte,
                Location = texte == "Weekly schedule" ? new Point(14, 132) : new Point(14, 186),
                Size = new Size(177, 46),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = selectionne ? Color.FromArgb(0, 145, 151) : Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(0, 135, 141) },
                Cursor = Cursors.Hand
            };
        }

        private static Panel CreerCarteStatistique(string titre, Label valeur, Color accent, string legende)
        {
            Panel carte = new Panel
            {
                Width = 252,
                Height = 98,
                Margin = new Padding(8),
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Panel marque = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            carte.Controls.Add(marque);

            Label lblTitre = new Label
            {
                Text = titre,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(20, 12)
            };
            carte.Controls.Add(lblTitre);
            valeur.Text = "0";
            valeur.AutoSize = true;
            valeur.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            valeur.ForeColor = Color.FromArgb(30, 41, 59);
            valeur.Location = new Point(20, 34);
            carte.Controls.Add(valeur);
            Label lblLegende = new Label
            {
                Text = legende,
                AutoSize = true,
                Font = new Font("Segoe UI", 8),
                ForeColor = accent,
                Location = new Point(110, 53)
            };
            carte.Controls.Add(lblLegende);
            return carte;
        }

        private static Label CreerLibelle(string texte, int x, int y)
        {
            return new Label
            {
                Text = texte,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(11, 60, 125),
                Location = new Point(x, y)
            };
        }

        private static Button CreerBouton(string texte, Color couleur, int x, int y, int largeur)
        {
            return new Button
            {
                Text = texte,
                Size = new Size(largeur, 40),
                Location = new Point(x, y),
                BackColor = couleur,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void NaviguerAuJour(DateTime date)
        {
            dateSelectionnee = date.Date;
            debutSemaine = dateSelectionnee.AddDays(-(((int)dateSelectionnee.DayOfWeek + 6) % 7));

            updatingScheduleDate = true;
            dtScheduleDate.Value = dateSelectionnee;
            updatingScheduleDate = false;

            ActualiserCalendrier();
        }

        private void ActualiserCalendrier()
        {
            debutSemaine = dateSelectionnee.AddDays(-(((int)dateSelectionnee.DayOfWeek + 6) % 7));
            calendar.SuspendLayout();
            foreach (Control control in calendar.Controls.Cast<Control>().ToArray())
            {
                calendar.Controls.Remove(control);
                control.Dispose();
            }
            calendar.RowStyles.Clear();
            calendar.ColumnStyles.Clear();
            calendar.ColumnCount = 8;
            calendar.RowCount = 10;
            calendar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            for (int i = 0; i < 7; i++)
                calendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857f));
            calendar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            for (int i = 0; i < 9; i++)
                calendar.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111f));

            DateTime finSemaine = debutSemaine.AddDays(6);
            lblWeek.Text = debutSemaine.ToString("dd MMM", CultureInfo.InvariantCulture) +
                " - " + finSemaine.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
            lblScheduleTitle.Text = "Weekly schedule  ·  " +
                dateSelectionnee.ToString("ddd, dd MMM yyyy", CultureInfo.InvariantCulture);
            AddCalendarCell("TIME", 0, 0, true);

            for (int day = 0; day < 7; day++)
            {
                DateTime date = debutSemaine.AddDays(day);
                AddCalendarCell(date.ToString("ddd", CultureInfo.InvariantCulture).ToUpperInvariant() +
                    Environment.NewLine + date.ToString("dd MMM", CultureInfo.InvariantCulture), day + 1, 0,
                    date.Date == dateSelectionnee.Date);
                if (calendar.GetControlFromPosition(day + 1, 0) is Label dayHeader)
                {
                    dayHeader.Cursor = Cursors.Hand;
                    dayHeader.Click += (s, e) => NaviguerAuJour(date);
                }
            }

            for (int hour = 9; hour <= 17; hour++)
            {
                AddCalendarCell(DateTime.Today.AddHours(hour).ToString("h:mm tt", CultureInfo.InvariantCulture),
                    0, hour - 8, false);
                for (int day = 0; day < 7; day++)
                    AddCalendarCell(string.Empty, day + 1, hour - 8, false);
            }

            foreach (DataRow row in demandes.Rows)
            {
                if (Convert.ToString(row["Status"]) != "Confirmed" || !MatchesSearch(row)) continue;
                string dateText = Convert.ToString(row["Confirmed date"]) ?? string.Empty;
                string timeText = Convert.ToString(row["Confirmed time"]) ?? string.Empty;
                if (!DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.None,
                    out DateTime appointmentDate) || !TimeSpan.TryParse(timeText, out TimeSpan appointmentTime))
                    continue;
                int dayIndex = (appointmentDate.Date - debutSemaine.Date).Days;
                int hourIndex = appointmentTime.Hours - 8;
                if (dayIndex < 0 || dayIndex > 6 || hourIndex < 1 || hourIndex > 9) continue;

                string patient = Convert.ToString(row["Patient"]) ?? "Patient";
                string reason = Convert.ToString(row["Reason"]) ?? "Appointment";
                string display = appointmentTime.ToString(@"h\:mm", CultureInfo.InvariantCulture) + "  " + patient;
                if (!string.IsNullOrWhiteSpace(reason)) display += Environment.NewLine + reason;
                Control? slot = calendar.GetControlFromPosition(dayIndex + 1, hourIndex);
                if (slot is Panel appointmentSlot)
                {
                    appointmentSlot.Controls.Add(new Label
                    {
                        Text = display,
                        Dock = DockStyle.Top,
                        Height = 34,
                        BackColor = Color.FromArgb(224, 245, 242),
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        ForeColor = Color.FromArgb(0, 95, 100),
                        AutoEllipsis = true,
                        Padding = new Padding(4)
                    });
                }
            }

            calendar.ResumeLayout();
        }

        private void AddCalendarCell(string text, int column, int row, bool highlight)
        {
            if (string.IsNullOrEmpty(text) && row > 0)
            {
                calendar.Controls.Add(new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Padding = new Padding(2),
                    Margin = new Padding(0),
                    AutoScroll = true
                }, column, row);
                return;
            }

            Label cell = new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = highlight ? Color.FromArgb(0, 125, 130) : Color.White,
                ForeColor = highlight ? Color.White : Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.5f, highlight ? FontStyle.Bold : FontStyle.Regular),
                Margin = new Padding(0),
                AutoEllipsis = true
            };
            calendar.Controls.Add(cell, column, row);
        }

        private void ChargerDemandes()
        {
            try
            {
                demandes = SmileDb.ListerDemandesRendezVous();
                ApplySearch();
                string[] hiddenColumns =
                {
                    "Request ID", "Patient ID", "Email", "Address", "Date of birth", "Reason",
                    "Diagnosis assessment", "Confirmed date", "Confirmed time",
                    "Dentist notes", "Submitted"
                };
                foreach (string columnName in hiddenColumns)
                {
                    DataGridViewColumn? column = grid.Columns[columnName];
                    if (column != null) column.Visible = false;
                }

                int pending = demandes.Select("[Status] = 'Pending'").Length;
                int confirmed = demandes.Select("[Status] = 'Confirmed'").Length;
                int cancelled = demandes.Select("[Status] = 'Cancelled'").Length;
                lblSummary.Text = "TOTAL REQUESTS: " + demandes.Rows.Count +
                    "     PENDING: " + pending + "     CONFIRMED: " + confirmed +
                    "     REJECTED: " + cancelled;
                lblTotal.Text = demandes.Rows.Count.ToString(CultureInfo.InvariantCulture);
                lblPending.Text = pending.ToString(CultureInfo.InvariantCulture);
                lblConfirmed.Text = confirmed.ToString(CultureInfo.InvariantCulture);
                lblPatients.Text = demandes.AsEnumerable()
                    .Select(row => Convert.ToString(row["Patient"]))
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count().ToString(CultureInfo.InvariantCulture);
                ActualiserCalendrier();
                ActualiserUpcoming();

                if (demandes.Rows.Count == 0)
                    txtPatientDetails.Text = "No appointment requests have been submitted yet.";
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Appointment requests could not be loaded from SQLite.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblSummary.Text = "Database error. Check the message above.";
            }
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim();
            DataTable visibleRows = demandes.Clone();
            foreach (DataRow row in demandes.Rows)
            {
                bool matches = search.Length == 0 || row.ItemArray.Any(value =>
                    Convert.ToString(value)?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
                if (matches) visibleRows.ImportRow(row);
            }

            grid.DataSource = visibleRows;
            string[] hiddenColumns =
            {
                "Request ID", "Patient ID", "Email", "Address", "Date of birth", "Reason",
                "Diagnosis assessment", "Confirmed date", "Confirmed time",
                "Dentist notes", "Submitted"
            };
            foreach (string columnName in hiddenColumns)
            {
                DataGridViewColumn? column = grid.Columns[columnName];
                if (column != null) column.Visible = false;
            }
        }

        private bool MatchesSearch(DataRow row)
        {
            string search = txtSearch.Text.Trim();
            return search.Length == 0 ||
                new[] { "Patient", "Phone", "Email", "Reason", "Status" }
                    .Any(column => Convert.ToString(row[column])?.IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void ActualiserUpcoming()
        {
            upcomingList.SuspendLayout();
            upcomingList.Controls.Clear();
            var upcoming = demandes.AsEnumerable()
                .Where(row => MatchesSearch(row))
                .Select(row => new
                {
                    Row = row,
                    Status = Convert.ToString(row["Status"]) ?? string.Empty,
                    DateText = Convert.ToString(row["Confirmed date"]) ?? string.Empty,
                    TimeText = Convert.ToString(row["Confirmed time"]) ?? string.Empty,
                    RequestedDate = Convert.ToString(row["Requested date"]) ?? string.Empty,
                    RequestedTime = Convert.ToString(row["Requested time"]) ?? string.Empty
                })
                .Where(item => item.Status == "Confirmed" || item.Status == "Pending")
                .Select(item => new
                {
                    item.Row,
                    item.Status,
                    Date = DateTime.TryParse(item.Status == "Confirmed" ? item.DateText : item.RequestedDate,
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate)
                        ? parsedDate.Date : DateTime.MaxValue,
                    Time = item.Status == "Confirmed" ? item.TimeText : item.RequestedTime
                })
                .Where(item => item.Date >= DateTime.Today)
                .OrderBy(item => item.Date)
                .ThenBy(item => item.Time)
                .Take(10)
                .ToList();

            if (upcoming.Count == 0)
            {
                upcomingList.Controls.Add(new Label
                {
                    Text = "No upcoming appointments yet.\nConfirmed visits will appear here.",
                    Width = 260,
                    Height = 62,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Padding = new Padding(6)
                });
            }

            foreach (var item in upcoming)
            {
                string patient = Convert.ToString(item.Row["Patient"]) ?? "Patient";
                Panel card = new Panel
                {
                    Width = 260,
                    Height = 76,
                    Margin = new Padding(2, 4, 2, 5),
                    BackColor = item.Status == "Confirmed"
                        ? Color.FromArgb(235, 248, 246) : Color.FromArgb(255, 248, 235),
                    Padding = new Padding(8),
                    Cursor = Cursors.Hand
                };
                Label patientLabel = new Label
                {
                    Text = patient,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(35, 55, 70),
                    Location = new Point(9, 8)
                };
                Label dateLabel = new Label
                {
                    Text = item.Date == DateTime.MaxValue ? "Date not set" :
                        item.Date.ToString("ddd, dd MMM", CultureInfo.InvariantCulture) +
                        (string.IsNullOrWhiteSpace(item.Time) ? string.Empty : "  ·  " + item.Time),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Location = new Point(9, 32)
                };
                Label statusLabel = new Label
                {
                    Text = item.Status.ToUpperInvariant(),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    ForeColor = item.Status == "Confirmed"
                        ? Color.FromArgb(0, 112, 98) : Color.FromArgb(180, 110, 0),
                    Location = new Point(9, 54)
                };
                card.Controls.Add(patientLabel);
                card.Controls.Add(dateLabel);
                card.Controls.Add(statusLabel);
                EventHandler openRequest = (s, e) =>
                {
                    Control? parent = upcomingList.Parent;
                    while (parent != null && !(parent is TabPage)) parent = parent.Parent;
                    if (parent?.Parent is TabControl tabControl) tabControl.SelectedIndex = 1;
                    int requestId = Convert.ToInt32(item.Row["Request ID"]);
                    foreach (DataGridViewRow gridRow in grid.Rows)
                    {
                        if (Convert.ToInt32(gridRow.Cells["Request ID"].Value) == requestId)
                        {
                            grid.CurrentCell = gridRow.Cells["Patient"];
                            gridRow.Selected = true;
                            break;
                        }
                    }
                };
                card.Click += openRequest;
                patientLabel.Click += openRequest;
                dateLabel.Click += openRequest;
                statusLabel.Click += openRequest;
                upcomingList.Controls.Add(card);
            }

            upcomingList.ResumeLayout();
        }

        private void SelectionChanged(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("Request ID"))
            {
                txtPatientDetails.Clear();
                txtNotes.Clear();
                return;
            }

            string Cell(string columnName)
            {
                return grid.Columns.Contains(columnName)
                    ? Convert.ToString(grid.CurrentRow.Cells[columnName].Value) ?? string.Empty
                    : string.Empty;
            }

            txtPatientDetails.Text =
                "Patient: " + Cell("Patient") + Environment.NewLine +
                "Phone: " + Cell("Phone") + Environment.NewLine +
                "Email: " + Cell("Email") + Environment.NewLine +
                "Address: " + Cell("Address") + Environment.NewLine +
                "Date of birth: " + Cell("Date of birth") + Environment.NewLine +
                "Requested: " + Cell("Requested date") + " at " + Cell("Requested time") +
                Environment.NewLine + "Reason: " + Cell("Reason") + Environment.NewLine +
                "Assessment: " + Cell("Diagnosis assessment");

            string confirmedDate = Cell("Confirmed date");
            if (DateTime.TryParse(confirmedDate, CultureInfo.InvariantCulture, DateTimeStyles.None,
                out DateTime parsedDate) && parsedDate.Date >= DateTime.Today)
            {
                dtAppointmentDate.Value = parsedDate.Date;
            }
            else if (DateTime.TryParse(Cell("Requested date"), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime requestedDate) && requestedDate.Date >= DateTime.Today)
            {
                dtAppointmentDate.Value = requestedDate.Date;
            }
            else
            {
                dtAppointmentDate.Value = DateTime.Today;
            }

            string time = Cell("Confirmed time");
            if (string.IsNullOrWhiteSpace(time)) time = Cell("Requested time");
            if (TimeSpan.TryParse(time, CultureInfo.InvariantCulture, out TimeSpan parsedTime))
                dtAppointmentTime.Value = DateTime.Today.Add(parsedTime);
            else
                dtAppointmentTime.Value = DateTime.Today.AddHours(9);

            txtNotes.Text = Cell("Dentist notes");
        }

        private int? SelectedRequestId()
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("Request ID")) return null;
            return int.TryParse(Convert.ToString(grid.CurrentRow.Cells["Request ID"].Value),
                out int requestId) ? requestId : null;
        }

        private void RejeterDemande(object? sender, EventArgs e)
        {
            if (!SelectedRequestId().HasValue)
            {
                MessageBox.Show("Select an appointment request first.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Reject this appointment request?", "Confirm rejection",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            EnregistrerDecision("Cancelled");
        }

        private void EnregistrerDecision(string? statut)
        {
            int? requestId = SelectedRequestId();
            if (!requestId.HasValue)
            {
                MessageBox.Show("Select an appointment request first.", "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string decision = statut ?? Convert.ToString(grid.CurrentRow!.Cells["Status"].Value) ?? "Pending";
            DateTime? dateConfirmee = decision == "Confirmed" ? dtAppointmentDate.Value.Date : null;
            string? heureConfirmee = decision == "Confirmed" ? dtAppointmentTime.Value.ToString("HH:mm") : null;

            try
            {
                if (!SmileDb.EnregistrerDecisionDemandeRendezVous(
                    requestId.Value, decision, dateConfirmee, heureConfirmee, txtNotes.Text))
                {
                    MessageBox.Show("This request no longer exists. Refresh the list.", "SMILE",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ChargerDemandes();
                    return;
                }

                ChargerDemandes();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The appointment decision could not be saved.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    internal sealed class HiddenTabControl : TabControl
    {
        public HiddenTabControl()
        {
            Appearance = TabAppearance.FlatButtons;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(0, 1);
        }
    }
}
