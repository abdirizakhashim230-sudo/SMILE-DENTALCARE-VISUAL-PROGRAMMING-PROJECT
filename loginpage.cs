using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SMILE
{
    public class LoginForm : Form
    {
        private const int LargeurFenetre = 960;
        private const int HauteurFenetre = 640;
        private const int LargeurCarte = 365;
        private const int HauteurCarte = 510;
        private const int Marge = 36;
        private const int MaxTentatives = 5;
        private const int SecondesBlocage = 30;

        private ChampSaisie champUser = null!;
        private ChampSaisie champMdp = null!;
        private CheckBox chkAfficher = null!;
        private Label lblErreur = null!;
        private Button btnConnexion = null!;
        private System.Windows.Forms.Timer? timerBlocage;

        private int tentatives = 0;
        private int secondesRestantes = 0;

        private readonly Color Marine = Color.FromArgb(11, 60, 125);
        private readonly Color Teal = Color.FromArgb(0, 125, 130);
        private readonly Color Bleu = ColorTranslator.FromHtml("#3B82F6");

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Utilisateur? UtilisateurConnecte { get; private set; }

        public LoginForm()
        {
            Text = "SMILE - Login";
            ClientSize = new Size(LargeurFenetre, HauteurFenetre);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10);

            BackgroundImage = ChargerFond();
            BackgroundImageLayout = ImageLayout.Stretch;

            Construire();

            AcceptButton = btnConnexion;   // la touche Entree valide
            FormClosed += (s, e) => timerBlocage?.Dispose();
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

            // ----- Carte en verre (a droite) -----
            Panel carte = new Panel();
            carte.Location = new Point(LargeurFenetre - 32 - LargeurCarte,
                                       (HauteurFenetre - HauteurCarte) / 2);
            carte.Size = new Size(LargeurCarte, HauteurCarte);
            carte.BackColor = Color.FromArgb(205, 255, 255, 255);
            carte.Region = new Region(Arrondi(new Rectangle(0, 0, carte.Width - 1, carte.Height - 1), 26));
            Controls.Add(carte);

            // ----- En-tete -----
            Label marque = new Label();
            marque.Text = "SMILE";
            marque.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            marque.ForeColor = Teal;
            marque.BackColor = Color.Transparent;
            marque.AutoSize = true;
            marque.Location = new Point(Marge, 22);
            carte.Controls.Add(marque);

            Label titre = new Label();
            titre.Text = "WELCOME";
            titre.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            titre.ForeColor = Marine;
            titre.BackColor = Color.Transparent;
            titre.AutoSize = true;
            titre.Location = new Point(Marge - 3, 42);
            carte.Controls.Add(titre);

            Label sousTitre = new Label();
            sousTitre.Text = "Sign in to continue.";
            sousTitre.Font = new Font("Segoe UI", 10);
            sousTitre.ForeColor = Color.FromArgb(95, 94, 90);
            sousTitre.BackColor = Color.Transparent;
            sousTitre.AutoSize = true;
            sousTitre.Location = new Point(Marge, 94);
            carte.Controls.Add(sousTitre);

            // ----- Champs -----
            AjouterLibelle(carte, "USERNAME:", 140);
            champUser = new ChampSaisie();
            champUser.Width = largeurInterne;
            champUser.Location = new Point(Marge, 164);
            carte.Controls.Add(champUser);

            AjouterLibelle(carte, "PASSWORD:", 218);
            champMdp = new ChampSaisie();
            champMdp.Masquer = true;
            champMdp.Width = largeurInterne;
            champMdp.Location = new Point(Marge, 242);
            carte.Controls.Add(champMdp);

            chkAfficher = new CheckBox();
            chkAfficher.Text = "Show password";
            chkAfficher.AutoSize = true;
            chkAfficher.Font = new Font("Segoe UI", 9.5f);
            chkAfficher.ForeColor = Marine;
            chkAfficher.BackColor = Color.Transparent;
            chkAfficher.Cursor = Cursors.Hand;
            chkAfficher.Location = new Point(Marge, 290);
            chkAfficher.CheckedChanged += (s, e) => champMdp.Masquer = !chkAfficher.Checked;
            carte.Controls.Add(chkAfficher);

            // ----- Message d'erreur -----
            lblErreur = new Label();
            lblErreur.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblErreur.ForeColor = Color.FromArgb(185, 28, 28);
            lblErreur.BackColor = Color.Transparent;
            lblErreur.AutoSize = false;
            lblErreur.Size = new Size(largeurInterne, 36);
            lblErreur.Location = new Point(Marge, 320);
            carte.Controls.Add(lblErreur);

            // ----- Bouton LOGIN -----
            btnConnexion = new Button();
            btnConnexion.Text = "LOGIN";
            btnConnexion.Size = new Size(largeurInterne, 54);
            btnConnexion.Location = new Point(Marge, 364);
            btnConnexion.BackColor = Bleu;
            btnConnexion.ForeColor = Color.White;
            btnConnexion.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnConnexion.FlatStyle = FlatStyle.Flat;
            btnConnexion.FlatAppearance.BorderSize = 0;
            btnConnexion.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2563EB");
            btnConnexion.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#1D4ED8");
            btnConnexion.Cursor = Cursors.Hand;
            btnConnexion.Region = new Region(Arrondi(new Rectangle(0, 0, btnConnexion.Width - 1, btnConnexion.Height - 1), 27));
            btnConnexion.Click += Connexion;
            carte.Controls.Add(btnConnexion);

            // ----- Comptes de demonstration -----
            Label aide = new Label();
            aide.Text = "Patient: patient / patient123  |  Dentist: dentist / dentist123";
            aide.Font = new Font("Segoe UI", 8.5f);
            aide.ForeColor = Color.FromArgb(95, 94, 90);
            aide.BackColor = Color.Transparent;
            aide.AutoSize = false;
            aide.TextAlign = ContentAlignment.MiddleCenter;
            aide.Size = new Size(largeurInterne, 20);
            aide.Location = new Point(Marge, 436);
            carte.Controls.Add(aide);

            // ----- Creation de compte patient -----
            LinkLabel lienInscription = new LinkLabel();
            lienInscription.Text = "New patient? Create an account";
            lienInscription.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lienInscription.LinkColor = Marine;
            lienInscription.ActiveLinkColor = Bleu;
            lienInscription.BackColor = Color.Transparent;
            lienInscription.AutoSize = false;
            lienInscription.TextAlign = ContentAlignment.MiddleCenter;
            lienInscription.Size = new Size(largeurInterne, 24);
            lienInscription.Location = new Point(Marge, 466);
            lienInscription.Cursor = Cursors.Hand;
            lienInscription.LinkClicked += (s, e) =>
            {
                using (RegisterForm f = new RegisterForm())
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                    {
                        champUser.Definir(f.UsernameCree);
                        champMdp.Vider();
                        champMdp.Focaliser();
                    }
                }
            };
            carte.Controls.Add(lienInscription);
        }

        private void AjouterLibelle(Panel parent, string texte, int y)
        {
            Label lbl = new Label();
            lbl.Text = texte;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = Marine;
            lbl.BackColor = Color.Transparent;
            lbl.Location = new Point(Marge, y);
            parent.Controls.Add(lbl);
        }

        // ---------- CONNEXION ----------
        private void Connexion(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            string utilisateur = champUser.Texte.Trim();
            string motDePasse = champMdp.Texte;

            // Validation des champs
            if (utilisateur.Length == 0 || motDePasse.Length == 0)
            {
                lblErreur.Text = "Enter your username and password.";
                return;
            }

            try
            {
                Utilisateur? trouve = SmileDb.Authentifier(utilisateur, motDePasse);

                if (trouve == null)
                {
                    tentatives++;
                    champMdp.Vider();
                    champMdp.Focaliser();

                    if (tentatives >= MaxTentatives)
                    {
                        Bloquer();
                        return;
                    }

                    lblErreur.Text = "Wrong username or password. " +
                                     (MaxTentatives - tentatives) + " attempt(s) left.";
                    return;
                }

                UtilisateurConnecte = trouve;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not reach the database.\n\n" + ex.Message,
                    "SMILE", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Blocage de 30 secondes apres 5 echecs
        private void Bloquer()
        {
            btnConnexion.Enabled = false;
            secondesRestantes = SecondesBlocage;
            lblErreur.Text = "Too many attempts. Wait " + secondesRestantes + " s.";

            if (timerBlocage == null)
            {
                timerBlocage = new System.Windows.Forms.Timer();
                timerBlocage.Interval = 1000;
                timerBlocage.Tick += (s, e) =>
                {
                    secondesRestantes--;
                    if (secondesRestantes <= 0)
                    {
                        timerBlocage!.Stop();
                        btnConnexion.Enabled = true;
                        tentatives = 0;
                        lblErreur.Text = "";
                    }
                    else
                    {
                        lblErreur.Text = "Too many attempts. Wait " + secondesRestantes + " s.";
                    }
                };
            }
            timerBlocage.Start();
        }

        internal static GraphicsPath Arrondi(Rectangle r, int rayon)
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

    // Champ de saisie arrondi (avec option mot de passe)
    internal class ChampSaisie : Panel
    {
        private readonly TextBox zone;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Texte
        {
            get { return zone.Text; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Masquer
        {
            get { return zone.UseSystemPasswordChar; }
            set { zone.UseSystemPasswordChar = value; }
        }

        public void Focaliser()
        {
            zone.Focus();
        }

        public void Vider()
        {
            zone.Clear();
        }

        public void Definir(string texte)
        {
            zone.Text = texte;
        }

        public ChampSaisie()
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
            zone.Location = new Point(13, (Height - zone.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath p = LoginForm.Arrondi(new Rectangle(0, 0, Width - 1, Height - 1), 14))
            using (SolidBrush fond = new SolidBrush(Color.White))
            using (Pen bord = new Pen(Color.FromArgb(185, 195, 215)))
            {
                e.Graphics.FillPath(fond, p);
                e.Graphics.DrawPath(bord, p);
            }
        }
    }
}