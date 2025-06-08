using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.DAO;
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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ProfesorStudentWindow.xaml
    /// </summary>
    public partial class ProfesorStudentWindow : Window
    {
        private readonly StudentPredmetController _controller;
        private readonly PredmetController _predmetController;
        private List<StudentDTO> _sviStudenti; // DTO lista

        public ProfesorStudentWindow(ProfesorDTO profesor)
        {
            InitializeComponent();

           
                _predmetController = new PredmetController();
                _controller = new StudentPredmetController();

                List<Predmet> sviPredmeti = _predmetController.GetPredaje(profesor.ToProfesor());
                List<Student> _sviStudenti = _controller.GetSviStudenti(sviPredmeti);   

          
                studentiGrid.ItemsSource = _sviStudenti;
            DataContext = this;
        }
        /*
        private StudentDTO MapirajStudentUDTO(Student s)
        {
            try
            {
                var indeks = s.getIndeks();

                return new StudentDTO
                {
                    Id = s.Id,
                    Ime = s.Ime,
                    Prezime = s.Prezime,
                    TrenutnaGod = s.TrenutnaGod,
                    Smer = indeks?.Smer,
                    BrojUpisa = indeks?.BrojUpisa,
                    GodUpisa = indeks?.GodUpisa,
                    IndeksString = indeks != null ? $"{indeks.Smer} {indeks.BrojUpisa}/{indeks.GodUpisa}" : ""
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška u mapiranju studenta: " + ex.Message);
                return new StudentDTO
                {
                    Id = s.Id,
                    Ime = s.Ime,
                    Prezime = s.Prezime,
                    IndeksString = "N/A"
                };
            }
        }

        private void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string tekst = searchBox.Text.ToLower();

            var filtrirano = _sviStudenti
                .Where(s => s.Ime.ToLower().Contains(tekst)
                         || s.Prezime.ToLower().Contains(tekst)
                         || s.IndeksString.ToLower().Contains(tekst))
                .ToList();

            studentiGrid.ItemsSource = filtrirano;
        }

        */
    }
}
