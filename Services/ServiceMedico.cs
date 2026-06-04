using Microsoft.Data.Sqlite;
using PharmaStock_1._0.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PharmaStock_1._0.Services
{
    public class ServiceMedico
    {
        private readonly DatabaseService _databaseService;

        public ServiceMedico(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<Medicament> GetMedicament()
        {
            var l_medoc = new List<Medicament>();

            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT id_medicament, nom, stock, seuil, IFNULL(description,''), date_peremption FROM Medicament ORDER BY nom";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                l_medoc.Add(new Medicament
                {
                    IdMedicament = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Stock = reader.GetInt32(2),
                    Seuil = reader.GetInt32(3),
                    Description = reader.GetString(4),
                    DatePeremption = ParseDate(reader, 5),
                });
            }
            return l_medoc;
        }

        private static DateTime? ParseDate(SqliteDataReader reader, int index)
        {
            if (reader.IsDBNull(index)) return null;
            return DateTime.TryParse(reader.GetString(index), out var d) ? d : null;
        }

        public List<string> GetMedicamentName()
        {
            var l_medoc = new List<string>();

            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT nom FROM Medicament ORDER BY nom";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                l_medoc.Add(reader.GetString(0));
            return l_medoc;
        }

        public List<double> GetMedicamentStock()
        {
            var l_medoc = new List<double>();

            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            // Même tri que GetMedicamentName() pour garder l'alignement libellés / valeurs.
            cmd.CommandText = "SELECT stock FROM Medicament ORDER BY nom";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                l_medoc.Add(reader.GetDouble(0));
            return l_medoc;
        }

        /// <summary>Médicaments dont le stock est inférieur ou égal au seuil critique.</summary>
        public List<NameAndStock> GetMedicamentNameAndStock()
        {
            var l_medoc = new List<NameAndStock>();

            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT nom, stock FROM Medicament WHERE stock <= seuil ORDER BY stock ASC";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                l_medoc.Add(new NameAndStock
                {
                    Name = reader.GetString(0),
                    Stocks = reader.GetInt32(1)
                });
            }
            return l_medoc;
        }

        /// <summary>Liste complète des médicaments sous le seuil (avec seuil pour la page Alerte).</summary>
        public List<Medicament> GetLowStock()
        {
            return GetMedicament().Where(m => m.Stock <= m.Seuil).ToList();
        }

        public Medicament? GetMedocPerId(int id)
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT id_medicament, nom, stock, seuil, IFNULL(description,''), date_peremption FROM Medicament WHERE id_medicament = @id";
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Medicament
                {
                    IdMedicament = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Stock = reader.GetInt32(2),
                    Seuil = reader.GetInt32(3),
                    Description = reader.GetString(4),
                    DatePeremption = ParseDate(reader, 5),
                };
            }
            return null;
        }

        /// <summary>Ajoute un médicament. Retourne false si le nom existe déjà.</summary>
        public bool AddMedoc(Medicament medoc)
        {
            using var connexion = _databaseService.GetConnection();

            using (var checkCmd = connexion.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM Medicament WHERE nom = @nom";
                checkCmd.Parameters.AddWithValue("@nom", medoc.Nom);
                if (System.Convert.ToInt64(checkCmd.ExecuteScalar()) > 0)
                    return false;
            }

            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "INSERT INTO Medicament (nom, stock, seuil, description, date_peremption) " +
                              "VALUES (@nom, @stock, @seuil, @description, @perem); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@nom", medoc.Nom);
            cmd.Parameters.AddWithValue("@stock", medoc.Stock);
            cmd.Parameters.AddWithValue("@seuil", medoc.Seuil);
            cmd.Parameters.AddWithValue("@description", (object?)medoc.Description ?? "");
            cmd.Parameters.AddWithValue("@perem", PeremParam(medoc));
            medoc.IdMedicament = System.Convert.ToInt32(cmd.ExecuteScalar());
            return true;
        }

        public void UpdateMedico(Medicament medoc)
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "UPDATE Medicament SET nom = @nom, stock = @stock, seuil = @seuil, description = @description, date_peremption = @perem WHERE id_medicament = @id";
            cmd.Parameters.AddWithValue("@nom", medoc.Nom);
            cmd.Parameters.AddWithValue("@stock", medoc.Stock);
            cmd.Parameters.AddWithValue("@seuil", medoc.Seuil);
            cmd.Parameters.AddWithValue("@description", (object?)medoc.Description ?? "");
            cmd.Parameters.AddWithValue("@perem", PeremParam(medoc));
            cmd.Parameters.AddWithValue("@id", medoc.IdMedicament);
            cmd.ExecuteNonQuery();
        }

        private static object PeremParam(Medicament medoc) =>
            medoc.DatePeremption.HasValue
                ? medoc.DatePeremption.Value.ToString("yyyy-MM-dd")
                : DBNull.Value;

        public void RemoveMedoc(Medicament medoc)
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "DELETE FROM Medicament WHERE id_medicament = @id";
            cmd.Parameters.AddWithValue("@id", medoc.IdMedicament);
            cmd.ExecuteNonQuery();
        }

        public int GetTotalStock()
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT IFNULL(SUM(stock),0) FROM Medicament";
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int GetMedicamentsCount()
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Medicament";
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int GetLowStockCount()
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Medicament WHERE stock <= seuil";
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ==================== MOUVEMENTS ====================

        /// <summary>Journalise un mouvement de stock.</summary>
        public void AjouterMouvement(Medicament medoc, string type, int quantite, string note = "")
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "INSERT INTO Mouvement (id_medicament, nom, type, quantite, stock_resultant, date, note, utilisateur) " +
                              "VALUES (@id, @nom, @type, @qte, @stock, @date, @note, @user)";
            cmd.Parameters.AddWithValue("@id", medoc.IdMedicament);
            cmd.Parameters.AddWithValue("@nom", medoc.Nom);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@qte", quantite);
            cmd.Parameters.AddWithValue("@stock", medoc.Stock);
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@note", note ?? "");
            cmd.Parameters.AddWithValue("@user", Session.NomUtilisateur);
            cmd.ExecuteNonQuery();
        }

        public List<Mouvement> GetMouvements(string? type = null, string? recherche = null)
        {
            var list = new List<Mouvement>();

            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT id_mouvement, id_medicament, nom, type, quantite, stock_resultant, date, IFNULL(note,''), IFNULL(utilisateur,'—') " +
                              "FROM Mouvement " +
                              "WHERE (@type IS NULL OR type = @type) " +
                              "AND (@rech IS NULL OR nom LIKE @rech) " +
                              "ORDER BY date DESC, id_mouvement DESC";
            cmd.Parameters.AddWithValue("@type", string.IsNullOrEmpty(type) ? DBNull.Value : type);
            cmd.Parameters.AddWithValue("@rech", string.IsNullOrEmpty(recherche) ? DBNull.Value : $"%{recherche}%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DateTime.TryParse(reader.GetString(6), out var date);
                list.Add(new Mouvement
                {
                    IdMouvement = reader.GetInt32(0),
                    IdMedicament = reader.GetInt32(1),
                    NomMedicament = reader.GetString(2),
                    Type = reader.GetString(3),
                    Quantite = reader.GetInt32(4),
                    StockResultant = reader.GetInt32(5),
                    Date = date,
                    Note = reader.GetString(7),
                    Utilisateur = reader.GetString(8),
                });
            }
            return list;
        }

        public int GetMouvementsCount()
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Mouvement";
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ==================== PÉREMPTION ====================

        /// <summary>Médicaments dont la date de péremption arrive dans &lt;= joursLimite jours (ou déjà dépassée).</summary>
        public List<Medicament> GetPeremptionProche(int joursLimite = 30)
        {
            var aujourdHui = DateTime.Today;
            var limite = aujourdHui.AddDays(joursLimite);
            return GetMedicament()
                .Where(m => m.DatePeremption.HasValue && m.DatePeremption.Value.Date <= limite)
                .OrderBy(m => m.DatePeremption!.Value)
                .ToList();
        }

        public int GetPeremptionProcheCount(int joursLimite = 30) => GetPeremptionProche(joursLimite).Count;

        // ==================== VENTES / SORTIES ====================

        /// <summary>
        /// Enregistre une vente : décrémente le stock, alimente la table Vendre (par jour)
        /// et journalise le mouvement. Retourne la quantité réellement vendue (limitée au stock).
        /// </summary>
        public int EnregistrerVente(Medicament medoc, int quantite, DateTime date)
        {
            if (quantite <= 0) return 0;

            // On ne vend pas plus que le stock disponible.
            int vendu = System.Math.Min(quantite, medoc.Stock);
            if (vendu <= 0) return 0;

            using var connexion = _databaseService.GetConnection();
            using var tx = connexion.BeginTransaction();

            // 1) Jour (get-or-create)
            int idJour = ObtenirOuCreerJour(connexion, tx, date);

            // 2) Vendre (cumul si déjà une vente ce jour-là)
            using (var v = connexion.CreateCommand())
            {
                v.Transaction = tx;
                v.CommandText = "INSERT INTO Vendre (id_medicament, id_jour, quantite) VALUES (@m, @j, @q) " +
                                "ON CONFLICT(id_medicament, id_jour) DO UPDATE SET quantite = quantite + @q";
                v.Parameters.AddWithValue("@m", medoc.IdMedicament);
                v.Parameters.AddWithValue("@j", idJour);
                v.Parameters.AddWithValue("@q", vendu);
                v.ExecuteNonQuery();
            }

            // 3) Décrément du stock
            medoc.Stock -= vendu;
            using (var u = connexion.CreateCommand())
            {
                u.Transaction = tx;
                u.CommandText = "UPDATE Medicament SET stock = @s WHERE id_medicament = @id";
                u.Parameters.AddWithValue("@s", medoc.Stock);
                u.Parameters.AddWithValue("@id", medoc.IdMedicament);
                u.ExecuteNonQuery();
            }

            // 4) Mouvement
            using (var m = connexion.CreateCommand())
            {
                m.Transaction = tx;
                m.CommandText = "INSERT INTO Mouvement (id_medicament, nom, type, quantite, stock_resultant, date, note, utilisateur) " +
                                "VALUES (@id, @nom, 'Sortie', @qte, @stock, @date, @note, @user)";
                m.Parameters.AddWithValue("@id", medoc.IdMedicament);
                m.Parameters.AddWithValue("@nom", medoc.Nom);
                m.Parameters.AddWithValue("@qte", -vendu);
                m.Parameters.AddWithValue("@stock", medoc.Stock);
                m.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                m.Parameters.AddWithValue("@note", $"Vente du {date:dd/MM/yyyy}");
                m.Parameters.AddWithValue("@user", Session.NomUtilisateur);
                m.ExecuteNonQuery();
            }

            tx.Commit();
            return vendu;
        }

        private static int ObtenirOuCreerJour(SqliteConnection connexion, SqliteTransaction tx, DateTime date)
        {
            var jour = date.ToString("yyyy-MM-dd");

            using (var sel = connexion.CreateCommand())
            {
                sel.Transaction = tx;
                sel.CommandText = "SELECT id_jour FROM Jour WHERE date = @d";
                sel.Parameters.AddWithValue("@d", jour);
                var existant = sel.ExecuteScalar();
                if (existant != null && existant != DBNull.Value)
                    return System.Convert.ToInt32(existant);
            }

            using var ins = connexion.CreateCommand();
            ins.Transaction = tx;
            ins.CommandText = "INSERT INTO Jour (date) VALUES (@d); SELECT last_insert_rowid();";
            ins.Parameters.AddWithValue("@d", jour);
            return System.Convert.ToInt32(ins.ExecuteScalar());
        }

        public List<Vente> GetVentesRecentes(int limite = 50)
        {
            var list = new List<Vente>();
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT m.id_medicament, m.nom, v.quantite, j.date " +
                              "FROM Vendre v " +
                              "JOIN Jour j ON j.id_jour = v.id_jour " +
                              "JOIN Medicament m ON m.id_medicament = v.id_medicament " +
                              "ORDER BY j.date DESC, m.nom LIMIT @lim";
            cmd.Parameters.AddWithValue("@lim", limite);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DateTime.TryParse(reader.GetString(3), out var d);
                list.Add(new Vente
                {
                    IdMedicament = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Quantite = reader.GetInt32(2),
                    Date = d,
                });
            }
            return list;
        }

        /// <summary>Demande journalière moyenne d'un médicament, calculée sur ses ventes enregistrées.</summary>
        public double GetDemandeMoyenne(int idMedicament)
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT IFNULL(SUM(quantite),0), COUNT(DISTINCT id_jour) FROM Vendre WHERE id_medicament = @id";
            cmd.Parameters.AddWithValue("@id", idMedicament);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                double total = reader.GetInt64(0);
                int jours = reader.GetInt32(1);
                return jours > 0 ? total / jours : 0;
            }
            return 0;
        }

        public int GetVentesTotal()
        {
            using var connexion = _databaseService.GetConnection();
            using var cmd = connexion.CreateCommand();
            cmd.CommandText = "SELECT IFNULL(SUM(quantite),0) FROM Vendre";
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
