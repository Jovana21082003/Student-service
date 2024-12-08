using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.ComponentModel;
using GUI.DTO;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using osisisi_projekat.DAO;
using osisisi_projekat.Controller;
namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddPredmet.xaml
    /// </summary>
    public partial class AddPredmet : Window
    {
        public PredmetDTO Predmet { get; set; }

        private PredmetController subjectsController;
        public AddPredmet()
        {
 
            InitializeComponent();
          

        }

        public AddPredmet(PredmetController subjectsController)
        {
           
            InitializeComponent();
            DataContext = this;
            Predmet = new PredmetDTO();
            this.subjectsController = subjectsController;
            


        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Predmet.IsValid)
            {
                Debug.WriteLine("Predmet je validan.");
                subjectsController.Add(Predmet.ToPredmet());
                Close();
            }
            else
            {
                Debug.WriteLine("Predmet nije validan.");
                MessageBox.Show("Predmet ne moze biti kreiran.Nisu validna sva polja.");
            }
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
