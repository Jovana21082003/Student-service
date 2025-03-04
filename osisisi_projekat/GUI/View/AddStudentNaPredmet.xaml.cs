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
using System.Reflection;

namespace GUI.View
{
    
    public partial class AddStudentNaPredmet : Window, IObserver

    {
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }
        public PredmetDTO SelectedPredmet { get; set; }
        private PredmetController subjectsController { get; set; }
        private StudentPredmetController studentpredmetController { get; set; }
        private StudentDTO studentDTO { get; set; }

        private StudentPredmetDTO studentpredmet { get; set; }
        public AddStudentNaPredmet(StudentDTO s)
        {
            InitializeComponent();
            DataContext = this;
            studentDTO = new StudentDTO();
            studentpredmet = new StudentPredmetDTO();
            CopyProperties(s, studentDTO);
            Predmeti = new ObservableCollection<PredmetDTO>();
            subjectsController = new PredmetController();
            studentpredmetController = new StudentPredmetController();
            subjectsController.Subscribe(this);
            Update();
        }
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }

        public void Update()
        {
            Predmeti.Clear();
            foreach (Predmet p in subjectsController.GetAllPredmeti())
            { 
                if (p.GodStud==studentDTO.TrenutnaGod && !Nepolozen(p) && !Polozen(p)) {
                    Predmeti.Add(new PredmetDTO(p));
                }
            }
        }

        private bool Nepolozen(Predmet p)
        {
            bool nalazi_se = false;

           
                if (studentDTO.getSpisakNepolozenihOcena()!=null)
                {
                    foreach (Predmet n in studentDTO.getSpisakNepolozenihOcena())
                    {

                        if (p.Id == n.Id)
                        {
                            nalazi_se = true;
                        }

                    }
                }

           
            return nalazi_se;
        }

        private bool Polozen(Predmet p)
        {
            bool nalazi_se = false;


            if (studentDTO.getSpisakPolozenihOcena() != null)
            {
                foreach (OcenaNaIspitu n in studentDTO.getSpisakPolozenihOcena())
                {
                    
                        if (p.Id == n.PredmetId)
                        {
                            nalazi_se = true;
                        }
                    
                }
            }

            return nalazi_se;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {

            if (SelectedPredmet!=null)
            {
                studentpredmetController.Add(studentDTO.ToStudent(), SelectedPredmet.ToPredmet());
               
            }
           
        }

        // Klik za dugme Odustani
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
