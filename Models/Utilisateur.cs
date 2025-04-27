using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaStock_1._0.Models
{
    public class utilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Nom { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
