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
using System.Reflection;
using osisisi_projekat.Model;


namespace GUI.View
{
    /// <summary>
    /// Interaction logic for PredmetiNaKatedri.xaml
    /// </summary>
    public partial class PredmetiNaKatedri : Window
    {
        private ProfesorController professorsController;
        private PredmetController predmetController;
        public ObservableCollection<PredmetDTO> DostupniPredmeti { get; set; }

        public KatedraDTO Katedra { get; set; }
        public PredmetiNaKatedri()
        {
            InitializeComponent();
        }

        public PredmetiNaKatedri(KatedraDTO katedraDTO)
        {
            professorsController = new ProfesorController();
            predmetController = new PredmetController();
            this.Katedra = new KatedraDTO();
            CopyProperties(katedraDTO, Katedra);
            DostupniPredmeti = new ObservableCollection<PredmetDTO> ();
            DataContext = this;
            LoadPredmeti();
            InitializeComponent();
        }
       
        private void LoadPredmeti()
        {

            DostupniPredmeti.Clear();
            List<Predmet> pomocna = new List<Predmet>();

            List<Profesor> profesori = professorsController.GetAllProfesoriNaKatedri(Katedra.ToKatedra());

            foreach(Profesor p in profesori)
            {
                List<Predmet> predmeti = predmetController.GetPredaje(p);

                
                    foreach(Predmet m in predmeti)
                    {
                        pomocna.Add(m);
                    }
                
            }

            foreach (Predmet p in pomocna)
            {
                Profesor profa = professorsController._profesori.GetProfesorById(p.ProfesorId);
                p.setNastavnik(profa);
                DostupniPredmeti.Add(new PredmetDTO(p));
            }

        }
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }

        private void PredmetiDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

       
    }
}
