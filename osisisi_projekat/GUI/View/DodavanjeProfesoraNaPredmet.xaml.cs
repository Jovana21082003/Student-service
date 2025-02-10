using GUI.DTO;
using osisisi_projekat.Controller;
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
using osisisi_projekat.Model;

namespace GUI.View
{
  
    public partial class DodavanjeProfesoraNaPredmet : Window, IObserver
    {
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ProfesorDTO SelectedProfesor { get; set; }
        private ProfesorController professorsController { get; set; }

        public event Action<ProfesorDTO> ProfesorSelected;
        public DodavanjeProfesoraNaPredmet()
        {
            InitializeComponent();
            DataContext = this;
            Profesori = new ObservableCollection<ProfesorDTO>();
            professorsController = new ProfesorController();
            professorsController.Subscribe(this);
            Update();
        }

        public void Update()
        {
            Profesori.Clear();
            foreach (Profesor p in professorsController.GetAllProfesori()) Profesori.Add(new ProfesorDTO(p));
            ProfesorListBox.ItemsSource = Profesori;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            ProfesorSelected?.Invoke(SelectedProfesor);
            this.Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
