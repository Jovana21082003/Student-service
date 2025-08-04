using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using osisisi_projekat.Observer;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;


namespace GUI.View
{
    /// <summary>
    /// Interaction logic for EditProfesor.xaml
    /// </summary>
    public partial class EditProfesor : Window
    {
        private ProfesorController professorsController;
        private AdresaController adressController;
        private KatedraController katedraController;
        private PredmetController predmetController;
        public ObservableCollection<PredmetDTO> DostupniPredmeti { get; set; }
        public PredmetDTO SelectedPredmet { get; set; }

        private readonly int _profesorId;
        public ProfesorDTO Profesor { get; set; }

        private readonly ProfesorDTO teacherDTO;
        public EditProfesor()
        {
            InitializeComponent();
        }

       public EditProfesor(ProfesorController professorsController, AdresaController adressController, KatedraController katedraController,ProfesorDTO profesorDTO) {
            InitializeComponent();
            this.adressController = adressController;
            this.katedraController = katedraController;
            this.professorsController = professorsController;
            predmetController = new PredmetController();
            this.Profesor = new ProfesorDTO();
            _profesorId = profesorDTO.Id;
            CopyProperties(profesorDTO, this.Profesor);

            string s = profesorDTO.getKatedraFakulteta().NazivKatedre;
            this.Profesor.SetKatedraName(s);

            teacherDTO = profesorDTO;
            DostupniPredmeti = new ObservableCollection<PredmetDTO>();
            SelectedPredmet = new PredmetDTO();

            LoadPredmeti();
            DataContext = this;
            
            UpdateButtonState();

        }

        private void UpdateButtonState()
        {
            if (Profesor.getKatedraFakulteta() == null)
            {
                PlusButton.IsEnabled = true;
                MinusButton.IsEnabled = false;
            }
            else
            {
                PlusButton.IsEnabled = false;
                MinusButton.IsEnabled = true;
            }
        }

        private void DodajPredmet_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new DodajPredmetProfesoru(_profesorId);
            addWindow.ShowDialog();
            LoadPredmeti();



        }

    

        private void LoadPredmeti()
        {
            
                // Pronalazimo profesora
                Profesor profesor = professorsController.GetProfesorById(Profesor.Id);
                if (profesor == null)
                {
                    Close();
                    return;
                }

                // Pronalazimo predmete koje još predaje
                List<Predmet> predmetiKojePredaje = predmetController.GetPredaje(profesor);

                // Očisti postojeću kolekciju i dodaj nove stavke
                DostupniPredmeti.Clear();

                foreach (var predmet in predmetiKojePredaje)
                {
                    DostupniPredmeti.Add(new PredmetDTO(predmet));
                }

        }
        /*
        private void UkloniPredmet_Click(object sender, RoutedEventArgs e) {

            var selektovaniPredmeti = PredmetiDataGrid.SelectedItems.OfType<PredmetDTO>().ToList();

            if (selektovaniPredmeti.Count == 0)
            {
                System.Windows.MessageBox.Show("Morate izabrati bar jedan predmet koji želite da dodate profesoru", "Upozorenje", MessageBoxButton.OK);
                return;
            }
            
            CustomMessageBoxUkloniPredmet customMsgBox = new CustomMessageBoxUkloniPredmet();
            customMsgBox.ShowDialog();

            if (customMsgBox.IsConfirmed)
            {
                //treba realizovati ostavljanje predmeta bez profesora
                foreach (PredmetDTO p in selektovaniPredmeti) {

                    predmetController.UklanjanjePredmeta(p.Id);
                    
                }

                LoadPredmeti();
            }
            else
            {
                Close();
            }
        }  


        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid && Profesor.getKatedraFakulteta()!=null)
            {
                
               Profesor p=professorsController.Update(Profesor.ToProfesor());
               Adresa a = new Adresa(p.AdresaId, Profesor.Ulica, Profesor.Broj, Profesor.Grad, Profesor.Drzava);
               adressController.Update(a);

                Close();
            }
            else
            {
                System.Windows.MessageBox.Show("Profesor ne moze biti azuriran. Nisu validna sva polja.");
            }

        }*/


        private void UkloniPredmet_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            var selektovaniPredmeti = PredmetiDataGrid.SelectedItems.OfType<PredmetDTO>().ToList();

            if (selektovaniPredmeti.Count == 0)
            {
                string warningMessage = currentLanguage == "en-US"
                    ? "You must select at least one subject to remove from the professor."
                    : "Morate izabrati bar jedan predmet koji želite da dodate profesoru";
                string warningTitle = currentLanguage == "en-US"
                    ? "Warning"
                    : "Upozorenje";

                System.Windows.MessageBox.Show(warningMessage, warningTitle, MessageBoxButton.OK);
                return;
            }

            CustomMessageBoxUkloniPredmet customMsgBox = new CustomMessageBoxUkloniPredmet();
            customMsgBox.ShowDialog();

            if (customMsgBox.IsConfirmed)
            {
                foreach (PredmetDTO p in selektovaniPredmeti)
                {
                    predmetController.UklanjanjePredmeta(p.Id);
                }

                LoadPredmeti();
            }
            else
            {
                Close();
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (Profesor.IsValid && Profesor.getKatedraFakulteta() != null)
            {
                Profesor p = professorsController.Update(Profesor.ToProfesor());
                Adresa a = new Adresa(p.AdresaId, Profesor.Ulica, Profesor.Broj, Profesor.Grad, Profesor.Drzava);
                adressController.Update(a);

                Close();
            }
            else
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "The professor could not be updated. Not all fields are valid."
                    : "Profesor ne može biti ažuriran. Nisu validna sva polja.";
                string errorTitle = currentLanguage == "en-US"
                    ? "Error"
                    : "Greška";

                System.Windows.MessageBox.Show(errorMessage, errorTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }

        private void MinusButton_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.getKatedraFakulteta() != null)
            {
                Profesor.setKatedraFakulteta(null);
                Profesor p = professorsController._profesori.GetProfesorById(Profesor.Id);
                p.setKatedra(null);
                UpdateButtonState();

            }

        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            DodeljivanjeKatedreProfesoru window = new DodeljivanjeKatedreProfesoru();
            window.KatedraSelected += KatedraWindow_KatedraSelected;
            window.Owner = this;
            window.Show();
            window.Topmost = true;
            window.Activate();
            Katedra pomoc = new Katedra();
            Profesor.setKatedraFakulteta(pomoc);
            UpdateButtonState();

        }

        private void KatedraWindow_KatedraSelected(KatedraDTO selectedKatedra)
        {
            Profesor.setKatedraFakulteta(selectedKatedra.ToKatedra());

        }

        
    }
   
}

