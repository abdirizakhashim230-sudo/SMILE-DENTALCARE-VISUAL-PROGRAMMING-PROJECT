using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SMILE
{
    public class AppointmentForm : Form
    {
        private const int LargeurFenetre = 960;
        private const int HauteurFenetre = 820;
        private const int LargeurCarte = 420;
        private const int HauteurCarte = 760;
        private const int Marge = 36;

        private ChampArrondi champNom = null!;
        private ChampArrondi champAdresse = null!;
        private ChampArrondi champTel = null!;
        private ChampArrondi champEmail = null!;
        private ChampArrondi champRaison = null!;
        private DateTimePicker dtNaissance = null!;
        private DateTimePicker dtDate = null!;
        private DateTimePicker dtHeure = null!;

        private readonly Color Marine = Color.FromArgb(11, 60, 125);
        private readonly Color Rose = ColorTranslator.FromHtml("#E08FB5");

        public AppointmentForm()
        {
            Text = "SMILE - Take appointment";
            ClientSize = new Size(LargeurFenetre, HauteurFenetre);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10);

            BackgroundImage = ChargerFond();
            BackgroundImageLayout = ImageLayout.Stretch;

            Construire();
        }

        private Image ChargerFond()
        {
            Image? integre = FondImage.Charger();
            if (integre != null) return integre;

            Bitmap bmp = new Bitmap(LargeurFenetre, HauteurFenetre);
            using (Graphics g = Graphics.FromImage(bmp))
            using (LinearGradientBrush br = new LinearGradientBrush(
                new Rectangle(0, 0, LargeurFenetre, HauteurFenetre),
                ColorTranslator.FromHtml("#FBE6EA"),
                ColorTranslator.FromHtml("#B8D4EC"),
                45f))
            {
                g.FillRectangle(br, 0, 0, LargeurFenetre, HauteurFenetre);
            }
            return bmp;
        }

        private void Construire()
        {
            int largeurInterne = LargeurCarte - Marge * 2;

            // ----- Carte en verre (a gauche) -----
            Panel carte = new Panel();
            carte.Location = new Point(32, (HauteurFenetre - HauteurCarte) / 2);
            carte.Size = new Size(LargeurCarte, HauteurCarte);
            carte.BackColor = Color.FromArgb(205, 255, 255, 255);
            carte.Region = new Region(CheminArrondi(new Rectangle(0, 0, carte.Width - 1, carte.Height - 1), 26));
            Controls.Add(carte);

            // ----- Titre -----
            Label titre = new Label();
            titre.Text = "BOOK YOUR" + Environment.NewLine + "APPOINTMENT";
            titre.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titre.ForeColor = Marine;
            titre.BackColor = Color.Transparent;
            titre.AutoSize = true;
            titre.Location = new Point(Marge - 3, 14);
            carte.Controls.Add(titre);

            // ----- Patient details: name is the first field -----
            champNom = AjouterChamp(carte, "NAME AND SURNAME:", 120, largeurInterne);
            champAdresse = AjouterChamp(carte, "ADDRESS:", 188, largeurInterne);
            champTel = AjouterChamp(carte, "PHONE:", 252, largeurInterne);
            champEmail = AjouterChamp(carte, "EMAIL (OPTIONAL):", 316, largeurInterne);

            AjouterLibelle(carte, "DATE OF BIRTH (OPTIONAL):", Marge, 380);
            dtNaissance = new DateTimePicker();
            dtNaissance.Font = new Font("Segoe UI", 11);
            dtNaissance.Format = DateTimePickerFormat.Custom;
            dtNaissance.CustomFormat = "dd MMMM yyyy";
            dtNaissance.ShowCheckBox = true;
            dtNaissance.Checked = false;
            dtNaissance.MaxDate = DateTime.Today;
            dtNaissance.Value = DateTime.Today;
            dtNaissance.Width = largeurInterne;
            dtNaissance.Location = new Point(Marge, 404);
            carte.Controls.Add(dtNaissance);

            AjouterLibelle(carte, "PREFERRED APPOINTMENT DATE:", Marge, 444);
            dtDate = new DateTimePicker();
            dtDate.Font = new Font("Segoe UI", 11);
            dtDate.Format = DateTimePickerFormat.Custom;
            dtDate.CustomFormat = "dddd d MMMM yyyy";
            dtDate.MinDate = DateTime.Today;
            dtDate.Value = DateTime.Today.AddDays(1);
            dtDate.Width = largeurInterne;
            dtDate.Location = new Point(Marge, 468);
            carte.Controls.Add(dtDate);

            AjouterLibelle(carte, "PREFERRED TIME:", Marge, 508);
            dtHeure = new DateTimePicker();
            dtHeure.Font = new Font("Segoe UI", 11);
            dtHeure.Format = DateTimePickerFormat.Custom;
            dtHeure.CustomFormat = "HH:mm";
            dtHeure.ShowUpDown = true;
            dtHeure.Value = DateTime.Today.AddHours(9);
            dtHeure.Width = largeurInterne;
            dtHeure.Location = new Point(Marge, 532);
            carte.Controls.Add(dtHeure);

            champRaison = AjouterChamp(carte, "REASON FOR VISIT (OPTIONAL):", 572, largeurInterne);
            champRaison.Height = 54;
            champRaison.Multiline = true;

            // ----- Bouton CONFIRM -----
            Button btnConfirmer = new Button();
            btnConfirmer.Text = "CONFIRM REQUEST";
            btnConfirmer.Size = new Size(largeurInterne, 54);
            btnConfirmer.Location = new Point(Marge, 656);
            btnConfirmer.BackColor = Rose;
            btnConfirmer.ForeColor = Color.White;
            btnConfirmer.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnConfirmer.FlatStyle = FlatStyle.Flat;
            btnConfirmer.FlatAppearance.BorderSize = 0;
            btnConfirmer.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#D6739F");
            btnConfirmer.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#C45A8A");
            btnConfirmer.Cursor = Cursors.Hand;
            btnConfirmer.Region = new Region(CheminArrondi(new Rectangle(0, 0, btnConfirmer.Width - 1, btnConfirmer.Height - 1), 27));
            btnConfirmer.Click += Confirmer;
            carte.Controls.Add(btnConfirmer);

            champNom.Focaliser();
        }

        private void AjouterLibelle(Panel parent, string texte, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = texte;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = Marine;
            lbl.BackColor = Color.Transparent;
            lbl.Location = new Point(x, y);
            parent.Controls.Add(lbl);
        }

        private ChampArrondi AjouterChamp(Panel parent, string libelle, int y, int largeur)
        {
            AjouterLibelle(parent, libelle, Marge, y);

            ChampArrondi champ = new ChampArrondi();
            champ.Width = largeur;
            champ.Location = new Point(Marge, y + 24);
            parent.Controls.Add(champ);
            return champ;
        }

        private void Confirmer(object? sender, EventArgs e)
        {
            string nom = champNom.Texte.Trim();
            string adresse = champAdresse.Texte.Trim();
            string tel = champTel.Texte.Trim();

            if (nom.Length < 2)
            {
                MessageBox.Show("Enter your name and surname.", "SMILE");
                champNom.Focaliser();
                return;
            }

            if (adresse.Length < 3)
            {
                MessageBox.Show("Enter your address.", "SMILE");
                champAdresse.Focaliser();
                return;
            }

            if (tel.Count(char.IsDigit) < 8)
            {
                MessageBox.Show("Enter a valid phone number.", "SMILE");
                champTel.Focaliser();
                return;
            }

            string email = champEmail.Texte.Trim();
            if (email.Length > 0 && !System.Net.Mail.MailAddress.TryCreate(email, out _))
            {
                MessageBox.Show("Enter a valid email address, or leave it blank.", "SMILE");
                champEmail.Focaliser();
                return;
            }

            string? dateNaissance = dtNaissance.Checked
                ? dtNaissance.Value.ToString("yyyy-MM-dd")
                : null;

            try
            {
                int requestId = SmileDb.EnregistrerDemandeRendezVous(
                    nom, tel, adresse, email, dateNaissance, dtDate.Value,
                    dtHeure.Value.ToString("HH:mm"), champRaison.Texte.Trim());

                MessageBox.Show(
                    "Your appointment request has been saved. Reference: " + requestId +
                    "\n\nWe will contact you on " + tel + " to confirm.",
                    "Appointment request saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("The appointment could not be saved to the database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal static GraphicsPath CheminArrondi(Rectangle r, int rayon)
        {
            int d = rayon * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // Champ de texte aux coins arrondis
    internal class ChampArrondi : Panel
    {
        private TextBox zone;

        public string Texte
        {
            get { return zone.Text; }
        }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Multiline
        {
            get { return zone.Multiline; }
            set
            {
                zone.Multiline = value;
                OnResize(EventArgs.Empty);
            }
        }

        public void Focaliser()
        {
            zone.Focus();
        }

        public ChampArrondi()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;

            zone = new TextBox();
            zone.BorderStyle = BorderStyle.None;
            zone.Font = new Font("Segoe UI", 11);
            zone.BackColor = Color.White;
            Controls.Add(zone);

            Height = 38;
            Click += (s, e) => zone.Focus();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (zone == null) return;
            zone.Width = Width - 26;
            if (zone.Multiline)
            {
                zone.Height = Height - 12;
            }
            zone.Location = new Point(13, (Height - zone.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath p = AppointmentForm.CheminArrondi(new Rectangle(0, 0, Width - 1, Height - 1), 14))
            using (SolidBrush fond = new SolidBrush(Color.White))
            using (Pen bord = new Pen(Color.FromArgb(185, 195, 215)))
            {
                e.Graphics.FillPath(fond, p);
                e.Graphics.DrawPath(bord, p);
            }
        }
    }
}