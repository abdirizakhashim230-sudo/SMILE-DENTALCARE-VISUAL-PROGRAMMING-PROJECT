using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace SMILE
{
    // Utilisateur connecte
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
    }

    // Utilisateur actuellement connecte (accessible partout)
    internal static class Session
    {
        public static Utilisateur? Courant { get; set; }
    }

    // Hachage des mots de passe (PBKDF2 + sel aleatoire)
    internal static class Securite
    {
        public static string Hacher(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                motDePasse, sel, 100000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(sel) + ":" + Convert.ToBase64String(hash);
        }

        public static bool Verifier(string motDePasse, string stocke)
        {
            string[] parties = stocke.Split(':');
            if (parties.Length != 2) return false;

            byte[] sel = Convert.FromBase64String(parties[0]);
            byte[] attendu = Convert.FromBase64String(parties[1]);
            byte[] calcule = Rfc2898DeriveBytes.Pbkdf2(
                motDePasse, sel, 100000, HashAlgorithmName.SHA256, attendu.Length);

            return CryptographicOperations.FixedTimeEquals(calcule, attendu);
        }
    }

    // Acces a la base de donnees SQLite
    internal static class SmileDb
    {
        private static string DossierDonnees = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SMILE");
        private static string CheminFichier = Path.Combine(DossierDonnees, "smile.db");

        // Utilise un autre fichier de base (tests automatiques)
        internal static void UtiliserFichier(string chemin)
        {
            CheminFichier = chemin;
            DossierDonnees = Path.GetDirectoryName(Path.GetFullPath(chemin))!;
        }

        public static string CheminBaseDeDonnees => CheminFichier;

        public static SqliteConnection Ouvrir()
        {
            Directory.CreateDirectory(DossierDonnees);
            SqliteConnection connexion = new SqliteConnection("Data Source=" + CheminFichier);
            connexion.Open();

            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return connexion;
        }

        // Cree les tables si elles n'existent pas, puis les comptes par defaut
        public static void Initialiser()
        {
            MigrerAncienneBase();

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Username      TEXT NOT NULL UNIQUE,
    PasswordHash  TEXT NOT NULL,
    FullName      TEXT NOT NULL,
    Role          TEXT NOT NULL CHECK (Role IN ('Admin','Dentist','Receptionist','Patient'))
);

CREATE TABLE IF NOT EXISTS Patients (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName   TEXT NOT NULL,
    Phone      TEXT NOT NULL,
    Address    TEXT,
    BirthDate  TEXT,
    CreatedAt  TEXT NOT NULL DEFAULT (datetime('now'))
);

CREATE TABLE IF NOT EXISTS Diagnoses (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    PatientId     INTEGER,
    Date          TEXT NOT NULL DEFAULT (datetime('now')),
    TopCondition  TEXT NOT NULL,
    Percentage    INTEGER NOT NULL,
    Notes         TEXT,
    FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS AppointmentRequests (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    PatientId         INTEGER NOT NULL,
    AppointmentDate   TEXT NOT NULL,
    AppointmentTime   TEXT NOT NULL,
    Reason            TEXT,
    Status            TEXT NOT NULL DEFAULT 'Pending',
    CreatedAt         TEXT NOT NULL DEFAULT (datetime('now')),
    ConfirmedDate     TEXT,
    ConfirmedTime     TEXT,
    StaffNotes        TEXT,
    FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE CASCADE
);";
                cmd.ExecuteNonQuery();
            }

            MigrerRolesUtilisateur();
            EnsurePatientEmailColumn();
            EnsureAppointmentRequestColumns();
            CreerComptesParDefaut();
        }

        private static void MigrerAncienneBase()
        {
            Directory.CreateDirectory(DossierDonnees);
            string ancienneBase = Path.Combine(AppContext.BaseDirectory, "smile.db");
            if (!File.Exists(CheminFichier) && File.Exists(ancienneBase))
            {
                File.Copy(ancienneBase, CheminFichier);
            }
        }

        private static void MigrerRolesUtilisateur()
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT sql FROM sqlite_master WHERE type = 'table' AND name = 'Users'";
                string? definition = Convert.ToString(cmd.ExecuteScalar());
                if (definition != null && definition.Contains("'Patient'", StringComparison.Ordinal))
                    return;

                cmd.CommandText = "PRAGMA foreign_keys = OFF";
                cmd.ExecuteNonQuery();
                try
                {
                    using (SqliteTransaction transaction = connexion.BeginTransaction())
                    using (SqliteCommand migration = connexion.CreateCommand())
                    {
                        migration.Transaction = transaction;
                        migration.CommandText = @"
CREATE TABLE Users_new (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Username      TEXT NOT NULL UNIQUE,
    PasswordHash  TEXT NOT NULL,
    FullName      TEXT NOT NULL,
    Role          TEXT NOT NULL CHECK (Role IN ('Admin','Dentist','Receptionist','Patient'))
);
INSERT INTO Users_new (Id, Username, PasswordHash, FullName, Role)
SELECT Id, Username, PasswordHash, FullName, Role FROM Users;
DROP TABLE Users;
ALTER TABLE Users_new RENAME TO Users;";
                        migration.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
                finally
                {
                    cmd.CommandText = "PRAGMA foreign_keys = ON";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void EnsurePatientEmailColumn()
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info(Patients)";
                bool emailColumnExists;

                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    emailColumnExists = false;
                    while (reader.Read())
                    {
                        if (reader.GetString(1).Equals("Email", StringComparison.OrdinalIgnoreCase))
                        {
                            emailColumnExists = true;
                            break;
                        }
                    }
                }

                if (!emailColumnExists)
                {
                    cmd.CommandText = "ALTER TABLE Patients ADD COLUMN Email TEXT";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureAppointmentRequestColumns()
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info(AppointmentRequests)";
                bool confirmedDateExists = false;
                bool confirmedTimeExists = false;
                bool staffNotesExists = false;

                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader.GetString(1);
                        if (columnName.Equals("ConfirmedDate", StringComparison.OrdinalIgnoreCase))
                            confirmedDateExists = true;
                        else if (columnName.Equals("ConfirmedTime", StringComparison.OrdinalIgnoreCase))
                            confirmedTimeExists = true;
                        else if (columnName.Equals("StaffNotes", StringComparison.OrdinalIgnoreCase))
                            staffNotesExists = true;
                    }
                }

                if (!confirmedDateExists)
                {
                    cmd.CommandText = "ALTER TABLE AppointmentRequests ADD COLUMN ConfirmedDate TEXT";
                    cmd.ExecuteNonQuery();
                }
                if (!confirmedTimeExists)
                {
                    cmd.CommandText = "ALTER TABLE AppointmentRequests ADD COLUMN ConfirmedTime TEXT";
                    cmd.ExecuteNonQuery();
                }
                if (!staffNotesExists)
                {
                    cmd.CommandText = "ALTER TABLE AppointmentRequests ADD COLUMN StaffNotes TEXT";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable ListerPatients()
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"
SELECT Id AS [Patient ID], FullName AS [Patient], Phone AS [Phone], Email AS [Email],
       Address AS [Address], BirthDate AS [Date of birth], CreatedAt AS [Created]
FROM Patients
ORDER BY FullName COLLATE NOCASE, Id";
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    DataTable patients = new DataTable();
                    patients.Load(reader);
                    return patients;
                }
            }
        }

        public static int AjouterPatient(string nom, string telephone, string adresse,
            string email, string? dateNaissance)
        {
            ValiderPatient(nom, telephone);

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Patients (FullName, Phone, Address, BirthDate, Email)
VALUES ($name, $phone, $address, $birthDate, $email);
SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$name", nom.Trim());
                cmd.Parameters.AddWithValue("$phone", telephone.Trim());
                cmd.Parameters.AddWithValue("$address", (object?)adresse?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("$birthDate", (object?)dateNaissance ?? DBNull.Value);
                cmd.Parameters.AddWithValue("$email", (object?)email?.Trim() ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static bool MettreAJourPatient(int patientId, string nom, string telephone,
            string adresse, string email, string? dateNaissance)
        {
            if (patientId <= 0) throw new ArgumentOutOfRangeException(nameof(patientId));
            ValiderPatient(nom, telephone);

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"
UPDATE Patients
SET FullName = $name, Phone = $phone, Address = $address,
    Email = $email, BirthDate = $birthDate
WHERE Id = $id";
                cmd.Parameters.AddWithValue("$name", nom.Trim());
                cmd.Parameters.AddWithValue("$phone", telephone.Trim());
                cmd.Parameters.AddWithValue("$address", string.IsNullOrWhiteSpace(adresse) ? DBNull.Value : adresse.Trim());
                cmd.Parameters.AddWithValue("$email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim());
                cmd.Parameters.AddWithValue("$birthDate", (object?)dateNaissance ?? DBNull.Value);
                cmd.Parameters.AddWithValue("$id", patientId);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool SupprimerPatient(int patientId)
        {
            if (patientId <= 0) throw new ArgumentOutOfRangeException(nameof(patientId));

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Patients WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", patientId);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool MettreAJourDemandeRendezVous(int requestId, DateTime dateRendezVous,
            string heure, string raison)
        {
            if (requestId <= 0) throw new ArgumentOutOfRangeException(nameof(requestId));
            if (!TimeSpan.TryParse(heure, out TimeSpan parsedTime) ||
                parsedTime < TimeSpan.Zero || parsedTime >= TimeSpan.FromDays(1))
                throw new ArgumentException("Enter a valid appointment time.", nameof(heure));

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteTransaction transaction = connexion.BeginTransaction())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = @"
UPDATE AppointmentRequests
SET AppointmentDate = $date,
    AppointmentTime = $time,
    ConfirmedDate = CASE WHEN Status = 'Confirmed' THEN $date ELSE ConfirmedDate END,
    ConfirmedTime = CASE WHEN Status = 'Confirmed' THEN $time ELSE ConfirmedTime END,
    Reason = $reason
WHERE Id = $id";
                cmd.Parameters.AddWithValue("$date", dateRendezVous.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$time", heure.Trim());
                cmd.Parameters.AddWithValue("$reason", string.IsNullOrWhiteSpace(raison) ? DBNull.Value : raison.Trim());
                cmd.Parameters.AddWithValue("$id", requestId);
                bool updated = cmd.ExecuteNonQuery() == 1;
                transaction.Commit();
                return updated;
            }
        }

        private static void ValiderPatient(string nom, string telephone)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Patient name is required.", nameof(nom));
            if (string.IsNullOrWhiteSpace(telephone))
                throw new ArgumentException("Patient phone number is required.", nameof(telephone));
        }

        public static int EnregistrerDemandeRendezVous(
            string nom, string telephone, string adresse, string email,
            string? dateNaissance, DateTime dateRendezVous, string heure, string raison)
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteTransaction transaction = connexion.BeginTransaction())
            {
                int patientId;
                using (SqliteCommand cmd = connexion.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText =
                        "SELECT Id FROM Patients WHERE FullName = $name COLLATE NOCASE " +
                        "AND Phone = $phone LIMIT 1";
                    cmd.Parameters.AddWithValue("$name", nom);
                    cmd.Parameters.AddWithValue("$phone", telephone);
                    object? existingId = cmd.ExecuteScalar();

                    if (existingId != null)
                    {
                        patientId = Convert.ToInt32(existingId);
                        cmd.Parameters.Clear();
                        cmd.CommandText =
                            "UPDATE Patients SET " +
                            "Address = CASE WHEN $address = '' THEN Address ELSE $address END, " +
                            "Email = CASE WHEN $email = '' THEN Email ELSE $email END, " +
                            "BirthDate = COALESCE($birthDate, BirthDate) WHERE Id = $id";
                        cmd.Parameters.AddWithValue("$address", adresse);
                        cmd.Parameters.AddWithValue("$email", email);
                        cmd.Parameters.AddWithValue("$birthDate", (object?)dateNaissance ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("$id", patientId);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText =
                            "INSERT INTO Patients (FullName, Phone, Address, BirthDate, Email) " +
                            "VALUES ($name, $phone, $address, $birthDate, $email); " +
                            "SELECT last_insert_rowid();";
                        cmd.Parameters.AddWithValue("$name", nom);
                        cmd.Parameters.AddWithValue("$phone", telephone);
                        cmd.Parameters.AddWithValue("$address", adresse);
                        cmd.Parameters.AddWithValue("$birthDate", (object?)dateNaissance ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("$email", email);
                        patientId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                using (SqliteCommand cmd = connexion.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText =
                        "INSERT INTO AppointmentRequests " +
                        "(PatientId, AppointmentDate, AppointmentTime, Reason) " +
                        "VALUES ($patientId, $date, $time, $reason); " +
                        "SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("$patientId", patientId);
                    cmd.Parameters.AddWithValue("$date", dateRendezVous.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("$time", heure);
                    cmd.Parameters.AddWithValue("$reason", string.IsNullOrWhiteSpace(raison)
                        ? DBNull.Value : raison);
                    int requestId = Convert.ToInt32(cmd.ExecuteScalar());
                    transaction.Commit();
                    return requestId;
                }
            }
        }

        public static DataTable ListerDemandesRendezVous()
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"
SELECT r.Id AS [Request ID], p.Id AS [Patient ID], p.FullName AS [Patient],
       p.Phone AS [Phone], p.Email AS [Email], p.Address AS [Address],
       p.BirthDate AS [Date of birth], r.AppointmentDate AS [Requested date],
       r.AppointmentTime AS [Requested time],
       r.ConfirmedDate AS [Confirmed date], r.ConfirmedTime AS [Confirmed time],
       r.Reason AS [Reason], r.StaffNotes AS [Dentist notes],
       COALESCE((SELECT d.TopCondition || ' (' || d.Percentage || '%)' FROM Diagnoses d
                 WHERE d.PatientId = p.Id ORDER BY d.Date DESC, d.Id DESC LIMIT 1),
                'No saved assessment') AS [Diagnosis assessment],
       r.Status AS [Status], r.CreatedAt AS [Submitted]
FROM AppointmentRequests r
JOIN Patients p ON p.Id = r.PatientId
ORDER BY r.CreatedAt DESC, r.Id DESC";
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);
                    return table;
                }
            }
        }

        public static bool MettreAJourStatutDemandeRendezVous(int requestId, string statut)
        {
            if (requestId <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestId));

            if (statut != "Pending" && statut != "Confirmed" &&
                statut != "Completed" && statut != "Cancelled")
                throw new ArgumentException("Unsupported appointment request status.", nameof(statut));

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE AppointmentRequests SET Status = $status WHERE Id = $id";
                cmd.Parameters.AddWithValue("$status", statut);
                cmd.Parameters.AddWithValue("$id", requestId);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool EnregistrerDecisionDemandeRendezVous(
            int requestId, string statut, DateTime? dateConfirmee, string? heureConfirmee, string notes)
        {
            if (requestId <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestId));

            if (statut != "Pending" && statut != "Confirmed" &&
                statut != "Completed" && statut != "Cancelled")
                throw new ArgumentException("Unsupported appointment request status.", nameof(statut));

            if (statut == "Confirmed" && (!dateConfirmee.HasValue || string.IsNullOrWhiteSpace(heureConfirmee)))
                throw new ArgumentException("A confirmed appointment requires a date and time.");

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"
UPDATE AppointmentRequests
SET Status = $status,
    ConfirmedDate = $date,
    ConfirmedTime = $time,
    StaffNotes = $notes
WHERE Id = $id";
                cmd.Parameters.AddWithValue("$status", statut);
                cmd.Parameters.AddWithValue("$date", dateConfirmee.HasValue
                    ? dateConfirmee.Value.ToString("yyyy-MM-dd") : DBNull.Value);
                cmd.Parameters.AddWithValue("$time", dateConfirmee.HasValue
                    ? (object?)heureConfirmee ?? DBNull.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("$notes", string.IsNullOrWhiteSpace(notes)
                    ? DBNull.Value : notes.Trim());
                cmd.Parameters.AddWithValue("$id", requestId);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool SupprimerDemandeRendezVous(int requestId)
        {
            if (requestId <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestId));

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM AppointmentRequests WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", requestId);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        private static void CreerComptesParDefaut()
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users";
                long nombre = Convert.ToInt64(cmd.ExecuteScalar());
                if (nombre == 0)
                {
                    AjouterUtilisateur("admin", "admin123", "Administrator", "Admin");
                    AjouterUtilisateur("reception", "reception123", "Receptionist", "Receptionist");
                }
            }

            AssurerCompteDemo("patient", "patient123", "Demo Patient", "Patient");
            AssurerCompteDemo("dentist", "dentist123", "Dr. Alex Morgan", "Dentist");
        }

        private static void AssurerCompteDemo(string username, string motDePasse, string nomComplet, string role)
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $username COLLATE NOCASE";
                cmd.Parameters.AddWithValue("$username", username);
                if (Convert.ToInt64(cmd.ExecuteScalar()) > 0) return;
            }

            AjouterUtilisateur(username, motDePasse, nomComplet, role);
        }

        public static void AjouterUtilisateur(string username, string motDePasse,
                                              string nomComplet, string role)
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Users (Username, PasswordHash, FullName, Role) " +
                    "VALUES ($u, $h, $n, $r)";
                cmd.Parameters.AddWithValue("$u", username);
                cmd.Parameters.AddWithValue("$h", Securite.Hacher(motDePasse));
                cmd.Parameters.AddWithValue("$n", nomComplet);
                cmd.Parameters.AddWithValue("$r", role);
                cmd.ExecuteNonQuery();
            }
        }

        // Valide les champs d'inscription. Retourne le message d'erreur, ou null si tout est correct.
        internal static string? ValiderInscription(string username, string motDePasse, string nomComplet)
        {
            if (string.IsNullOrWhiteSpace(nomComplet)) return "Enter your full name.";
            if (username.Length < 3) return "Username must be at least 3 characters.";
            foreach (char c in username)
                if (!char.IsLetterOrDigit(c) && c != '_' && c != '.')
                    return "Username can only contain letters, digits, '_' and '.'.";
            if (motDePasse.Length < 6) return "Password must be at least 6 characters.";
            return null;
        }

        // Cree un compte Patient. Retourne un message d'erreur, ou null si le compte est cree.
        public static string? InscrirePatient(string username, string motDePasse, string nomComplet)
        {
            username = username.Trim();
            nomComplet = nomComplet.Trim();

            string? erreur = ValiderInscription(username, motDePasse, nomComplet);
            if (erreur != null) return erreur;

            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $u COLLATE NOCASE";
                cmd.Parameters.AddWithValue("$u", username);
                if (Convert.ToInt64(cmd.ExecuteScalar()) > 0)
                    return "This username is already taken.";
            }

            AjouterUtilisateur(username, motDePasse, nomComplet, "Patient");
            return null;
        }

        // Retourne l'utilisateur si identifiants corrects, sinon null
        public static Utilisateur? Authentifier(string username, string motDePasse)
        {
            using (SqliteConnection connexion = Ouvrir())
            using (SqliteCommand cmd = connexion.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT Id, Username, PasswordHash, FullName, Role " +
                    "FROM Users WHERE Username = $u COLLATE NOCASE";
                cmd.Parameters.AddWithValue("$u", username);

                using (SqliteDataReader lecteur = cmd.ExecuteReader())
                {
                    if (!lecteur.Read()) return null;

                    string hash = lecteur.GetString(2);
                    if (!Securite.Verifier(motDePasse, hash)) return null;

                    return new Utilisateur
                    {
                        Id = lecteur.GetInt32(0),
                        Username = lecteur.GetString(1),
                        FullName = lecteur.GetString(3),
                        Role = lecteur.GetString(4)
                    };
                }
            }
        }
    }
}