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
using System.Windows.Forms.Design;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for EditPredmet.xaml
    /// </summary>
    public partial class EditPredmet : Window
    {
        private PredmetController subjectsController;

        private ProfesorController professorsController;
        public PredmetDTO Predmet { get; set; }

        public static IEnumerable<GodinaStudiranja> GodinaStudiranjaValues => Enum.GetValues(typeof(GodinaStudiranja)).Cast<GodinaStudiranja>();
        public static IEnumerable<Semestar> SemestarValues => Enum.GetValues(typeof(Semestar)).Cast<Semestar>();
        int id;

        private readonly PredmetDTO subjectDTO;
        public EditPredmet()
        {
            InitializeComponent();
        }

        public EditPredmet(PredmetController subjectsController, ProfesorController professorsController, PredmetDTO predmetDTO)
        {

            this.professorsController = professorsController;
            this.subjectsController = subjectsController;
            id = predmetDTO.ToPredmet().ProfesorId;
            this.Predmet = new PredmetDTO();
            CopyProperties(predmetDTO, this.Predmet);
            string s;
            if (predmetDTO.getProfesor() != null)
            {
                s = predmetDTO.getProfesor().Ime + " " + predmetDTO.getProfesor().Prezime;
            }
            else s = string.Empty;

            this.Predmet.SetFullName(s);
            subjectDTO = predmetDTO;
            DataContext = this;

            InitializeComponent();
            UpdateButtonState();

        }
        private void UpdateButtonState()
        {
            if (id == -1)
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

        /*

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Predmet.IsValid)
            {

                subjectsController.Update(Predmet.ToPredmet());
                this.Close();
            }
            else
            {
                MessageBox.Show("Predmet ne moze biti azuriran. Nisu validna sva polja.");
            }


        }*/

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (Predmet.IsValid)
            {
                subjectsController.Update(Predmet.ToPredmet());
                this.Close();
            }
            else
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "The subject could not be updated. Not all fields are valid."
                    : "Predmet ne može biti ažuriran. Nisu validna sva polja.";
                string errorTitle = currentLanguage == "en-US"
                    ? "Error"
                    : "Greška";

                MessageBox.Show(errorMessage, errorTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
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
            if (id != -1)
            {
                var window = new CustomMessageBoxUkloniPredmet();
                window.ShowDialog();
                if (window.IsConfirmed)
                {
                    Predmet.setProfesor(null);
                    Predmet p = subjectsController._predmeti.GetPredmetById(Predmet.Id);
                    p.setNastavnik(null);
                    p.ProfesorId = -1;
                    id = -1;
                    UpdateButtonState();
                }
                else
                {
                    window.Close();
                }

            }
            //else this.Close();

        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {

            if (id == -1)
            {
                DodavanjeProfesoraNaPredmet window = new DodavanjeProfesoraNaPredmet();
                window.ProfesorSelected += ProfesorWindow_ProfesorSelected;
                window.Owner = this;
                window.Show();
                id = 2;
                UpdateButtonState();
            }
           // else this.Close();
        }

        private void ProfesorWindow_ProfesorSelected(ProfesorDTO selectedProfesor)
        {
            Predmet.setProfesor(selectedProfesor.ToProfesor());

        }
    }
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return Visibility.Collapsed;
            else if (parameter != null && value.ToString() == parameter.ToString())
                return Visibility.Visible;
            else
                return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null; // ne treba za ovu funkcionalnost
        }
    }

}