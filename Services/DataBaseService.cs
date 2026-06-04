using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace PharmaStock_1._0.Services
{
    public class DatabaseService
    {
        // Instance partagée : évite de ré-initialiser la base dans chaque ViewModel.
        private static DatabaseService? _default;
        public static DatabaseService Default => _default ??= new DatabaseService();

        private readonly string _connectionString = "Data Source=pharmacie.db";

        public DatabaseService()
        {
            InitializeDatabase();
            EnsureSchema();
            SeedIfEmpty();
            SeedAdminIfEmpty();
        }

        public void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS Commande (
                    id_commande INTEGER PRIMARY KEY AUTOINCREMENT,
                    date_commande TEXT NOT NULL,
                    date_livraison TEXT );

                CREATE TABLE IF NOT EXISTS Utilisateur (
                    id_utilisateur INTEGER PRIMARY KEY AUTOINCREMENT,
                    nom TEXT NOT NULL,
                    contact TEXT,
                    email TEXT,
                    role TEXT );

                CREATE TABLE IF NOT EXISTS Medicament (
                    id_medicament INTEGER PRIMARY KEY AUTOINCREMENT,
                    nom TEXT NOT NULL UNIQUE,
                    stock INTEGER NOT NULL,
                    seuil INTEGER NOT NULL,
                    description TEXT );

                CREATE TABLE IF NOT EXISTS Fournisseur (
                    id_fournisseur INTEGER PRIMARY KEY AUTOINCREMENT,
                    nom TEXT NOT NULL,
                    contact TEXT,
                    email TEXT );

                CREATE TABLE IF NOT EXISTS Jour (
                    id_jour INTEGER PRIMARY KEY AUTOINCREMENT,
                    date TEXT NOT NULL );

                CREATE TABLE IF NOT EXISTS Appartenir (
                    id_commande INTEGER,
                    id_medicament INTEGER,
                    PRIMARY KEY (id_commande, id_medicament),
                    FOREIGN KEY (id_commande) REFERENCES Commande(id_commande) ON DELETE CASCADE,
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE );

                CREATE TABLE IF NOT EXISTS Fournir (
                    id_fournisseur INTEGER,
                    id_medicament INTEGER,
                    PRIMARY KEY (id_fournisseur, id_medicament),
                    FOREIGN KEY (id_fournisseur) REFERENCES Fournisseur(id_fournisseur) ON DELETE CASCADE,
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE );

                CREATE TABLE IF NOT EXISTS Ajouter (
                    id_utilisateur INTEGER,
                    id_medicament INTEGER,
                    PRIMARY KEY (id_utilisateur, id_medicament),
                    FOREIGN KEY (id_utilisateur) REFERENCES Utilisateur(id_utilisateur) ON DELETE CASCADE,
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE );

                CREATE TABLE IF NOT EXISTS Vendre (
                    id_medicament INTEGER,
                    id_jour INTEGER,
                    quantite INTEGER NOT NULL,
                    PRIMARY KEY (id_medicament, id_jour),
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE,
                    FOREIGN KEY (id_jour) REFERENCES Jour(id_jour) ON DELETE CASCADE );

                CREATE TABLE IF NOT EXISTS Mouvement (
                    id_mouvement INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_medicament INTEGER,
                    nom TEXT NOT NULL,
                    type TEXT NOT NULL,
                    quantite INTEGER NOT NULL,
                    stock_resultant INTEGER NOT NULL,
                    date TEXT NOT NULL,
                    note TEXT );
            ";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Migration légère : ajoute les colonnes manquantes si la base livrée
        /// provient d'une version antérieure du schéma.
        /// </summary>
        private void EnsureSchema()
        {
            EnsureColumn("Medicament", "seuil", "INTEGER NOT NULL DEFAULT 0");
            EnsureColumn("Medicament", "description", "TEXT");
            EnsureColumn("Medicament", "date_peremption", "TEXT");
            EnsureColumn("Utilisateur", "mot_de_passe", "TEXT");
            EnsureColumn("Mouvement", "utilisateur", "TEXT");
        }

        private void EnsureColumn(string table, string column, string definition)
        {
            using var connection = GetConnection();

            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var info = connection.CreateCommand())
            {
                info.CommandText = $"PRAGMA table_info({table})";
                using var reader = info.ExecuteReader();
                while (reader.Read())
                    existing.Add(reader.GetString(1)); // colonne "name"
            }

            if (!existing.Contains(column))
            {
                using var alter = connection.CreateCommand();
                alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition}";
                alter.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Insère un jeu de données de démonstration uniquement si la table
        /// Medicament est vide (premier lancement). Évite de ré-injecter à
        /// chaque démarrage comme le faisait l'ancien DashViewModel.
        /// </summary>
        private void SeedIfEmpty()
        {
            using var connection = GetConnection();

            using (var count = connection.CreateCommand())
            {
                count.CommandText = "SELECT COUNT(*) FROM Medicament";
                if (System.Convert.ToInt64(count.ExecuteScalar()) > 0)
                    return;
            }

            // Le décalage (en jours) sert à générer des dates de péremption réalistes
            // par rapport à la date du jour : certaines proches, une dépassée, d'autres lointaines.
            var demo = new (string Nom, int Stock, int Seuil, int PeremptionJours)[]
            {
                ("Paracétamol", 150, 20, 400),
                ("Efferalgan", 220, 15, 18),
                ("Vitamine C", 125, 30, 230),
                ("Vitamine D", 75, 10, 12),
                ("Smecta", 140, 20, -5),
                ("Doliprane", 250, 40, 650),
                ("Amoxicilline", 200, 35, 90),
                ("Fervex", 80, 15, 26),
                ("Pertamol", 100, 20, 320),
            };

            using var tx = connection.BeginTransaction();
            foreach (var (nom, stock, seuil, peremptionJours) in demo)
            {
                using var cmd = connection.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "INSERT INTO Medicament (nom, stock, seuil, date_peremption) VALUES (@nom, @stock, @seuil, @perem)";
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.AddWithValue("@seuil", seuil);
                cmd.Parameters.AddWithValue("@perem", DateTime.Today.AddDays(peremptionJours).ToString("yyyy-MM-dd"));
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        /// <summary>Crée un compte administrateur par défaut (admin / admin) si aucun utilisateur n'existe.</summary>
        private void SeedAdminIfEmpty()
        {
            using var connection = GetConnection();

            using (var count = connection.CreateCommand())
            {
                count.CommandText = "SELECT COUNT(*) FROM Utilisateur";
                if (System.Convert.ToInt64(count.ExecuteScalar()) > 0)
                    return;
            }

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Utilisateur (nom, contact, email, role, mot_de_passe) " +
                              "VALUES ('admin', '', '', 'Admin', @mdp)";
            cmd.Parameters.AddWithValue("@mdp", PasswordHasher.Hash("admin"));
            cmd.ExecuteNonQuery();
        }

        /// <summary>Retourne une connexion DÉJÀ ouverte. Ne pas rappeler Open() dessus.</summary>
        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
