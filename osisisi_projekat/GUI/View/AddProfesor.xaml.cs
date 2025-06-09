using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    
    public partial class AddProfesor : Window
    {
        public ProfesorDTO Profesor { get; set; }

        private ProfesorController professorsController;

        public ObservableCollection<KatedraDTO> Katedre { get; set; }
        private KatedraController katedreController { get; set; }
        public KatedraDTO SelectedKatedraDTO { get; set; }
        public AddProfesor()
        {
            InitializeComponent();
            DataContext = this;
        }
        public AddProfesor(ProfesorController professorsController)

        {
            InitializeComponent();
            Profesor = new ProfesorDTO();
            this.professorsController = professorsController;
            Katedre = new ObservableCollection<KatedraDTO>();
            KatedraComboBox.ItemsSource = Katedre;
            datumPicker.DisplayDateEnd = DateTime.Now.AddYears(-10);
            datumPicker.DisplayDateStart = new DateTime(1950, 01, 01);
            datumPicker.DisplayDate = new DateTime(1960, 01, 01);
            katedreController = new KatedraController();
            DataContext = this;
            Update();
        }

        public void Update()
        {
            Katedre.Clear();
            foreach (Katedra p in katedreController.GetAllKatedre()) Katedre.Add(new KatedraDTO(p));
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                professorsController.Add(Profesor.ToProfesor());
                Close();
            }
            else
            {
                MessageBox.Show("Profesor ne moze biti kreiran. Nisu validna sva polja.");
            }
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void KatedraComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (SelectedKatedraDTO != null)
            {
                Profesor.getKatedraFakulteta().Id = SelectedKatedraDTO.Id;
                Profesor.getKatedraFakulteta().NazivKatedre = SelectedKatedraDTO.NazivKatedre;
                Profesor.getKatedraFakulteta().setNastavnik ( SelectedKatedraDTO.getProfesor());
                Profesor.getKatedraFakulteta().SifraKatedre = SelectedKatedraDTO.SifraKatedre;
            }
        }



    }
}
