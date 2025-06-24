using GUI.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// Interaction logic for AboutWindow.xaml
    /// </summary>
    public partial class AboutWindow : Window
    {



        private string currentBioKey = "BioText";

        public AboutWindow()
        {
            InitializeComponent();
            /*  var version = Assembly.GetExecutingAssembly().GetName().Version;
              VersionText.Text = $"Verzija aplikacije: {version}";
      */
            var version = Assembly.GetExecutingAssembly().GetName().Version;

            // Uzmi lokalizovani tekst i umetni verziju
            var localizedTemplate = TranslationSource.Instance["VersionApp"];
            VersionText.Text = string.Format(localizedTemplate, version);

            BioText.Text = TranslationSource.Instance["BioText"];
            currentBioKey = "BioText";


        }


        

        private void TeodoraImage_Click(object sender, MouseButtonEventArgs e)
        {

            BioText.Text = TranslationSource.Instance["BioTeodora"];
            currentBioKey = "BioTeodora";

        }

        private void JovanaImage_Click(object sender, MouseButtonEventArgs e) 
        
        {

            BioText.Text = TranslationSource.Instance["BioJovana"];
            currentBioKey = "BioJovana";

        }


        private void Close_Click(object sender, RoutedEventArgs e)
        {
            // Kreiraj fade-out animaciju
            var fadeOut = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 1.0,
                To = 0.0,
                Duration = new Duration(TimeSpan.FromMilliseconds(400)) // trajanje u ms
            };

            fadeOut.Completed += (s, a) => this.Close(); // Kad se animacija završi, zatvori prozor

            this.BeginAnimation(Window.OpacityProperty, fadeOut); // Pokreni animaciju na celom prozoru
        }

    }
}
    
