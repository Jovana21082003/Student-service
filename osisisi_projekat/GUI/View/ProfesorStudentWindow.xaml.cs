using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;

namespace GUI.View
{
    public partial class ProfesorStudentWindow : Window
    {
        private readonly StudentPredmetController _studentPredmetController;
        private readonly PredmetController _predmetController;
        private readonly IndeksController _indeksController;

        private List<StudentDTO> _filtriraniStudenti;
        private List<StudentDTO> _sviStudentiDto;

        public ProfesorStudentWindow(ProfesorDTO profesor)
        {
            InitializeComponent();

            _predmetController = new PredmetController();
            _studentPredmetController = new StudentPredmetController();
            _indeksController = new IndeksController();

            UcitajStudente(profesor);
        }

        private void UcitajStudente(ProfesorDTO profesor)
        {
            List<Predmet> sviPredmeti = _predmetController.GetPredaje(profesor.ToProfesor());

            List<Student> studenti = _studentPredmetController.GetSviStudentiSaDuplikatima(sviPredmeti);

            _sviStudentiDto = new List<StudentDTO>();

            foreach (var s in studenti)
            {
                var indeks = _indeksController._indeksi.GetIndeksById(s.IndeksId);
                s.setIndeks(indeks);

                _sviStudentiDto.Add(new StudentDTO(s));
            }

            studentiGrid.ItemsSource = _sviStudentiDto;
        }

        private void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = searchBox.Text.ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                studentiGrid.ItemsSource = _sviStudentiDto;
            }
            else
            {
                _filtriraniStudenti = _sviStudentiDto
                    .Where(s => s.Ime.ToLower().Contains(query)
                             || s.Prezime.ToLower().Contains(query)
                             || s.IndeksString.ToLower().Contains(query))
                    .ToList();

                studentiGrid.ItemsSource = _filtriraniStudenti;
            }
        }
    }
}
