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

    }

}
