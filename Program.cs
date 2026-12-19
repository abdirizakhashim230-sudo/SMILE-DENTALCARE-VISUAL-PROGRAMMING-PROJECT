namespace SMILE
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Creation de la base de donnees au premier lancement
            try
            {
                SmileDb.Initialiser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message, "SMILE",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Page de connexion
            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
                Session.Courant = login.UtilisateurConnecte;
            }

            // Ouvre le tableau de bord correspondant au role connecte.
            Form tableauDeBord = Session.Courant?.Role == "Dentist"
                ? new DentistDashboardForm()
                : new Form1();
            Application.Run(tableauDeBord);
        }
    }
}