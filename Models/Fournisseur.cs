using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaStock_1._0.Models
{
    public class Fournisseur
    {
        public int IdFournisseur {  get; set; }
        public string Nom { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }
    }
}