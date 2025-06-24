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
        StudentPredmetController studentpredmetcontoller;
        public ObservableCollection<StudentDTO> Studenti { get; set; }
        public PredmetDTO SelectedPredmet1 { get; set; }
        public PredmetDTO SelectedPredmet2 { get; set; }
        private PredmetController subjectsController { get; set; }
        public StudentUslov()
        {
            InitializeComponent();
            Predmeti = new ObservableCollection<PredmetDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            subjectsController = new PredmetController();
            studentpredmetcontoller = new StudentPredmetController();

            DataContext = this;
            Update();
        }

        public void Update()
        {
            Predmeti.Clear();
            foreach (Predmet p in subjectsController.GetAllPredmeti()) Predmeti.Add(new PredmetDTO(p));
        }
        /*
                private void BtnSlusajuOba_Click(object sender, RoutedEventArgs e)
                {
                    if(SelectedPredmet1==null || SelectedPredmet2 == null)
                    {
                        MessageBox.Show("Morate izabrati oba predmeta!", "Upozorenje", MessageBoxButton.OK);
                        return;
                    }

                    Studenti.Clear();
                    foreach (Student p in studentpredmetcontoller.SlusajuObaPredmeta(SelectedPredmet1.ToPredmet(), SelectedPredmet2.ToPredmet()))
                    {
                        Studenti.Add(new StudentDTO(p));
                    }

                }

                private void BtnPoloziliJedanNisuDrugi_Click(object sender, RoutedEventArgs e)
                {
                    if (SelectedPredmet1 == null || SelectedPredmet2 == null)
                    {
                        MessageBox.Show("Morate izabrati oba predmeta!", "Upozorenje", MessageBoxButton.OK);
                        return; 
                    }
                    Studenti.Clear();
                    foreach (Student p in studentpredmetcontoller.PaoDrugi(SelectedPredmet1.ToPredmet(), SelectedPredmet2.ToPredmet()))
                    {
                        Studenti.Add(new StudentDTO(p));
                    }

                }
        */

        private void BtnSlusajuOba_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (SelectedPredmet1 == null || SelectedPredmet2 == null)
            {
                string warningMessage = currentLanguage == "en-US"
                    ? "You must select both subjects!"
                    : "Morate izabrati oba predmeta!";
                string warningTitle = currentLanguage == "en-US"
                    ? "Warning"
                    : "Upozorenje";

                MessageBox.Show(warningMessage, warningTitle, MessageBoxButton.OK);
                return;
            }

            Studenti.Clear();
            foreach (Student p in studentpredmetcontoller.SlusajuObaPredmeta(SelectedPredmet1.ToPredmet(), SelectedPredmet2.ToPredmet()))
            {
                Studenti.Add(new StudentDTO(p));
            }
        }

        private void BtnPoloziliJedanNisuDrugi_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (SelectedPredmet1 == null || SelectedPredmet2 == null)
            {
                string warningMessage = currentLanguage == "en-US"
                    ? "You must select both subjects!"
                    : "Morate izabrati oba predmeta!";
                string warningTitle = currentLanguage == "en-US"
                    ? "Warning"
                    : "Upozorenje";

                MessageBox.Show(warningMessage, warningTitle, MessageBoxButton.OK);
                return;
            }

            Studenti.Clear();
            foreach (Student p in studentpredmetcontoller.PaoDrugi(SelectedPredmet1.ToPredmet(), SelectedPredmet2.ToPredmet()))
            {
                Studenti.Add(new StudentDTO(p));
            }
        }



    }
}
