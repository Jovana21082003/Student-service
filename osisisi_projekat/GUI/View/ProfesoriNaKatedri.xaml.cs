using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ProfesoriNaKatedri.xaml
    /// </summary>
    public partial class ProfesoriNaKatedri : Window
    {
        private ProfesorController professorsController;
        private KatedraController katedreController;
        public ObservableCollection<ProfesorDTO> Profesori  { get; set; }

        public ProfesorDTO SelectedProfesor { get; set; }
        
        public KatedraDTO Katedra { get; set; }
        public ProfesoriNaKatedri()
        {
            InitializeComponent();
        }

        public ProfesoriNaKatedri(KatedraDTO katedraDTO)
        {
            InitializeComponent();
            professorsController = new ProfesorController();
            katedreController = new KatedraController();
            this.Katedra = new KatedraDTO();
            CopyProperties(katedraDTO, Katedra);
            Profesori = new ObservableCollection<ProfesorDTO>();
            DataContext = this;
            LoadPredmeti();
            
        }

        private void LoadPredmeti()
        {

            Profesori.Clear();

            List<Profesor> profesori = professorsController.GetAllProfesoriNaKatedri(Katedra.ToKatedra());

            foreach (Profesor p in profesori)
            {
                Profesori.Add(new ProfesorDTO(p));

            }


        }
        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }

        private void Sef_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfesor == null)
            {
                MessageBox.Show("Morate izabrati profesora.", "Upozorenje", MessageBoxButton.OK);
            }

            else
            {
                if(SelectedProfesor.GodineStaza >= 5 && (SelectedProfesor.Zvanje=="redovni profesor" || SelectedProfesor.Zvanje == "vanredni profesor"))
                {
                    if (Katedra.getProfesor() != null)
                    {
                        CustomMessageBoxIzmenaSefaKatedre k = new CustomMessageBoxIzmenaSefaKatedre();
                        k.ShowDialog();

                        if (k.IsConfirmed)
                        {

                            katedreController.DodavanjeSefa(Katedra.ToKatedra(), SelectedProfesor.ToProfesor());
                            Close();
                        }
                        else Close();

                    }
                    else
                    {
                        katedreController.DodavanjeSefa(Katedra.ToKatedra(), SelectedProfesor.ToProfesor());
                        Close();
                    }
                }
                else
                {
                    MessageBox.Show("Izabrani profesor ne ispunjava sve uslove za sefa.", "Upozorenje", MessageBoxButton.OK);
                }
            }
        }
    }
}
