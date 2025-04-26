using System.Windows;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views.UserContols
{
    public partial class InputAndLabel : UserControl
    {
        public InputAndLabel()
        {
            InitializeComponent();
        }


        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(InputAndLabel), new PropertyMetadata(string.Empty));

        private string label;

        public string Label
        {
            get { return label; }
            set { 
                label = value; 
                InputTb.Text = label;
            }
        }

        private string value;

        public string Value
        {
            get => (string)GetValue(ValueProperty);
            set { SetValue(ValueProperty, value); }
        }


    }
}
