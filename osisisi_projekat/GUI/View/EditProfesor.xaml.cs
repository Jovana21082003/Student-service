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

        private readonly int _profesorId;
        public ProfesorDTO Profesor { get; set; }

        private readonly ProfesorDTO teacherDTO;
        public EditProfesor()
        {
            InitializeComponent();
        }

       public EditProfesor(ProfesorController professorsController, AdresaController adressController, KatedraController katedraController,ProfesorDTO profesorDTO) {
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
            LoadPredmeti();
            DataContext = this;
            InitializeComponent();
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
            DodajPredmetProfesoru addWindow = new DodajPredmetProfesoru(_profesorId);


            

            addWindow.Show();

        }

        /* private void DodajPredmeteNaProfesoru(List<PredmetDTO> dodatiPredmeti)
          {
              // Dodeljujemo predmete profesoru ili nešto drugo po potrebi
              foreach (var predmet in dodatiPredmeti)
              {
                  // Dodaj predmet profesoru ili ažuriraj spisak
                  getSpisakPredmeta().Add(predmet); // Na primer, dodeljujemo predmet
              }

              // Onda možeš da osvežiš prikaz ili nešto drugo
              MessageBox.Show("Predmet je uspešno dodeljen profesoru.");
          }*/

        private void LoadPredmeti()
        {

            DostupniPredmeti.Clear();

            // Pronalazimo profesora
            Profesor profesor = professorsController.GetProfesorById(Profesor.Id);
            if (profesor == null)
            {
                
                Close();
                return;
            }

            // Pronalazimo predmete koje još predaje
            List<Predmet> predmetiKojePredaje = predmetController.GetPredaje(profesor);

            foreach (var predmet in predmetiKojePredaje)
            {
                DostupniPredmeti.Add(new PredmetDTO(predmet));
            }

            
        }

        private void UkloniPredmet_Click(object sender, RoutedEventArgs e) { }  


        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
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

        }

        private void KatedraWindow_KatedraSelected(KatedraDTO selectedKatedra)
        {
            Profesor.setKatedraFakulteta(selectedKatedra.ToKatedra());

        }
    }
   
}

