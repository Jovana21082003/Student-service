using GUI.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using osisisi_projekat.Observer;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;

namespace GUI.View
{
    
    public partial class AddStudentNaPredmet : Window, IObserver

    {
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }
        public PredmetDTO SelectedPredmet { get; set; }
        private PredmetController subjectsController { get; set; }


        public AddStudentNaPredmet()
        {
            InitializeComponent();
            DataContext = this;
            Predmeti = new ObservableCollection<PredmetDTO>();
            subjectsController = new PredmetController();
            subjectsController.Subscribe(this);
            Update();
        }

        public void Update()
        {
            Predmeti.Clear();
            foreach (Predmet p in subjectsController.GetAllPredmeti())
            {
                //ovo treba ispraviti
                if (p.GodStud==GodinaStudiranja.PRVA) {
                    Predmeti.Add(new PredmetDTO(p));
                }
            }
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {

            if (SelectedPredmet!=null)
            {
               

            }
           
        }

        // Klik za dugme Odustani
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
