using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SMILE
{
    public partial class Form1 : Form
    {
        private Button btnAppointment = null!;
        private Button btnDiagnosis = null!;
        private Panel barreNav = null!;
        private Label logo = null!;
        private Label titre = null!;
        private Label slogan = null!;
        private Label[] liens = null!;
        private System.Windows.Forms.Timer animTimer = null!;
        private int decalageAnim = 130;

        private const int LargeurBouton = 210;
        private const int HauteurBouton = 54;
        private const int Espace = 30;
        private const int MargeBas = 150;

        private readonly Color Teal = Color.FromArgb(0, 125, 130);
        private readonly Color Rose = ColorTranslator.FromHtml("#F472B6");
        private readonly Color Bleu = ColorTranslator.FromHtml("#3B82F6");

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            AjouterNavigation();
            AjouterTitre();
            AjouterBoutons();

            this.Resize += (s, e) =>
            {
                PositionnerNavigation();
                PositionnerBoutons();
            };
            DemarrerAnimation();
        }

        // ---------- BARRE DE NAVIGATION ----------
        private void AjouterNavigation()
        {
            barreNav = new Panel();
            barreNav.Dock = DockStyle.Top;
            barreNav.Height = 50;
            barreNav.BackColor = Color.FromArgb(190, 255, 255, 255);

            logo = new Label();
            logo.Text = "SMILE";
            logo.AutoSize = true;
            logo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            logo.ForeColor = Teal;
            logo.BackColor = Color.Transparent;
            logo.Location = new Point(20, 10);
            barreNav.Controls.Add(logo);

            string[] noms = { "HOME", "TEAM", "CONTACT" };
            liens = new Label[noms.Length];

            for (int i = 0; i < noms.Length; i++)
            {
                Label lien = new Label();
                lien.Text = noms[i];
                lien.AutoSize = true;
                lien.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lien.BackColor = Color.Transparent;
                lien.Cursor = Cursors.Hand;

                Color normal = (i == 0) ? Bleu : Color.FromArgb(68, 68, 65);
                lien.ForeColor = normal;

                lien.MouseEnter += (s, e) => lien.ForeColor = Rose;
                lien.MouseLeave += (s, e) => lien.ForeColor = normal;

                string nom = noms[i];
                lien.Click += (s, e) =>
                    MessageBox.Show(nom + " page will open here.", "SMILE");

                liens[i] = lien;
                barreNav.Controls.Add(lien);
            }

            this.Controls.Add(barreNav);
            PositionnerNavigation();
        }

        private void PositionnerNavigation()
        {
            if (barreNav == null || liens == null) return;

            int x = barreNav.Width - 20;
            for (int i = liens.Length - 1; i >= 0; i--)
            {
                x -= liens[i].Width;
                liens[i].Location = new Point(x, (barreNav.Height - liens[i].Height) / 2);
                x -= 25;
            }
        }

        // ---------- TITRE ET SLOGAN ----------
        private void AjouterTitre()
        {
            titre = new Label();
            titre.Text = "Your smile, our passion.";
            titre.AutoSize = true;
            titre.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(0, 95, 100);
            titre.BackColor = Color.Transparent;
            titre.Location = new Point(40, 62);

            slogan = new Label();
            slogan.Text = "Gentle care for a brighter smile.";
            slogan.AutoSize = true;
            slogan.Font = new Font("Segoe UI", 10);
            slogan.ForeColor = Color.FromArgb(95, 94, 90);
            slogan.BackColor = Color.Transparent;
            slogan.Location = new Point(42, 100);

            this.Controls.Add(titre);
            this.Controls.Add(slogan);
            titre.BringToFront();
            slogan.BringToFront();
        }

        // ---------- BOUTONS ----------
        private void AjouterBoutons()
        {
            btnAppointment = CreerBouton(
                "TAKE APPOINTMENT",
                Rose,
                ColorTranslator.FromHtml("#EC4899"),
                ColorTranslator.FromHtml("#DB2777")
            );

            btnDiagnosis = CreerBouton(
                "DIAGNOSIS",
                Bleu,
                ColorTranslator.FromHtml("#2563EB"),
                ColorTranslator.FromHtml("#1D4ED8")
            );

            btnAppointment.Click += (s, e) =>
            {
                using (AppointmentForm f = new AppointmentForm())
                {
                    f.ShowDialog(this);
                }
            };

            btnDiagnosis.Click += (s, e) =>
            {
                using (DiagnosisForm f = new DiagnosisForm())
                {
                    f.ShowDialog(this);
                }
            };

            this.Controls.Add(btnAppointment);
            this.Controls.Add(btnDiagnosis);
            btnAppointment.BringToFront();
            btnDiagnosis.BringToFront();

            PositionnerBoutons();
        }

        private Button CreerBouton(string texte, Color fond, Color survol, Color clic)
        {
            Button bouton = new Button();

            bouton.Text = texte;
            bouton.Size = new Size(LargeurBouton, HauteurBouton);
            bouton.BackColor = fond;
            bouton.ForeColor = Color.White;
            bouton.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            bouton.FlatStyle = FlatStyle.Flat;
            bouton.FlatAppearance.BorderSize = 0;
            bouton.FlatAppearance.MouseOverBackColor = survol;
            bouton.FlatAppearance.MouseDownBackColor = clic;
            bouton.Cursor = Cursors.Hand;
            bouton.TabStop = false;

            ArrondirBouton(bouton, 27);
            return bouton;
        }

        private void ArrondirBouton(Button bouton, int rayon)
        {
            int d = rayon * 2;
            Rectangle r = new Rectangle(0, 0, bouton.Width, bouton.Height);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            bouton.Region = new Region(path);
        }

        private void PositionnerBoutons()
        {
            if (btnAppointment == null || btnDiagnosis == null) return;

            int total = LargeurBouton * 2 + Espace;
            int x = (this.ClientSize.Width - total) / 2;
            int y = this.ClientSize.Height - MargeBas + decalageAnim;

            btnAppointment.Location = new Point(x, y);
            btnDiagnosis.Location = new Point(x + LargeurBouton + Espace, y);
        }

        private void DemarrerAnimation()
        {
            animTimer = new System.Windows.Forms.Timer();
            animTimer.Interval = 15;
            animTimer.Tick += (s, e) =>
            {
                decalageAnim -= Math.Max(1, decalageAnim / 8);
                if (decalageAnim <= 0)
                {
                    decalageAnim = 0;
                    animTimer.Stop();
                }
                PositionnerBoutons();
            };
            animTimer.Start();
        }
    }
}