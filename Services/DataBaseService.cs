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
        private string _connectionString = "Data Source=pharmacie.db";
        public DatabaseService()
        {
            InitializeDatabase();
        }
        public void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open(); using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                    -- Table Commande
                    CREATE TABLE IF NOT EXISTS Commande ( 
                    id_commande INTEGER PRIMARY KEY AUTOINCREMENT,
                    date_commande TEXT NOT NULL,
                    date_livraison TEXT );  
                    -- Table Utilisateur 
                    CREATE TABLE IF NOT EXISTS Utilisateur ( 
                    id_utilisateur INTEGER PRIMARY KEY AUTOINCREMENT,
                    nom TEXT NOT NULL, 
                    contact TEXT,
                    email TEXT,
                    role TEXT );    
                    -- Table Medicament
                    CREATE TABLE IF NOT EXISTS Medicament ( 
                    id_medicament INTEGER PRIMARY KEY AUTOINCREMENT,
                    nom TEXT NOT NULL,
                    stock INTEGER NOT NULL,
                    description TEXT );
                    -- Table Fournisseur 
                    CREATE TABLE IF NOT EXISTS Fournisseur ( 
                    id_fournisseur INTEGER PRIMARY KEY AUTOINCREMENT, 
                    nom TEXT NOT NULL,
                    contact TEXT, 
                    email TEXT ); 
                    -- Table Jour CREATE TABLE IF NOT EXISTS Jour (
                    id_jour INTEGER PRIMARY KEY AUTOINCREMENT,
                    date TEXT NOT NULL );
                    -- Table Appartenir 
                    CREATE TABLE IF NOT EXISTS Appartenir ( 
                    id_commande INTEGER,
                    id_medicament INTEGER, 
                    PRIMARY KEY (id_commande, id_medicament),
                    FOREIGN KEY (id_commande) REFERENCES Commande(id_commande) ON DELETE CASCADE,
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE ); 
                    -- Table Fournir 
                    CREATE TABLE IF NOT EXISTS Fournir (
                    id_fournisseur INTEGER, 
                    id_medicament INTEGER, 
                    PRIMARY KEY (id_fournisseur, id_medicament),
                    FOREIGN KEY (id_fournisseur) REFERENCES Fournisseur(id_fournisseur) ON DELETE CASCADE,
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE ); 
                    -- Table Ajouter
                    CREATE TABLE IF NOT EXISTS Ajouter (
                    id_utilisateur INTEGER,
                    id_medicament INTEGER, 
                    PRIMARY KEY (id_utilisateur, id_medicament),
                    FOREIGN KEY (id_utilisateur) REFERENCES Utilisateur(id_utilisateur) ON DELETE CASCADE,
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE );
                    -- Table Vendre
                    CREATE TABLE IF NOT EXISTS Vendre (
                    id_medicament INTEGER,
                    id_jour INTEGER,
                    quantite INTEGER NOT NULL,
                    PRIMARY KEY (id_medicament, id_jour), 
                    FOREIGN KEY (id_medicament) REFERENCES Medicament(id_medicament) ON DELETE CASCADE,
                    FOREIGN KEY (id_jour) REFERENCES Jour(id_jour) ON DELETE CASCADE 
                    ); 
                    "; 
                    command.ExecuteNonQuery(); 
                } 
            }
        } public SqliteConnection GetConnection() 
        { 
            var connection = new SqliteConnection(_connectionString); 
            connection.Open();
            return connection;
        }
    }
}
