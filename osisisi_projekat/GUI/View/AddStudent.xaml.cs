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

        private StudentController subjectsController1;
        public AddStudent()
        {
            InitializeComponent();
        }

        public AddStudent(StudentController subjectsController1)
        {

            InitializeComponent();
            DataContext = this;
            Student = new StudentDTO();
            this.subjectsController1 = subjectsController1;
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Student.IsValid)
            {
                Debug.WriteLine("Student je validan.");
                subjectsController1.Add(Student.ToStudent());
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
