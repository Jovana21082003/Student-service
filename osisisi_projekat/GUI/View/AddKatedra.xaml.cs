using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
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
    /// Interaction logic for AddKatedra.xaml
    /// </summary>
    public partial class AddKatedra : Window
    {
        public KatedraDTO Katedra { get; set; }

        private KatedraController katedreController;
        public AddKatedra()
        {
            InitializeComponent();
        }


        public AddKatedra(KatedraController katedreController)
        {

            InitializeComponent();
            DataContext = this;
            Katedra = new KatedraDTO();
            this.katedreController = katedreController;

        }
        /*
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Katedra.IsValid)
            {
                Katedra.setProfesor(null);
                katedreController.Add(Katedra.ToKatedra());
                Close();
            }
            else
            {
                MessageBox.Show("Katedra ne moze biti kreirana. Nisu validna sva polja.");
            }
        }
        */

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (Katedra.IsValid)
            {
                Katedra.setProfesor(null);
                katedreController.Add(Katedra.ToKatedra());
                Close();
            }
            else
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "The department could not be created. Not all fields are valid."
                    : "Katedra ne može biti kreirana. Nisu validna sva polja.";
                string errorTitle = currentLanguage == "en-US"
                    ? "Error"
                    : "Greška";

                MessageBox.Show(errorMessage, errorTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
