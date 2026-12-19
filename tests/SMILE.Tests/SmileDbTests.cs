using System.Data;
using Microsoft.Data.Sqlite;
using SMILE;

namespace SMILE.Tests
{
    // La base est partagee (chemin statique): ces tests ne tournent pas en parallele.
    [Collection("Database")]
    public class SmileDbTests : IDisposable
    {
        private readonly string dossier;

        public SmileDbTests()
        {
            dossier = Path.Combine(Path.GetTempPath(), "smile-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dossier);
            SmileDb.UtiliserFichier(Path.Combine(dossier, "smile.db"));
            SmileDb.Initialiser();
        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            try { Directory.Delete(dossier, true); } catch (IOException) { }
        }

        private static int NouvelleDemande(string nom = "Jane Doe", string tel = "0600000000") =>
            SmileDb.EnregistrerDemandeRendezVous(nom, tel, "1 Main St", "", null,
                DateTime.Today.AddDays(3), "10:00", "Check-up");

        // ----- Comptes -----

        [Theory]
        [InlineData("admin", "admin123", "Admin")]
        [InlineData("reception", "reception123", "Receptionist")]
        [InlineData("dentist", "dentist123", "Dentist")]
        [InlineData("patient", "patient123", "Patient")]
        public void DemoAccounts_CanLogIn(string user, string password, string role)
        {
            Utilisateur? u = SmileDb.Authentifier(user, password);
            Assert.NotNull(u);
            Assert.Equal(role, u!.Role);
        }

        [Fact]
        public void Login_IsCaseInsensitiveOnUsername()
        {
            Assert.NotNull(SmileDb.Authentifier("ADMIN", "admin123"));
        }

        [Fact]
        public void Login_FailsWithWrongPasswordOrUnknownUser()
        {
            Assert.Null(SmileDb.Authentifier("admin", "wrong"));
            Assert.Null(SmileDb.Authentifier("nobody", "admin123"));
        }

        [Fact]
        public void Register_CreatesPatientAccountThatCanLogIn()
        {
            Assert.Null(SmileDb.InscrirePatient("new.user", "password1", "New User"));

            Utilisateur? u = SmileDb.Authentifier("new.user", "password1");
            Assert.NotNull(u);
            Assert.Equal("Patient", u!.Role);
            Assert.Equal("New User", u.FullName);
        }

        [Fact]
        public void Register_RejectsDuplicateUsername_IgnoringCase()
        {
            Assert.NotNull(SmileDb.InscrirePatient("PATIENT", "password1", "Someone"));
        }

        [Theory]
        [InlineData("ab", "password1", "Name")]        // username too short
        [InlineData("bad name", "password1", "Name")]  // space in username
        [InlineData("okuser", "12345", "Name")]        // password too short
        [InlineData("okuser", "password1", "   ")]     // empty name
        public void Register_RejectsInvalidInput(string user, string password, string name)
        {
            Assert.NotNull(SmileDb.InscrirePatient(user, password, name));
            Assert.Null(SmileDb.Authentifier(user.Trim(), password));
        }

        // ----- Patients -----

        [Fact]
        public void AddPatient_RequiresNameAndPhone()
        {
            Assert.Throws<ArgumentException>(() => SmileDb.AjouterPatient("", "060", "", "", null));
            Assert.Throws<ArgumentException>(() => SmileDb.AjouterPatient("Jane", " ", "", "", null));
        }

        [Fact]
        public void AddUpdateDeletePatient_RoundTrip()
        {
            int id = SmileDb.AjouterPatient("Jane Doe", "0600000000", "Addr", "j@d.com", "1990-01-01");
            Assert.Single(SmileDb.ListerPatients().Rows);

            Assert.True(SmileDb.MettreAJourPatient(id, "Jane Smith", "0611111111", "New", "j@s.com", null));
            Assert.Equal("Jane Smith", SmileDb.ListerPatients().Rows[0]["Patient"]);

            Assert.True(SmileDb.SupprimerPatient(id));
            Assert.Empty(SmileDb.ListerPatients().Rows);
        }

        // ----- Demandes de rendez-vous -----

        [Fact]
        public void AppointmentRequest_StartsPending()
        {
            NouvelleDemande();
            DataTable t = SmileDb.ListerDemandesRendezVous();
            Assert.Single(t.Rows);
            Assert.Equal("Pending", t.Rows[0]["Status"].ToString());
        }

        [Fact]
        public void SamePatientNameAndPhone_ReusesPatientRecord()
        {
            NouvelleDemande("Jane Doe", "0600000000");
            NouvelleDemande("jane doe", "0600000000");

            Assert.Single(SmileDb.ListerPatients().Rows);
            Assert.Equal(2, SmileDb.ListerDemandesRendezVous().Rows.Count);
        }

        [Fact]
        public void DifferentPhone_CreatesNewPatient()
        {
            NouvelleDemande("Jane Doe", "0600000000");
            NouvelleDemande("Jane Doe", "0699999999");
            Assert.Equal(2, SmileDb.ListerPatients().Rows.Count);
        }

        [Fact]
        public void DeletingRequest_RemovesIt()
        {
            int id = NouvelleDemande();
            Assert.True(SmileDb.SupprimerDemandeRendezVous(id));
            Assert.Empty(SmileDb.ListerDemandesRendezVous().Rows);
            Assert.False(SmileDb.SupprimerDemandeRendezVous(id));
        }

        [Fact]
        public void DeletingPatient_AlsoRemovesTheirRequests()
        {
            NouvelleDemande();
            int patientId = Convert.ToInt32(SmileDb.ListerPatients().Rows[0]["Patient ID"]);
            SmileDb.SupprimerPatient(patientId);
            Assert.Empty(SmileDb.ListerDemandesRendezVous().Rows);
        }

        [Fact]
        public void Initialiser_CanRunTwiceWithoutDuplicatingAccounts()
        {
            SmileDb.Initialiser();
            using (SqliteConnection c = SmileDb.Ouvrir())
            using (SqliteCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users";
                Assert.Equal(4L, Convert.ToInt64(cmd.ExecuteScalar()));
            }
        }
    }
}
