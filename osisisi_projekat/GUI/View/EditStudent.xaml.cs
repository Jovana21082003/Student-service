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
    /// Interaction logic for EditStudent.xaml
    /// </summary>
    public partial class EditStudent : Window
    {
       
        private StudentController studentsController;
        private AdresaController adressController;
        private IndeksController indeksController;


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
            InitializeComponent();

        }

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

        private void Nepolozeni_Click(object sender, RoutedEventArgs e)
        {
            // Toggle the visibility of the buttons stack panel
            if (buttonsStackPanel.Visibility == Visibility.Collapsed)
            {
                buttonsStackPanel.Visibility = Visibility.Visible;
            }
            
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            
            AddStudentNaPredmet addWindow = new AddStudentNaPredmet(Student);
            addWindow.Show(); 
        }

    }
}

