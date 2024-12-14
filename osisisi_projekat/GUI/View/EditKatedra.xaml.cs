using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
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
    /// Interaction logic for EditKatedra.xaml
    /// </summary>
    public partial class EditKatedra : Window
    {
        private KatedraController katedreController;
        public KatedraDTO Katedra { get; set; }

        private readonly KatedraDTO catedraDTO;
        public EditKatedra()
        {
            InitializeComponent();
        }

        public EditKatedra(KatedraController katedreController, KatedraDTO katedraDTO)
        {

            InitializeComponent(); // Always call InitializeComponent first
            this.katedreController = katedreController;
            this.Katedra = new KatedraDTO(); // Initialize Katedra
            Katedra.Id = katedraDTO.Id;
            Katedra.NazivKatedre = katedraDTO.NazivKatedre;
            Katedra.SifraKatedre = katedraDTO.SifraKatedre;
            Katedra.SefKatedre = katedraDTO.SefKatedre;
            //CopyProperties(katedraDTO, Katedra);
            catedraDTO = katedraDTO;
            DataContext = this;
           

        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Katedra.IsValid)
            {
               
                katedreController.Update(Katedra.ToKatedra());
                Close();
            }
            else
            {
                MessageBox.Show("Katedra ne moze biti azurirana. Nisu validna sva polja.");
            }

        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // not a deep copy, not a full fix
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }
    }
}
