using GUI.DTO;
using osisisi_projekat.Model;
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
using System.Reflection;
using osisisi_projekat.Controller;
using System.ComponentModel;
using System.Windows.Forms;


namespace GUI.View
{
    /// <summary>
    /// Interaction logic for PolaganjePredmetaStudenta.xaml
    /// </summary>
    public partial class PolaganjePredmetaStudenta : Window,INotifyPropertyChanged
    {
        public StudentDTO Student { get; set; }
        public PredmetDTO Predmet { get; set; }

        public bool IsSuccess { get; private set; } = false;

        private int _izabranaOcena;
        public int IzabranaOcena
        {
            get { return _izabranaOcena; }
            set
            {
                if (_izabranaOcena != value)
                {
                    _izabranaOcena = value;
                    OnPropertyChanged(nameof(IzabranaOcena));
                }
            }
        }

        private DateTime _datumpolaganja;

        public DateTime DatumPolaganja
        {
            get { return _datumpolaganja; }
            set
            {
                if (_datumpolaganja != value)
                {
                    _datumpolaganja = value;
                    OnPropertyChanged(nameof(DatumPolaganja));
                }
            }
        }

        private StudentPredmetController studentPredmetController;
        public List<int> Ocene { get; } = new List<int> { 6, 7, 8, 9, 10 };
        public PolaganjePredmetaStudenta()
        {
            InitializeComponent();
        }

        public PolaganjePredmetaStudenta(StudentDTO studentDTO, PredmetDTO  predmetDTO)
        {
            this.Student = new StudentDTO();
            CopyProperties(studentDTO, this.Student);
            this.Predmet = new PredmetDTO();
            CopyProperties(predmetDTO, this.Predmet);
            studentPredmetController = new StudentPredmetController();
            DatumPolaganja = DateTime.Now;
            DataContext = this;
            InitializeComponent();
        }

        // not a deep copy, not a full fix
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            studentPredmetController.Polaganje(Student.ToStudent(), Predmet.ToPredmet(), _izabranaOcena, _datumpolaganja);
            IsSuccess = true;
            this.Close();
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            IsSuccess=false;
            this.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
