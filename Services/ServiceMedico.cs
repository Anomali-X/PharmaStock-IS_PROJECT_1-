using PharmaStock_1._0.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PharmaStock_1._0.Views.Stock;

namespace PharmaStock_1._0.Services
{
    internal class ServiceMedico
    {
        private readonly DatabaseService _databaseService;

        public ServiceMedico(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<Medicament> GetMedicament()
        {
            List<Medicament> l_medoc = new List<Medicament>();

            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM MEDICAMENT";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        l_medoc.Add(new Medicament
                        {
                            IdMedicament = reader.GetInt32(0),
                            Nom = reader.GetString(1),
                            Stock = reader.GetInt16(2),
                            Seuil = reader.GetInt32(3),
                        });
                    }
                }
            }
            return l_medoc;
        }

        public List<string> GetMedicamentName()
        {
            List<string> l_medoc = new List<string>();

            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT nom FROM MEDICAMENT ";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        l_medoc.Add(reader.GetString(0));
                    }
                }
            }
            return l_medoc;
        }

        public List<double> GetMedicamentStock()
        {
            List<double> l_medoc = new List<double>();

            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT stock FROM MEDICAMENT ";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        l_medoc.Add(reader.GetDouble(0));
                    }
                }
            }
            return l_medoc;
        }

        public List<NameAndStock> GetMedicamentNameAndStock()
        {
            List<NameAndStock> l_medoc = new List<NameAndStock>();

            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT nom,stock FROM MEDICAMENT WHERE stock<seuil";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        l_medoc.Add(new NameAndStock
                        {
                            Name = reader.GetString(0),
                            Stocks = reader.GetInt16(1)
                        });
                    }
                }
            }
            return l_medoc;
        }

        public Medicament GetMedocPerId(int id)
        {
            Medicament medoc = new Medicament();

            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Medicament WHERE id_medicament = @id";
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        medoc.IdMedicament = reader.GetInt32(0);
                        medoc.Nom = reader.GetString(1);
                        medoc.Stock = reader.GetInt32(2);
                        medoc.Description = reader.GetString(3);
                    }
                }
            }

            return medoc;
        }

        public void AddMedoc(Medicament medoc)
        {
            using (var connexion = _databaseService.GetConnection())
            {
                connexion.Open();

                using (var cmd = connexion.CreateCommand())
                {
                    using (var checkCmd = connexion.CreateCommand())
                    {
                        checkCmd.CommandText = @"SELECT COUNT(*) FROM Medicament WHERE nom = @nom";
                        checkCmd.Parameters.AddWithValue("@nom", medoc.Nom);

                        var count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            Debug.WriteLine($"Le médicament {medoc.Nom} existe déjà dans la base.");
                            return; 
                        }
                    }

                    using (var comd = connexion.CreateCommand())
                    {
                        comd.CommandText = @"INSERT INTO Medicament (nom, stock, seuil) VALUES (@nom, @stock, @seuil)";
                        comd.Parameters.AddWithValue("@nom", medoc.Nom);
                        comd.Parameters.AddWithValue("@stock", medoc.Stock);
                        comd.Parameters.AddWithValue("@seuil", medoc.Seuil);

                        comd.ExecuteNonQuery();
                    }
                }
            }
            
        }

        public void UpdateMedico(Medicament medoc)
        {
            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"UPDATE Medicament SET nom = @nom, stock = @stock, seuil = @seuil WHERE id_medicament = @id";

                cmd.Parameters.AddWithValue("@nom", medoc.Nom);
                cmd.Parameters.AddWithValue("@stock", medoc.Stock);
                cmd.Parameters.AddWithValue("@seuil", medoc.Seuil);
                cmd.Parameters.AddWithValue("@id", medoc.IdMedicament);

                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveMedoc(Medicament medoc)
        {
            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = @"DELETE FROM Medicament WHERE id_medicament = @id";
                cmd.Parameters.AddWithValue("@id", medoc.IdMedicament);
                cmd.ExecuteNonQuery();
            }
        }

        public int GetTotalStock()
        {
            int total = 0;
            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT IFNULL(SUM(stock),0) FROM Medicament";

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                            total = reader.GetInt32(0);
                    }
                }
            }
            return total;
        }

        public int GetMedicamentsCount()
        {
            int compte = 0;
            using (var connexion = _databaseService.GetConnection())
            using (var cmd = connexion.CreateCommand())
            {
                cmd.CommandText = "SELECT IFNULL(COUNT(stock),0) FROM Medicament";

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                            compte = reader.GetInt32(0);
                    }
                }
            }
            return compte;
        }
    }
}
