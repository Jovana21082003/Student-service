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
    /// Interaction logic for EditProfesor.xaml
    /// </summary>
    public partial class EditProfesor : Window
    {
        private ProfesorController professorsController;
        public ProfesorDTO Profesor { get; set; }
        public EditProfesor()
        {
            InitializeComponent();
        }

       public EditProfesor(ProfesorController pController, ProfesorDTO profesorDTO) {
            InitializeComponent();
            this.DataContext = profesorDTO;
            Profesor = profesorDTO;
            this.professorsController = pController;

        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("");
                professorsController.Update(Profesor.ToProfesor());
                Close();
            }
            else
            {
                MessageBox.Show("Profesor ne moze biti azuriran. Nisu validna sva polja.");
            }

            System.Diagnostics.Debug.WriteLine("CAO");
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
