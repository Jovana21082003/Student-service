using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for CustomMessageBoxIzmenaSefaKatedre.xaml
    /// </summary>
    public partial class CustomMessageBoxIzmenaSefaKatedre : Window
    {
        public bool IsConfirmed { get; private set; }
        public CustomMessageBoxIzmenaSefaKatedre()
        {
            InitializeComponent();
            IsConfirmed = false; // Podrazumevano "Ne".

            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;

            // Dimenzije prozora
            var windowWidth = this.Width;
            var windowHeight = this.Height;

            // Centrirajte prozor
            this.Left = (screenWidth - windowWidth) / 2;
            this.Top = (screenHeight - windowHeight) / 2;
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = true; // Postavlja "Da".
            this.Close();
        }
        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = false; // Ostaje "Ne".
            this.Close();
        }
    }
}
