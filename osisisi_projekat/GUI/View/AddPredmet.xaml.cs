using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Linq;
using System.ComponentModel;
using GUI.DTO;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using osisisi_projekat.DAO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System.Collections.Generic;
using System;
using System.Collections.ObjectModel;
namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddPredmet.xaml
    /// </summary>
    public partial class AddPredmet : Window
    {
        public PredmetDTO Predmet { get; set; }

        private PredmetController subjectsController;
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }

        public ProfesorDTO SelectedProfesorDTO { get; set; }
        private ProfesorController professorsController { get; set; }
        public static IEnumerable<GodinaStudiranja> GodinaStudiranjaValues => Enum.GetValues(typeof(GodinaStudiranja)).Cast<GodinaStudiranja>();
        public static IEnumerable<Semestar> SemestarValues => Enum.GetValues(typeof(Semestar)).Cast<Semestar>();
        public AddPredmet()
        {
            InitializeComponent();
            DataContext = this;
        }


        public AddPredmet(PredmetController subjectsController)
        {

            InitializeComponent();
            Predmet = new PredmetDTO();
            this.subjectsController = subjectsController;
            Profesori = new ObservableCollection<ProfesorDTO>();
            professorComboBox.ItemsSource = Profesori;
            godinaComboBox.SelectedItem = Predmet.GodinaStudiranja;
            professorsController = new ProfesorController();
            DataContext = this;
            Update();
        }

        public void Update()
        {
            Profesori.Clear();
            foreach (Profesor p in professorsController.GetAllProfesori()) Profesori.Add(new ProfesorDTO(p));
        }
        /*
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Predmet.IsValid)
            {
                if (SelectedProfesorDTO == null)
                {
                    Predmet.setProfesor(null);
                }
                subjectsController.Add(Predmet.ToPredmet());
                Close();
            }
            else
            {
                MessageBox.Show("Predmet ne moze biti kreiran. Nisu validna sva polja.");
            }
        }

        */

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (Predmet.IsValid)
            {
                if (SelectedProfesorDTO == null)
                {
                    Predmet.setProfesor(null);
                }
                subjectsController.Add(Predmet.ToPredmet());
                Close();
            }
            else
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "The subject could not be created. Not all fields are valid."
                    : "Predmet ne može biti kreiran. Nisu validna sva polja.";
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

        private void ProfessorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (SelectedProfesorDTO != null)
            {
                Predmet.getProfesor().Id = SelectedProfesorDTO.Id;
                Predmet.getProfesor().Ime = SelectedProfesorDTO.Ime;
                Predmet.getProfesor().Prezime = SelectedProfesorDTO.Prezime;
                Predmet.getProfesor().DatumRodjenja = SelectedProfesorDTO.DatumRodjenja;
                Predmet.getProfesor().Zvanje = SelectedProfesorDTO.Zvanje;
                Predmet.getProfesor().Email = SelectedProfesorDTO.Email;
                Predmet.getProfesor().setAdresa(SelectedProfesorDTO.getAdresaStanovanja());
                Predmet.getProfesor().BrLicne = SelectedProfesorDTO.BrLicne;
                Predmet.getProfesor().KontaktTelefon = SelectedProfesorDTO.KontaktTelefon;
                Predmet.getProfesor().GodineStaza = SelectedProfesorDTO.GodineStaza;
                
            }
        }
    }
 }

