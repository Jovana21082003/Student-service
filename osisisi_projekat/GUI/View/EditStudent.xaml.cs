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
        private StudentPredmetController studentPredmetController;
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }
        public PredmetDTO SelectedPredmet { get; set; }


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
            //InitializeComponent(); // Always call InitializeComponent first
            this.adressController = adressController;
            this.indeksController = indeksController;
            this.studentsController = studentsController;
            this.Student = new StudentDTO(); 
            CopyProperties(studentDTO, this.Student);
            studentsDTO = studentDTO;
            DataContext = this;

            LoadNepolozeniPredmeti();


            InitializeComponent();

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
                    
                }
                
                isPolaganje = false;
            }
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Ignorišemo promene koje se dešavaju dok se TabControl tek učitava
            if (TabPassed!=null && TabPassed.IsSelected)
            {
                Polozeni_Click(null, null);
            }

        }

        private void Polozeni_Click(object sender, RoutedEventArgs e) 
        
        {

            var prikazPolozeni = new PrikazPolozeni(Student);

            // Kada se ocena poništi, osveži nepoložene
            prikazPolozeni.OnOcenaPonistena = () =>
            {
                LoadNepolozeniPredmeti();
                OnPropertyChanged(nameof(Predmeti));
            };

            prikazPolozeni.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            prikazPolozeni.ShowDialog();


        }


    }
}

