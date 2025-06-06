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
using osisisi_projekat.Controller;
using osisisi_projekat.DAO;
using osisisi_projekat.Observer;
using GUI.DTO;
using System.Collections.ObjectModel;
using osisisi_projekat.Model;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for StudentUslov.xaml
    /// </summary>
    public partial class StudentUslov : Window
    {
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }

        public PredmetDTO SelectedPredmet1 { get; set; }
        public PredmetDTO SelectedPredmet2 { get; set; }
        private PredmetController subjectsController { get; set; }
        public StudentUslov()
        {
            InitializeComponent();
            DataContext = this;
            Predmeti = new ObservableCollection<PredmetDTO>();

            subjectsController = new PredmetController();

            Update();
        }

        public void Update()
        {
            Predmeti.Clear();
            foreach (Predmet p in subjectsController.GetAllPredmeti()) Predmeti.Add(new PredmetDTO(p));
        }

        private void BtnSlusajuOba_Click(object sender, RoutedEventArgs e)
        {
            StudentiNisuPoloziliObaPredmeta k = new StudentiNisuPoloziliObaPredmeta(SelectedPredmet1.ToPredmet(), SelectedPredmet2.ToPredmet());
            k.Show(); 
        }

        private void BtnPoloziliJedanNisuDrugi_Click(object sender, RoutedEventArgs e)
        {
            // Ovde ide logika za studente koji su položili prvi, a nisu drugi
            PolozioPrviNijeDrugi k = new PolozioPrviNijeDrugi(SelectedPredmet1.ToPredmet(), SelectedPredmet2.ToPredmet());
            k.Show();
        }

    }
}
