using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MaterialDesignThemes.Wpf;
using System.Threading.Tasks;

namespace PharmaStock_1._0.Models
{
    public class MenuModel
    {
        public PackIconKind IconKind { get; set; }
        public string Title { get; set; }
        public Type Page { get; set; }

        public MenuModel(PackIconKind iconKind, string title, Type page) { 
            this.IconKind = iconKind;
            this.Title = title;
            this.Page = page;
        }
    }
}
