using PharmaStock_1._0.Models;
using System.Collections.Generic;

namespace PharmaStock_1._0.Services
{
    public class ServiceUtilisateur
    {
        private readonly DatabaseService _db;

        public ServiceUtilisateur(DatabaseService db)
        {
            _db = db;
        }

        /// <summary>Vérifie les identifiants et retourne l'utilisateur si valides, sinon null.</summary>
        public Utilisateur? Authentifier(string nom, string motDePasse)
        {
            using var connexion = _db.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT id_utilisateur, nom, IFNULL(contact,''), IFNULL(email,''), IFNULL(role,'Pharmacien') " +
                              "FROM Utilisateur WHERE nom = @nom AND mot_de_passe = @mdp";
            cmd.Parameters.AddWithValue("@nom", nom ?? "");
            cmd.Parameters.AddWithValue("@mdp", PasswordHasher.Hash(motDePasse ?? ""));

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Utilisateur
                {
                    IdUtilisateur = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Contact = reader.GetString(2),
                    Email = reader.GetString(3),
                    Role = reader.GetString(4),
                };
            }
            return null;
        }

        public List<Utilisateur> GetUtilisateurs()
        {
            var list = new List<Utilisateur>();
            using var connexion = _db.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT id_utilisateur, nom, IFNULL(contact,''), IFNULL(email,''), IFNULL(role,'Pharmacien') FROM Utilisateur ORDER BY nom";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Utilisateur
                {
                    IdUtilisateur = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Contact = reader.GetString(2),
                    Email = reader.GetString(3),
                    Role = reader.GetString(4),
                });
            }
            return list;
        }

        public int GetUtilisateursCount()
        {
            using var connexion = _db.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Utilisateur";
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>Ajoute un utilisateur. Retourne false si le nom existe déjà.</summary>
        public bool Ajouter(string nom, string motDePasse, string role = "Pharmacien", string contact = "", string email = "")
        {
            using var connexion = _db.GetConnection();

            using (var check = connexion.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM Utilisateur WHERE nom = @nom";
                check.Parameters.AddWithValue("@nom", nom);
                if (System.Convert.ToInt64(check.ExecuteScalar()) > 0)
                    return false;
            }

            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "INSERT INTO Utilisateur (nom, contact, email, role, mot_de_passe) VALUES (@nom, @contact, @email, @role, @mdp)";
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@contact", contact ?? "");
            cmd.Parameters.AddWithValue("@email", email ?? "");
            cmd.Parameters.AddWithValue("@role", role ?? "Pharmacien");
            cmd.Parameters.AddWithValue("@mdp", PasswordHasher.Hash(motDePasse ?? ""));
            cmd.ExecuteNonQuery();
            return true;
        }
    }
}
