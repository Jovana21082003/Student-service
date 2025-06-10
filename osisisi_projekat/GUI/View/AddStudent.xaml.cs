using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Interaction logic for AddStudent.xaml
    /// </summary>
    public partial class AddStudent : Window
    {

        public StudentDTO Student { get; set; }
        public static IEnumerable<GodinaStudiranja> GodinaStudiranjaValues => Enum.GetValues(typeof(GodinaStudiranja)).Cast<GodinaStudiranja>();
        public static IEnumerable<Status> StatusValues => Enum.GetValues(typeof(Status)).Cast<Status>();

        private StudentController studentsController;
        public AddStudent()
        {
            InitializeComponent();
        }

        public AddStudent(StudentController studentsController)
        {

            InitializeComponent();
            Student = new StudentDTO();
            this.studentsController = studentsController;
            Student.DatumRodjenja = new DateTime(1980, 01, 01);
            datumPicker.DisplayDate = new DateTime(1980, 01, 01);
            DataContext = this;
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Student.IsValid)
            {
                Debug.WriteLine("Student je validan.");
                studentsController.Add(Student.ToStudent());
                Close();
            }
            else
            {
                Debug.WriteLine("Student nije validan.");
                MessageBox.Show("Student ne moze biti kreiran.Nisu validna sva polja.");
            }
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
