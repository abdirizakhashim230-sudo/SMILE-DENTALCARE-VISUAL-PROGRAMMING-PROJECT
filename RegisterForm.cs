using System.Drawing;
using System.Windows.Forms;

namespace SMILE
{
    // Creation d'un compte Patient
    public class RegisterForm : Form
    {
        private readonly ChampSaisie champNom = new ChampSaisie();
        private readonly ChampSaisie champUser = new ChampSaisie();
        private readonly ChampSaisie champMdp = new ChampSaisie();
        private readonly ChampSaisie champMdp2 = new ChampSaisie();
        private readonly Label lblErreur = new Label();

        private readonly Color Marine = Color.FromArgb(11, 60, 125);
        private readonly Color Bleu = ColorTranslator.FromHtml("#3B82F6");

        public string UsernameCree { get; private set; } = "";

        public RegisterForm()
        {
            Text = "SMILE - Create account";
            ClientSize = new Size(380, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.White;

            const int marge = 30;
            int largeur = ClientSize.Width - marge * 2;

            Label titre = new Label
            {
                Text = "Create account",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Marine,
                AutoSize = true,
                Location = new Point(marge - 2, 20)
            };
            Controls.Add(titre);

            AjouterChamp("FULL NAME:", champNom, marge, 78, largeur);
            AjouterChamp("USERNAME:", champUser, marge, 152, largeur);
            AjouterChamp("PASSWORD (min. 6 characters):", champMdp, marge, 226, largeur);
            AjouterChamp("CONFIRM PASSWORD:", champMdp2, marge, 300, largeur);
            champMdp.Masquer = true;
            champMdp2.Masquer = true;

            lblErreur.ForeColor = Color.FromArgb(185, 28, 28);
            lblErreur.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblErreur.Size = new Size(largeur, 36);
            lblErreur.Location = new Point(marge, 366);
            Controls.Add(lblErreur);

            Button btnCreer = new Button
            {
                Text = "CREATE ACCOUNT",
                Size = new Size(largeur, 46),
                Location = new Point(marge, 408),
                BackColor = Bleu,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCreer.FlatAppearance.BorderSize = 0;
            btnCreer.Click += Creer;
            Controls.Add(btnCreer);

            Button btnAnnuler = new Button
            {
                Text = "Cancel",
                Size = new Size(largeur, 34),
                Location = new Point(marge, 464),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Marine,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;
            Controls.Add(btnAnnuler);

            AcceptButton = btnCreer;
            CancelButton = btnAnnuler;
        }

        private void AjouterChamp(string libelle, ChampSaisie champ, int x, int y, int largeur)
        {
            Controls.Add(new Label
            {
                Text = libelle,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Marine,
                Location = new Point(x, y)
            });
            champ.Width = largeur;
            champ.Location = new Point(x, y + 24);
            Controls.Add(champ);
        }

        private void Creer(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            if (champMdp.Texte != champMdp2.Texte)
            {
                lblErreur.Text = "Passwords do not match.";
                return;
            }

            try
            {
                string? erreur = SmileDb.InscrirePatient(
                    champUser.Texte, champMdp.Texte, champNom.Texte);
                if (erreur != null)
                {
                    lblErreur.Text = erreur;
                    return;
                }

                UsernameCree = champUser.Texte.Trim();
                MessageBox.Show("Account created. You can now sign in as \"" + UsernameCree + "\".",
                    "SMILE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The account could not be created.\n\n" + ex.Message,
                    "SMILE", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
