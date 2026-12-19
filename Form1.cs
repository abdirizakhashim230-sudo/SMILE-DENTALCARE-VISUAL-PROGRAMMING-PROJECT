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
        private Panel pagePanel = null!;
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
            BackgroundImage = FondAccueil.Charger();
            BackgroundImageLayout = ImageLayout.Stretch;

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
                lien.Tag = normal;

                lien.MouseEnter += (s, e) => lien.ForeColor = Rose;
                lien.MouseLeave += (s, e) => lien.ForeColor = (Color)lien.Tag!;

                int index = i;
                lien.Click += (s, e) => AfficherPage(index);

                liens[i] = lien;
                barreNav.Controls.Add(lien);
            }

            this.Controls.Add(barreNav);
            PositionnerNavigation();
        }

        // ---------- PAGES (HOME / TEAM / CONTACT) ----------
        private void AfficherPage(int index)
        {
            for (int i = 0; i < liens.Length; i++)
            {
                Color normal = (i == index) ? Bleu : Color.FromArgb(68, 68, 65);
                liens[i].ForeColor = normal;
                liens[i].Tag = normal;
            }

            bool accueil = index == 0;
            titre.Visible = accueil;
            slogan.Visible = accueil;
            btnAppointment.Visible = accueil;
            btnDiagnosis.Visible = accueil;

            if (pagePanel != null)
            {
                Controls.Remove(pagePanel);
                pagePanel.Dispose();
                pagePanel = null!;
            }
            if (accueil) return;

            pagePanel = new Panel();
            pagePanel.Dock = DockStyle.Fill;
            pagePanel.BackColor = Color.FromArgb(235, 255, 255, 255);
            pagePanel.AutoScroll = true;
            if (index == 1) ConstruireEquipe(pagePanel); else ConstruireContact(pagePanel);

            Controls.Add(pagePanel);
            pagePanel.BringToFront();
            barreNav.BringToFront();
        }

        private static Label CreerTexte(string texte, int taille, FontStyle style, Color couleur, int x, int y)
        {
            Label l = new Label();
            l.Text = texte;
            l.AutoSize = true;
            l.Font = new Font("Segoe UI", taille, style);
            l.ForeColor = couleur;
            l.BackColor = Color.Transparent;
            l.Location = new Point(x, y);
            return l;
        }

        private void ConstruireEquipe(Panel page)
        {
            page.Controls.Add(CreerTexte("Meet our team", 20, FontStyle.Bold, Color.FromArgb(0, 95, 100), 40, 70));
            page.Controls.Add(CreerTexte("Caring professionals dedicated to your smile.", 10,
                FontStyle.Regular, Color.FromArgb(95, 94, 90), 42, 110));

            string[,] membres =
            {
                { "Dr. Alex Morgan", "Lead Dentist" },
                { "Dr. Sara Benali", "Orthodontist" },
                { "Nora Haddad", "Dental Hygienist" },
                { "Yassine Amrani", "Receptionist" },
            };

            for (int i = 0; i < membres.GetLength(0); i++)
            {
                Panel carte = new Panel();
                carte.Size = new Size(210, 150);
                carte.BackColor = Color.White;
                carte.BorderStyle = BorderStyle.FixedSingle;
                carte.Location = new Point(40 + i * 230, 160);

                carte.Controls.Add(CreerTexte(membres[i, 0], 11, FontStyle.Bold, Color.FromArgb(11, 60, 125), 14, 40));
                carte.Controls.Add(CreerTexte(membres[i, 1], 10, FontStyle.Regular, Teal, 14, 72));
                page.Controls.Add(carte);
            }
        }

        private void ConstruireContact(Panel page)
        {
            page.Controls.Add(CreerTexte("Contact us", 20, FontStyle.Bold, Color.FromArgb(0, 95, 100), 40, 70));
            page.Controls.Add(CreerTexte("We would love to hear from you.", 10,
                FontStyle.Regular, Color.FromArgb(95, 94, 90), 42, 110));

            string[,] infos =
            {
                { "Address", "12 Smile Street, Your City" },
                { "Phone", "+000 000 000 000" },
                { "Email", "contact@smile-dental.example" },
                { "Opening hours", "Mon - Fri: 09:00 - 18:00   |   Sat: 09:00 - 13:00" },
            };

            for (int i = 0; i < infos.GetLength(0); i++)
            {
                int y = 160 + i * 62;
                page.Controls.Add(CreerTexte(infos[i, 0].ToUpper(), 9, FontStyle.Bold, Teal, 42, y));
                page.Controls.Add(CreerTexte(infos[i, 1], 12, FontStyle.Regular, Color.FromArgb(40, 40, 40), 42, y + 20));
            }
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