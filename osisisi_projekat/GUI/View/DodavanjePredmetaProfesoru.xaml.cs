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
    /// <summary>
    /// Interaction logic for DodavanjePredmetaProfesoru.xaml
    /// </summary>
    public partial class DodajPredmetProfesoru : Window
    {

        public ObservableCollection<PredmetDTO> DostupniPredmeti {  get; set; } 
        public PredmetDTO SelectedPredmet {  get; set; }

        private readonly int _profesorId;
        private readonly ProfesorController _profesorController;
        private readonly PredmetController _predmetController;

        public event Action<List<PredmetDTO>> PredmetiDodati;

        public DodajPredmetProfesoru(int profesorId) {
            InitializeComponent();
            DataContext = this;

            _profesorId = profesorId;
            _profesorController = new ProfesorController();
            _predmetController = new PredmetController();

            DostupniPredmeti = new ObservableCollection<PredmetDTO>();
            LoadPredmeti();
        

        }

        private void LoadPredmeti() { 
        
            DostupniPredmeti.Clear();

            // Pronalazimo profesora
            Profesor profesor = _profesorController.GetProfesorById(_profesorId);
            if (profesor == null)
            {
                MessageBox.Show("Profesor nije pronađen!", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            // Pronalazimo predmete koje još ne predaje
            var sviPredmeti = _predmetController.GetAllPredmeti();
            var predmetiKojeNePredaje = sviPredmeti.Where(p => !profesor.getSpisakPredmeta().Any(pp => pp.Id == p.Id));

            foreach (var predmet in predmetiKojeNePredaje)
            {
                DostupniPredmeti.Add(new PredmetDTO(predmet));
            }

            listBox.ItemsSource = DostupniPredmeti;
        }
        

        private void Dodaj_Click(object sender, RoutedEventArgs e) {

            if (SelectedPredmet != null)
            {
                List<int> predmetIds = new List<int> { SelectedPredmet.Id };
                _profesorController.DodajPredmeteProfesoru(_profesorId, predmetIds);

                PredmetiDodati?.Invoke(new List<PredmetDTO> { SelectedPredmet });

                this.Close();

            }
            else 
            {
                MessageBox.Show("Morate izabrati predmet", "Greska", MessageBoxButton.OK, MessageBoxImage.Warning);   
            }
        
        }

        private void Odustani_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }


    }



    }

  
    


