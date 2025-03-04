using System;
using GUI.DTO;
using osisisi_projekat.Controller;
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
using osisisi_projekat.Observer;
using osisisi_projekat.Model;
using System.Collections.ObjectModel;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for DodeljivanjeKatedreProfesoru.xaml
    /// </summary>
    public partial class DodeljivanjeKatedreProfesoru : Window, IObserver
    {
        public ObservableCollection<KatedraDTO> Katedre { get; set; }
        public KatedraDTO SelectedKatedra { get; set; }
        private KatedraController katedreController { get; set; }

        public event Action<KatedraDTO> KatedraSelected;
        public DodeljivanjeKatedreProfesoru()
        {
            InitializeComponent();
            DataContext = this;
            Katedre = new ObservableCollection<KatedraDTO>();
            katedreController = new KatedraController();
            katedreController.Subscribe(this);
            Update();
        }

        public void Update()
        {
            Katedre.Clear();
            foreach (Katedra p in katedreController.GetAllKatedre()) Katedre.Add(new KatedraDTO(p));
            KatedraListBox.ItemsSource = Katedre;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            KatedraSelected?.Invoke(SelectedKatedra);
            this.Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
