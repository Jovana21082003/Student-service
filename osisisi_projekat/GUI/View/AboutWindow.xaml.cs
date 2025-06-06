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
        public AboutWindow()
        {
            InitializeComponent();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            VersionText.Text = $"Verzija aplikacije: {version}";
        }


        private void Teodora_Click(object sender, RoutedEventArgs e)
        {
            BioText.Text = "Teodora Milicevic je studentkinja 3. godine Fakulteta tehnhickih nauka u Novom Sadu, rodjena je 24.09.2003 godine. Zavrsila je gimnaziju Isidora Sekulic u Novom Sadu";
                
                
        }

        private void TeodoraImage_Click(object sender, MouseButtonEventArgs e)
        {

            BioText.Text = "Teodora Milicevic je studentkinja 3. godine Fakulteta tehnhickih nauka u Novom Sadu";

        }

        private void JovanaImage_Click(object sender, MouseButtonEventArgs e) 
        
        {

            BioText.Text = "Jovana Vlaskalic je studetkinja 3.godine Fakulteta tehnickihh nauka u Novom Sadu";

        }



        private void Jovana_Click(object sender, RoutedEventArgs e)
        {
            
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
    
