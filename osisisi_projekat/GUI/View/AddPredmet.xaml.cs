using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Linq;
using System.ComponentModel;
using GUI.DTO;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using osisisi_projekat.DAO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System.Collections.Generic;
using System;
namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddPredmet.xaml
    /// </summary>
    public partial class AddPredmet : Window
    {
        public PredmetDTO Predmet { get; set; }

        private PredmetController subjectsController;
        
        public static IEnumerable<GodinaStudiranja> GodinaStudiranjaValues => Enum.GetValues(typeof(GodinaStudiranja)).Cast<GodinaStudiranja>();
        public static IEnumerable<Semestar> SemestarValues => Enum.GetValues(typeof(Semestar)).Cast<Semestar>();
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
            godinaComboBox.SelectedItem = Predmet.GodinaStudiranja;



        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (Predmet.IsValid)
            {  
                subjectsController.Add(Predmet.ToPredmet());
                Close();
            }
            else
            {
                MessageBox.Show("Predmet ne moze biti kreiran. Nisu validna sva polja.");
            }
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
