using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SMILE
{
    internal enum TypeMaladie { Carie, Gingivite, Abces, Sensibilite }

    public class DiagnosisForm : Form
    {
        private const int LargeurFenetre = 1100;
        private const int HauteurFenetre = 680;
        private const int Marge = 28;

        private ComboBox cbType = null!;
        private ComboBox cbDepuis = null!;
        private ComboBox cbVisite = null!;
        private TrackBar tbDouleur = null!;
        private Label lblDouleur = null!;

        private CheckBox chkSaigne = null!;
        private CheckBox chkGencives = null!;
        private CheckBox chkHaleine = null!;
        private CheckBox chkGout = null!;
        private CheckBox chkFievre = null!;
        private CheckBox chkGonflement = null!;
        private CheckBox chkTrou = null!;
        private CheckBox chkSensible = null!;
        private CheckBox chkMordre = null!;

        private Panel carteDroite = null!;
        private Label lblPlaceholder = null!;
        private Label lblNote = null!;
        private Button btnRdv = null!;
        private List<LigneResultat> lignes = new List<LigneResultat>();

        private readonly Color Marine = Color.FromArgb(11, 60, 125);
        private readonly Color Bleu = ColorTranslator.FromHtml("#3B82F6");
        private readonly Color Rose = ColorTranslator.FromHtml("#F472B6");

        public DiagnosisForm()
        {
            Text = "SMILE - Diagnosis";
            ClientSize = new Size(LargeurFenetre, HauteurFenetre);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10);

            BackgroundImage = CreerFond();
            BackgroundImageLayout = ImageLayout.Stretch;

            Construire();
        }

        private Image CreerFond()
        {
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
            // =============== CARTE GAUCHE : QUESTIONS ===============
            int largeurG = 444;

            Panel carteGauche = CreerCarte(30, 30, 500, 620);
            Controls.Add(carteGauche);

            Label titre = new Label();
            titre.Text = "DIAGNOSIS";
            titre.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titre.ForeColor = Marine;
            titre.BackColor = Color.Transparent;
            titre.AutoSize = true;
            titre.Location = new Point(Marge - 2, 12);
            carteGauche.Controls.Add(titre);

            Label sousTitre = new Label();
            sousTitre.Text = "Answer the questions below.";
            sousTitre.Font = new Font("Segoe UI", 10);
            sousTitre.ForeColor = Color.FromArgb(95, 94, 90);
            sousTitre.BackColor = Color.Transparent;
            sousTitre.AutoSize = true;
            sousTitre.Location = new Point(Marge, 62);
            carteGauche.Controls.Add(sousTitre);

            AjouterLibelle(carteGauche, "TYPE OF PAIN", 96);
            cbType = CreerListe(largeurG, 118, new string[]
            {
                "No pain",
                "Sharp pain (sweet, hot or cold)",
                "Throbbing, constant pain",
                "Dull ache when chewing"
            });
            carteGauche.Controls.Add(cbType);

            lblDouleur = AjouterLibelle(carteGauche, "PAIN LEVEL: 0 / 10", 160);
            Panel zoneDouleur = new Panel();
            zoneDouleur.BackColor = Color.White;
            zoneDouleur.Size = new Size(largeurG, 40);
            zoneDouleur.Location = new Point(Marge, 182);
            zoneDouleur.Region = new Region(DiagUtil.Arrondi(new Rectangle(0, 0, zoneDouleur.Width - 1, zoneDouleur.Height - 1), 18));

            tbDouleur = new TrackBar();
            tbDouleur.Minimum = 0;
            tbDouleur.Maximum = 10;
            tbDouleur.Value = 0;
            tbDouleur.TickFrequency = 1;
            tbDouleur.AutoSize = false;
            tbDouleur.Size = new Size(largeurG - 28, 30);
            tbDouleur.Location = new Point(14, 5);
            tbDouleur.BackColor = Color.White;
            tbDouleur.Scroll += (s, e) =>
            {
                lblDouleur.Text = "PAIN LEVEL: " + tbDouleur.Value + " / 10";
            };
            zoneDouleur.Controls.Add(tbDouleur);
            carteGauche.Controls.Add(zoneDouleur);

            AjouterLibelle(carteGauche, "SINCE WHEN?", 232);
            cbDepuis = CreerListe(largeurG, 254, new string[]
            {
                "Since today",
                "2 to 3 days",
                "About a week",
                "More than a week"
            });
            carteGauche.Controls.Add(cbDepuis);

            AjouterLibelle(carteGauche, "LAST DENTIST VISIT", 296);
            cbVisite = CreerListe(largeurG, 318, new string[]
            {
                "Less than 6 months ago",
                "6 to 12 months ago",
                "More than a year ago"
            });
            carteGauche.Controls.Add(cbVisite);

            AjouterLibelle(carteGauche, "SYMPTOMS (CHECK ALL THAT APPLY)", 360);

            int x1 = Marge;
            int x2 = Marge + 222;
            chkSaigne = CreerCase(carteGauche, "Bleeding gums", x1, 386);
            chkGencives = CreerCase(carteGauche, "Red or swollen gums", x1, 414);
            chkHaleine = CreerCase(carteGauche, "Bad breath", x1, 442);
            chkGout = CreerCase(carteGauche, "Bad taste or pus", x1, 470);
            chkFievre = CreerCase(carteGauche, "Fever", x1, 498);
            chkGonflement = CreerCase(carteGauche, "Face swelling", x2, 386);
            chkTrou = CreerCase(carteGauche, "Visible hole or dark spot", x2, 414);
            chkSensible = CreerCase(carteGauche, "Sensitive to hot or cold", x2, 442);
            chkMordre = CreerCase(carteGauche, "Pain when biting", x2, 470);

            Button btnAnalyser = CreerBouton("ANALYZE", Bleu,
                ColorTranslator.FromHtml("#2563EB"),
                ColorTranslator.FromHtml("#1D4ED8"),
                new Point(Marge, 548), new Size(largeurG, 54), 27);
            btnAnalyser.Click += Analyser;
            carteGauche.Controls.Add(btnAnalyser);

            // =============== CARTE DROITE : RESULTATS ===============
            carteDroite = CreerCarte(560, 30, 510, 620);
            Controls.Add(carteDroite);

            Label titreR = new Label();
            titreR.Text = "RESULTS";
            titreR.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titreR.ForeColor = Marine;
            titreR.BackColor = Color.Transparent;
            titreR.AutoSize = true;
            titreR.Location = new Point(Marge - 2, 12);
            carteDroite.Controls.Add(titreR);

            Label sousTitreR = new Label();
            sousTitreR.Text = "Estimated likelihood based on your answers.";
            sousTitreR.Font = new Font("Segoe UI", 10);
            sousTitreR.ForeColor = Color.FromArgb(95, 94, 90);
            sousTitreR.BackColor = Color.Transparent;
            sousTitreR.AutoSize = true;
            sousTitreR.Location = new Point(Marge, 62);
            carteDroite.Controls.Add(sousTitreR);

            lblPlaceholder = new Label();
            lblPlaceholder.Text = "Fill in the form, then click ANALYZE.";
            lblPlaceholder.Font = new Font("Segoe UI", 12);
            lblPlaceholder.ForeColor = Color.FromArgb(95, 94, 90);
            lblPlaceholder.BackColor = Color.Transparent;
            lblPlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            lblPlaceholder.Size = new Size(454, 40);
            lblPlaceholder.Location = new Point(Marge, 280);
            carteDroite.Controls.Add(lblPlaceholder);

            lblNote = new Label();
            lblNote.Font = new Font("Segoe UI", 9);
            lblNote.BackColor = Color.Transparent;
            lblNote.AutoSize = false;
            lblNote.Size = new Size(454, 40);
            lblNote.Location = new Point(Marge, 514);
            lblNote.Visible = false;
            carteDroite.Controls.Add(lblNote);

            btnRdv = CreerBouton("BOOK AN APPOINTMENT", Rose,
                ColorTranslator.FromHtml("#EC4899"),
                ColorTranslator.FromHtml("#DB2777"),
                new Point(Marge, 560), new Size(454, 46), 23);
            btnRdv.Visible = false;
            btnRdv.Click += (s, e) =>
            {
                using (AppointmentForm f = new AppointmentForm())
                {
                    f.ShowDialog(this);
                }
            };
            carteDroite.Controls.Add(btnRdv);
        }

        // ---------- OUTILS D'INTERFACE ----------
        private Panel CreerCarte(int x, int y, int l, int h)
        {
            Panel carte = new Panel();
            carte.Location = new Point(x, y);
            carte.Size = new Size(l, h);
            carte.BackColor = Color.FromArgb(205, 255, 255, 255);
            carte.Region = new Region(DiagUtil.Arrondi(new Rectangle(0, 0, l - 1, h - 1), 26));
            return carte;
        }

        private Label AjouterLibelle(Panel parent, string texte, int y)
        {
            Label lbl = new Label();
            lbl.Text = texte;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = Marine;
            lbl.BackColor = Color.Transparent;
            lbl.Location = new Point(Marge, y);
            parent.Controls.Add(lbl);
            return lbl;
        }

        private ComboBox CreerListe(int largeur, int y, string[] elements)
        {
            ComboBox cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Font = new Font("Segoe UI", 11);
            cb.Items.AddRange(elements);
            cb.SelectedIndex = 0;
            cb.Width = largeur;
            cb.Location = new Point(Marge, y);
            return cb;
        }

        private CheckBox CreerCase(Panel parent, string texte, int x, int y)
        {
            CheckBox c = new CheckBox();
            c.Text = texte;
            c.AutoSize = true;
            c.Font = new Font("Segoe UI", 9.5f);
            c.ForeColor = Marine;
            c.BackColor = Color.Transparent;
            c.Cursor = Cursors.Hand;
            c.Location = new Point(x, y);
            parent.Controls.Add(c);
            return c;
        }

        private Button CreerBouton(string texte, Color fond, Color survol, Color clic,
                                   Point position, Size taille, int rayon)
        {
            Button b = new Button();
            b.Text = texte;
            b.Size = taille;
            b.Location = position;
            b.BackColor = fond;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = survol;
            b.FlatAppearance.MouseDownBackColor = clic;
            b.Cursor = Cursors.Hand;
            b.Region = new Region(DiagUtil.Arrondi(new Rectangle(0, 0, taille.Width - 1, taille.Height - 1), rayon));
            return b;
        }

        // ---------- CALCUL DES PROBABILITES ----------
        private List<(TypeMaladie Genre, string Nom, string Desc, int Pct)> Calculer()
        {
            int douleur = tbDouleur.Value;
            int type = cbType.SelectedIndex;
            int duree = cbDepuis.SelectedIndex;
            int visite = cbVisite.SelectedIndex;

            double carie = 0, gingivite = 0, abces = 0, sensibilite = 0;

            if (chkTrou.Checked) carie += 4;
            if (type == 1) { carie += 2; sensibilite += 3; }
            if (type == 2) { abces += 4; carie += 1; }
            if (type == 3) { carie += 1; abces += 1; }
            if (chkSensible.Checked) { sensibilite += 4; carie += 1; }
            if (chkMordre.Checked) { carie += 1; abces += 1; }

            if (chkSaigne.Checked) gingivite += 4;
            if (chkGencives.Checked) { gingivite += 3; abces += 1; }
            if (chkHaleine.Checked) { gingivite += 2; abces += 1; carie += 1; }

            if (chkGout.Checked) { abces += 4; gingivite += 1; }
            if (chkFievre.Checked) abces += 3;
            if (chkGonflement.Checked) abces += 3;

            if (douleur >= 7) abces += 2;
            else if (douleur >= 4) carie += 1;
            else if (douleur >= 1) sensibilite += 1;

            if (!chkTrou.Checked && chkSensible.Checked) sensibilite += 1;

            if (duree >= 2) { carie += 1; gingivite += 1; abces += 1; }
            if (visite == 2) { carie += 1; gingivite += 1; }

            double baseAutre = 3;
            double total = carie + gingivite + abces + sensibilite + baseAutre;

            var liste = new List<(TypeMaladie Genre, string Nom, string Desc, int Pct)>
            {
                (TypeMaladie.Carie, "Cavity (tooth decay)",
                    "A hole forms in the enamel of the tooth.",
                    (int)Math.Round(carie / total * 100)),
                (TypeMaladie.Gingivite, "Gingivitis",
                    "Gum inflammation, often from plaque build-up.",
                    (int)Math.Round(gingivite / total * 100)),
                (TypeMaladie.Abces, "Dental abscess",
                    "Infection with pus at the root or in the gum.",
                    (int)Math.Round(abces / total * 100)),
                (TypeMaladie.Sensibilite, "Tooth sensitivity",
                    "Exposed dentin reacts to hot, cold or sweet.",
                    (int)Math.Round(sensibilite / total * 100))
            };

            return liste.OrderByDescending(x => x.Pct).ToList();
        }

        private void Analyser(object? sender, EventArgs e)
        {
            foreach (LigneResultat l in lignes)
            {
                carteDroite.Controls.Remove(l);
                l.Dispose();
            }
            lignes.Clear();
            lblPlaceholder.Visible = false;

            var resultats = Calculer();

            for (int i = 0; i < resultats.Count; i++)
            {
                LigneResultat ligne = new LigneResultat();
                ligne.Genre = resultats[i].Genre;
                ligne.Nom = resultats[i].Nom;
                ligne.Description = resultats[i].Desc;
                ligne.Pourcentage = resultats[i].Pct;
                ligne.Premier = (i == 0 && resultats[i].Pct >= 15);
                ligne.Size = new Size(454, 96);
                ligne.Location = new Point(Marge, 96 + i * 104);
                carteDroite.Controls.Add(ligne);
                lignes.Add(ligne);
            }

            int pctAbces = resultats.First(x => x.Genre == TypeMaladie.Abces).Pct;
            bool infection = (chkFievre.Checked && chkGonflement.Checked) || pctAbces >= 35;

            if (infection)
            {
                lblNote.ForeColor = Color.FromArgb(185, 28, 28);
                lblNote.Text = "Warning: signs of infection. Contact a dentist today. " +
                               "If you have trouble breathing or swallowing, go to the emergency room.";
            }
            else if (resultats[0].Pct < 15)
            {
                lblNote.ForeColor = Color.FromArgb(95, 94, 90);
                lblNote.Text = "No clear sign of these 4 conditions. A routine check-up is still " +
                               "recommended. This is only an estimate, not a medical diagnosis.";
            }
            else
            {
                lblNote.ForeColor = Color.FromArgb(95, 94, 90);
                lblNote.Text = "This is only an estimate based on your answers, not a medical " +
                               "diagnosis. Only a dentist can confirm it.";
            }

            lblNote.Visible = true;
            btnRdv.Visible = true;
        }
    }

    // ===================== LIGNE DE RESULTAT =====================
    internal class LigneResultat : Panel
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public TypeMaladie Genre { get; set; }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Nom { get; set; } = "";

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Description { get; set; } = "";

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Pourcentage { get; set; }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Premier { get; set; }

        public LigneResultat()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color couleur;
            if (Pourcentage >= 50) couleur = Color.FromArgb(239, 68, 68);
            else if (Pourcentage >= 25) couleur = Color.FromArgb(245, 158, 11);
            else couleur = Color.FromArgb(59, 130, 246);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = DiagUtil.Arrondi(r, 16))
            using (SolidBrush fond = new SolidBrush(Color.White))
            using (Pen bord = new Pen(
                Premier ? Color.FromArgb(59, 130, 246) : Color.FromArgb(205, 212, 225),
                Premier ? 2f : 1f))
            {
                g.FillPath(fond, p);
                g.DrawPath(bord, p);
            }

            Icones.Dessiner(g, Genre, new Rectangle(14, 16, 64, 64));

            using (Font fNom = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (Font fPct = new Font("Segoe UI", 16f, FontStyle.Bold))
            using (Font fDesc = new Font("Segoe UI", 9f))
            using (SolidBrush marine = new SolidBrush(Color.FromArgb(11, 60, 125)))
            using (SolidBrush gris = new SolidBrush(Color.FromArgb(95, 94, 90)))
            using (SolidBrush pinceauPct = new SolidBrush(couleur))
            {
                g.DrawString(Nom, fNom, marine, 92, 12);

                string texte = Pourcentage + "%";
                SizeF taille = g.MeasureString(texte, fPct);
                g.DrawString(texte, fPct, pinceauPct, Width - 16 - taille.Width, 8);

                g.DrawString(Description, fDesc, gris, new RectangleF(92, 62, Width - 108, 28));
            }

            Rectangle piste = new Rectangle(92, 42, Width - 92 - 20, 12);
            using (GraphicsPath pPiste = DiagUtil.Arrondi(piste, 6))
            using (SolidBrush fondPiste = new SolidBrush(Color.FromArgb(228, 232, 240)))
            {
                g.FillPath(fondPiste, pPiste);
            }

            if (Pourcentage > 0)
            {
                int largeur = Math.Max(12, piste.Width * Pourcentage / 100);
                Rectangle rempli = new Rectangle(piste.X, piste.Y, largeur, piste.Height);
                using (GraphicsPath pRempli = DiagUtil.Arrondi(rempli, 6))
                using (SolidBrush pinceau = new SolidBrush(couleur))
                {
                    g.FillPath(pinceau, pRempli);
                }
            }
        }
    }

    // ===================== ICONES DESSINEES =====================
    internal static class Icones
    {
        public static void Dessiner(Graphics g, TypeMaladie genre, Rectangle r)
        {
            GraphicsState etat = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            g.ScaleTransform(r.Width / 100f, r.Height / 100f);

            using (SolidBrush pastille = new SolidBrush(Color.FromArgb(235, 242, 252)))
            {
                g.FillEllipse(pastille, 0, 0, 100, 100);
            }

            g.TranslateTransform(15, 12);
            g.ScaleTransform(0.7f, 0.7f);

            using (GraphicsPath dent = CheminDent())
            using (SolidBrush blanc = new SolidBrush(Color.White))
            using (Pen contour = new Pen(Color.FromArgb(120, 140, 175), 4f))
            {
                contour.LineJoin = LineJoin.Round;
                g.FillPath(blanc, dent);
                g.DrawPath(contour, dent);
            }

            switch (genre)
            {
                case TypeMaladie.Carie:
                    using (SolidBrush trou = new SolidBrush(Color.FromArgb(110, 70, 40)))
                    using (Pen fissure = new Pen(Color.FromArgb(110, 70, 40), 3f))
                    {
                        g.FillEllipse(trou, 38, 22, 24, 20);
                        g.DrawLine(fissure, 50, 22, 46, 14);
                        g.DrawLine(fissure, 60, 28, 68, 24);
                    }
                    break;

                case TypeMaladie.Gingivite:
                    using (SolidBrush gencive = new SolidBrush(Color.FromArgb(236, 120, 150)))
                    using (SolidBrush sang = new SolidBrush(Color.FromArgb(185, 28, 28)))
                    {
                        g.FillEllipse(gencive, 10, 48, 80, 22);
                        g.FillEllipse(sang, 42, 58, 7, 10);
                        g.FillEllipse(sang, 56, 62, 6, 9);
                    }
                    break;

                case TypeMaladie.Abces:
                    using (SolidBrush pus = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    using (Pen halo = new Pen(Color.FromArgb(220, 38, 38), 4f))
                    {
                        g.FillEllipse(pus, 40, 82, 20, 20);
                        g.DrawEllipse(halo, 40, 82, 20, 20);
                    }
                    break;

                case TypeMaladie.Sensibilite:
                    PointF[] eclair =
                    {
                        new PointF(56, 18), new PointF(40, 46), new PointF(50, 46),
                        new PointF(44, 74), new PointF(64, 40), new PointF(53, 40),
                        new PointF(60, 18)
                    };
                    using (SolidBrush orange = new SolidBrush(Color.FromArgb(249, 115, 22)))
                    {
                        g.FillPolygon(orange, eclair);
                    }
                    break;
            }

            g.Restore(etat);
        }

        private static GraphicsPath CheminDent()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddBezier(20f, 28f, 20f, 8f, 42f, 8f, 50f, 16f);
            p.AddBezier(50f, 16f, 58f, 8f, 80f, 8f, 80f, 28f);
            p.AddBezier(80f, 28f, 80f, 50f, 70f, 58f, 68f, 80f);
            p.AddBezier(68f, 80f, 66f, 96f, 56f, 96f, 54f, 76f);
            p.AddBezier(54f, 76f, 52f, 64f, 48f, 64f, 46f, 76f);
            p.AddBezier(46f, 76f, 44f, 96f, 34f, 96f, 32f, 80f);
            p.AddBezier(32f, 80f, 30f, 58f, 20f, 50f, 20f, 28f);
            p.CloseFigure();
            return p;
        }
    }

    // ===================== OUTIL COMMUN =====================
    internal static class DiagUtil
    {
        public static GraphicsPath Arrondi(Rectangle r, int rayon)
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
}