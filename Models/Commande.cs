using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaStock_1._0.Models
{
    public class Commande
    {
        public int IdCommande { get; set; }
        public DateTime DateCommande { get; set; }
        public DateTime DateLivraison { get; set; }
    }
}
