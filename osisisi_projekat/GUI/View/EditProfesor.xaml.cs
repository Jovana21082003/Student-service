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
    /// Interaction logic for EditProfesor.xaml
    /// </summary>
    public partial class EditProfesor : Window
    {
        private ProfesorController professorsController;
        private AdresaController adressController;
        public ProfesorDTO Profesor { get; set; }

        private readonly ProfesorDTO teacherDTO;
        public EditProfesor()
        {
            InitializeComponent();
        }

       public EditProfesor(ProfesorController professorsController, AdresaController adressController, ProfesorDTO profesorDTO) {
            //InitializeComponent(); // Always call InitializeComponent first
            this.adressController = adressController;
            this.professorsController = professorsController;
            this.Profesor = new ProfesorDTO(); // Initialize Profesor
            System.Diagnostics.Debug.WriteLine("ADRESA ", profesorDTO.Ulica);
            CopyProperties(profesorDTO, this.Profesor);
            teacherDTO = profesorDTO;
            Profesor.Ulica = profesorDTO.Ulica;
            System.Diagnostics.Debug.WriteLine("Obrati paznju");
            System.Diagnostics.Debug.WriteLine("ADRESA ",Profesor.Ulica);
            DataContext = this;
            InitializeComponent(); // Always call InitializeComponent first

        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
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

        // not a deep copy, not a full fix
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }
    }
}
