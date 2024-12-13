using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for AddProfesor.xaml
    /// </summary>
    public partial class AddProfesor : Window
    {
        public ProfesorDTO Profesor { get; set; }

        private ProfesorController professorsController;
        public AddProfesor()
        {
            InitializeComponent();
        }
        public AddProfesor(ProfesorController professorsController)

        {
            InitializeComponent();
            DataContext = this;
            Profesor = new ProfesorDTO();
            this.professorsController = professorsController;
            datumPicker.DisplayDateEnd = DateTime.Now.AddYears(-10);
            datumPicker.DisplayDateStart = new DateTime(1950, 01, 01);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                professorsController.Add(Profesor.ToProfesor());
                Close();
            }
            else
            {
                MessageBox.Show("Profesor ne moze biti kreiran. Nisu validna sva polja.");
            }
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }



    }
}
