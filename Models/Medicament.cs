using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarfBuzzSharp;

namespace PharmaStock_1._0.Models
{
    public class Medicament
    {
        public int IdMedicament { get; set; }
        public string Nom { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = "";
        public int Seuil { get; set; }
        public string Etat { get; set; } = "";

        public Medicament() { }
        public Medicament(string nom, int stock, int seuil, string etat = "", string description = "")
        {
           
            Nom = nom;
            Stock = stock;
            Description = description;
            Seuil = seuil;
            Etat = etat;
        }
    }

}
