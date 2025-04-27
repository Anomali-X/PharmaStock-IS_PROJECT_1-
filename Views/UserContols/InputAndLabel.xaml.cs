using System.Windows;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views.UserContols
{
    public partial class InputAndLabel : UserControl
    {
        public InputAndLabel()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(InputAndLabel), new FrameworkPropertyMetadata(
         string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string), typeof(InputAndLabel), new PropertyMetadata(string.Empty));

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public string Value
        {
            get => (string)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
    }
}

