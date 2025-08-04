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
using System.Collections.ObjectModel;
using osisisi_projekat.DAO;
using System.ComponentModel;
using System.Diagnostics;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for EditStudent.xaml
    /// </summary>
    public partial class EditStudent : Window, INotifyPropertyChanged
    {
       
        private StudentController studentsController;
        private AdresaController adressController;
        private IndeksController indeksController;
        private PredmetController _predmetController;
        private OcenaController _ocenaController;
        private StudentPredmetController studentPredmetController;
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }

        public ObservableCollection<OcenaDTO> PolozeniPredmeti { get; set; } = new ObservableCollection<OcenaDTO>();
        public PredmetDTO SelectedPredmet { get; set; }

        private OcenaDTO _selectedOcena;
        public OcenaDTO SelectedOcena
        {
            get => _selectedOcena;
            set
            {
                if (_selectedOcena != value)
                {
                    _selectedOcena = value;
                    OnPropertyChanged(nameof(SelectedOcena));
                }
            }
        }


        public static IEnumerable<GodinaStudiranja> GodinaStudiranjaValues => Enum.GetValues(typeof(GodinaStudiranja)).Cast<GodinaStudiranja>();
        public static IEnumerable<Status> StatusValues => Enum.GetValues(typeof(Status)).Cast<Status>();
        public StudentDTO Student { get; set; }

        private readonly StudentDTO studentsDTO;
        public EditStudent()
        {
            InitializeComponent();
        }

        public EditStudent(StudentController studentsController, StudentDTO studentDTO, AdresaController adressController, IndeksController indeksController)
        {
            InitializeComponent();
            this.adressController = adressController;
            this.indeksController = indeksController;
            this.studentsController = studentsController;
            this._ocenaController = new OcenaController();
            this._predmetController = new PredmetController();

            
            this.studentsDTO = studentDTO;
            this.Student = studentsDTO;

            DataContext = this;

            LoadPolozeniPredmeti();
            LoadNepolozeniPredmeti();
        }


        private void LoadNepolozeniPredmeti()
        {
            studentPredmetController = new StudentPredmetController();
            var student = studentsController.GetStudentById(studentsDTO.Id);
            List<Predmet> nepolozeni = studentPredmetController.GetAllNepolozeniPredmeti(student);

            //List<Predmet> nepolozeni = studentPredmetController.GetAllNepolozeniPredmeti(Student.ToStudent());


            Predmeti = new ObservableCollection<PredmetDTO>();
            Predmeti.Clear(); 
            foreach (var predmet in nepolozeni)
            {
                Predmeti.Add(new PredmetDTO(predmet));
            }

            OnPropertyChanged(nameof(Predmeti));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        //dodato da bi se odmah azuriralo 
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        //   realizovatiii funkciju za prikaz 

        private void LoadPolozeniPredmeti()
        {
            
            var student = studentsController.GetStudentById(studentsDTO.Id);

            var oceneStudenta = _ocenaController.SviPolozeniStudent(student);

            PolozeniPredmeti.Clear();

            Debug.WriteLine($"[DEBUG] LoadPolozeniPredmeti: pronadjeno {oceneStudenta.Count} ocena");

            foreach (var ocena in oceneStudenta)
            {
                if (ocena.Ocena >= 6)
                {
                    var predmet = _predmetController.GetPredmetById(ocena.PredmetId);
                    if (predmet != null)
                    {
                        PolozeniPredmeti.Add(new OcenaDTO
                        {
                            Id = ocena.Id,
                            PredmetId = predmet.Id,
                            StudentId = student.Id,
                            Ocena = ocena.Ocena,
                            DatumIspita = ocena.DatumIspita,
                            NazivPredmeta = predmet.NazivPredmeta,
                            ESPB = predmet.BrESPB
                        });
                    }
                }
            }

            UpdatePolozeniStatistika();
            OnPropertyChanged(nameof(PolozeniPredmeti));

            SyncProsekToParent();

        }


        private void SyncProsekToParent()
        {
            double prosek = PolozeniPredmeti.Any() ? PolozeniPredmeti.Average(o => o.Ocena) : 0;
            studentsDTO.Prosek = prosek;   
                                           
        }


        private void UpdatePolozeniStatistika()                // *** NEW helper
        {
            if (PolozeniPredmeti.Count > 0)
            {
                double prosek = PolozeniPredmeti.Average(o => o.Ocena);
                int ukupnoESPB = PolozeniPredmeti.Sum(o => o.ESPB);
                ProsekText.Text = prosek.ToString("0.00");
                ESPBText.Text = ukupnoESPB.ToString();
            }
            else
            {
                ProsekText.Text = "-";
                ESPBText.Text = "0";
            }
        }






        private void PonistiButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOcena == null)
            {
                MessageBox.Show("Molimo izaberite ocenu koju želite da poništite.");
                return;
            }

            var rezultat = MessageBox.Show(
                "Da li ste sigurni da želite da poništite ovu ocenu?",
                "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (rezultat != MessageBoxResult.Yes)
                return;

            try
            {
                var student = studentsController.GetStudentById(studentsDTO.Id);
                var predmet = _predmetController.GetPredmetById(SelectedOcena.PredmetId);

                if (student == null || predmet == null)
                {
                    MessageBox.Show("Greška pri pronalaženju podataka o studentu ili predmetu.");
                    return;
                }

                _ocenaController.Undo(student, predmet);

                LoadPolozeniPredmeti();     // *** refresh položeni
                LoadNepolozeniPredmeti();   // *** predmet se vraća u nepoložene

                MessageBox.Show("Ocena je uspešno poništena.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške prilikom poništavanja ocene: " + ex.Message);
            }
        }


        private bool _polozeniLoadedOnTab = false;              // *** NEW guard

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Samo kada user stvarno izabere TabPassed (i kad je prvi put) reloaduj
            if (TabPassed != null && TabPassed.IsSelected)
            {
                if (!_polozeniLoadedOnTab)
                {
                    LoadPolozeniPredmeti();
                    _polozeniLoadedOnTab = true;               // *** spreči spam reload
                }
            }
        }

        /*

            private void Potvrdi_Click(object sender, RoutedEventArgs e)
            {
                if (Student.IsValid)
                {
                    Student s = studentsController.Update(Student.ToStudent());
                    Adresa a = new Adresa(s.AdresaId, Student.Ulica, Student.Broj, Student.Grad, Student.Drzava);
                    adressController.Update(a);
                    Indeks i = new Indeks(s.IndeksId, Student.Smer, Student.BrojUpisa, Student.GodUpisa);
                    indeksController.Update(i);
                    Close();

                }
                else
                {
                    MessageBox.Show("Student ne moze biti azuriran. Nisu validna sva polja.");
                }


            }*/


        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (Student.IsValid)
            {
                Student s = studentsController.Update(Student.ToStudent());
                Adresa a = new Adresa(s.AdresaId, Student.Ulica, Student.Broj, Student.Grad, Student.Drzava);
                adressController.Update(a);
                Indeks i = new Indeks(s.IndeksId, Student.Smer, Student.BrojUpisa, Student.GodUpisa);
                indeksController.Update(i);


                this.DialogResult = true;

                Close();
            }
            else
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "The student could not be updated. Not all fields are valid."
                    : "Student ne može biti ažuriran. Nisu validna sva polja.";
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

        // not a deep copy, not a full fix
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }

       //Dodavanje

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            
            AddStudentNaPredmet addWindow = new AddStudentNaPredmet(Student);
            addWindow.ShowDialog();

            if (addWindow.IsSuccess && addWindow.PomocniPredmet != null)
            {

                Predmeti.Add(addWindow.PomocniPredmet);
            }
            
        }

        //Brisanje

        bool isDeleted = false;
        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            isDeleted = true;
            DeletePredmetStudent();
           

        }

 

        private void DeletePredmetStudent()
        {
            if (isDeleted && SelectedPredmet != null)
            {
                UklanjanjeStudentaSaPredmeta dialog = new UklanjanjeStudentaSaPredmeta();
                dialog.ShowDialog();

                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (dialog.IsConfirmed)
                {
                    studentPredmetController.DeleteNepolozeni(Student.ToStudent(), SelectedPredmet.ToPredmet());
                    Predmeti.Remove(SelectedPredmet);
                    SelectedPredmet = null;

                    string successMessage = currentLanguage == "en-US"
                        ? "The course has been successfully removed."
                        : "Predmet je uspešno uklonjen.";

                    string successTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK);
                }
                else
                {
                    string cancelMessage = currentLanguage == "en-US"
                        ? "Deletion was cancelled."
                        : "Brisanje je otkazano.";

                    string cancelTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(cancelMessage, cancelTitle, MessageBoxButton.OK);
                }


                isDeleted = false;
            }
        }

        //Polaganje
        bool isPolaganje = false;
        private void Polaganje_Click(object sender, RoutedEventArgs e)
        {
            isPolaganje = true;
            Polaganje();

        }

        private void Polaganje()
        {
            if (isPolaganje && SelectedPredmet != null)
            {
                PolaganjePredmetaStudenta addWindow = new PolaganjePredmetaStudenta(Student, SelectedPredmet);
                addWindow.Owner = this;
                addWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                addWindow.ShowDialog();


                if (addWindow.IsSuccess)  
                {
                    Predmeti.Remove(SelectedPredmet);
                    SelectedPredmet = null;

                    _ocenaController = new OcenaController();  // Forsira ponovni load podataka iz baze
                    LoadPolozeniPredmeti();
                    _polozeniLoadedOnTab = true;

                }
                
                isPolaganje = false;
            }
        }

      /*  private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Ignorišemo promene koje se dešavaju dok se TabControl tek učitava
            if (TabPassed!=null && TabPassed.IsSelected)
            {
                Polozeni_Click(null, null);
            }

        }

        */

        private void Polozeni_Click(object sender, RoutedEventArgs e) 
        
        {

          LoadPolozeniPredmeti();


        }


    }
}

