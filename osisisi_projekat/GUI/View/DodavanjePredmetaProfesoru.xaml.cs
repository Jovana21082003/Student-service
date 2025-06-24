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

        public ObservableCollection<PredmetDTO> DostupniPredmeti { get; set; }
        public PredmetDTO SelectedPredmet {  get; set; }

        private readonly int _profesorId;
        public Profesor _profesor { get; set; }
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
            SelectedPredmet = new PredmetDTO();

            _profesor = _profesorController.GetProfesorById(_profesorId);

            LoadPredmeti();
        

        }
        /*
        private void LoadPredmeti() { 
        
            DostupniPredmeti.Clear();

           
            if (_profesor == null)
            {
                MessageBox.Show("Profesor nije pronađen!", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            // Pronalazimo predmete koje još ne predaje
            List<Predmet> predmetiKojeNePredaje = _predmetController.GetNePredaje(_profesor);

            foreach (var predmet in predmetiKojeNePredaje)
            {
                DostupniPredmeti.Add(new PredmetDTO(predmet));
            }

            listBox.ItemsSource = DostupniPredmeti;
        }


        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            var selektovaniPredmeti = listBox.SelectedItems.Cast<PredmetDTO>().ToList();

            if (selektovaniPredmeti.Count == 0)
            {
                MessageBox.Show("Morate izabrati bar jedan predmet koji želite da dodate profesoru", "Upozorenje", MessageBoxButton.OK);
                return;
            }

            var customMsgBox = new CustomMessageBoxIzmenaProfesora();
            customMsgBox.ShowDialog();

            if (customMsgBox.IsConfirmed)
            {
                foreach (var predmet in selektovaniPredmeti)
                {
                    predmet.setProfesor(_profesor);
                    predmet.ToPredmet().ProfesorId = _profesor.Id;
                    _predmetController.Update(predmet.ToPredmet());
                }
                LoadPredmeti();
                DataContext = null;
                DataContext = this;
                //Close();
            }
            else
            {
               //Close();
            }
        }
        */


        private void LoadPredmeti()
        {
            DostupniPredmeti.Clear();

            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (_profesor == null)
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "Professor not found!"
                    : "Profesor nije pronađen!";
                string errorTitle = currentLanguage == "en-US"
                    ? "Error"
                    : "Greška";

                MessageBox.Show(errorMessage, errorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            // Pronalazimo predmete koje još ne predaje
            List<Predmet> predmetiKojeNePredaje = _predmetController.GetNePredaje(_profesor);

            foreach (var predmet in predmetiKojeNePredaje)
            {
                DostupniPredmeti.Add(new PredmetDTO(predmet));
            }

            listBox.ItemsSource = DostupniPredmeti;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            var selektovaniPredmeti = listBox.SelectedItems.Cast<PredmetDTO>().ToList();

            if (selektovaniPredmeti.Count == 0)
            {
                string warningMessage = currentLanguage == "en-US"
                    ? "You must select at least one subject to assign to the professor."
                    : "Morate izabrati bar jedan predmet koji želite da dodate profesoru";
                string warningTitle = currentLanguage == "en-US"
                    ? "Warning"
                    : "Upozorenje";

                MessageBox.Show(warningMessage, warningTitle, MessageBoxButton.OK);
                return;
            }

            var customMsgBox = new CustomMessageBoxIzmenaProfesora();
            customMsgBox.ShowDialog();

            if (customMsgBox.IsConfirmed)
            {
                foreach (var predmet in selektovaniPredmeti)
                {
                    predmet.setProfesor(_profesor);
                    predmet.ToPredmet().ProfesorId = _profesor.Id;
                    _predmetController.Update(predmet.ToPredmet());
                }
                LoadPredmeti();
                DataContext = null;
                DataContext = this;
                //Close(); // ostavi ako želiš da ne zatvaraš odmah prozor
            }
            else
            {
                //Close(); // ako želiš da zatvoriš prozor kod otkazivanja
            }
        }








        private void Odustani_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }


    }



    }

  
    


