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
    /// Interaction logic for EditPredmet.xaml
    /// </summary>
    public partial class EditPredmet : Window
    {
        private PredmetController subjectsController;
        public PredmetDTO Predmet { get; set; }

        public static IEnumerable<GodinaStudiranja> GodinaStudiranjaValues => Enum.GetValues(typeof(GodinaStudiranja)).Cast<GodinaStudiranja>();
        public static IEnumerable<Semestar> SemestarValues => Enum.GetValues(typeof(Semestar)).Cast<Semestar>();


        private readonly PredmetDTO subjectDTO;
        public EditPredmet()
        {
            InitializeComponent();
        }

        public EditPredmet(PredmetController subjectsController, PredmetDTO predmetDTO)
        {
            InitializeComponent(); // Always call InitializeComponent first
            this.subjectsController = subjectsController;
            this.Predmet = new PredmetDTO(); // Initialize Predmet
            CopyProperties(predmetDTO, this.Predmet);
            subjectDTO = predmetDTO;
            DataContext = this;

        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Predmet.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("");
                subjectsController.Update(Predmet.ToPredmet());
                Close();
            }
            else
            {
                MessageBox.Show("Predmet ne moze biti azuriran. Nisu validna sva polja.");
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
    }
}

