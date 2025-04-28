using CommunityToolkit.Mvvm.Messaging.Messages;
using PharmaStock_1._0.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaStock_1._0.Services
{
    public class SendValue
    {
        public Medicament Medicament { get;}
        public bool IsClicked { get;}
        public SendValue(Medicament medoc, bool isClicked) 
        {
            Medicament = medoc;
            IsClicked = isClicked;
        }
    }
}
