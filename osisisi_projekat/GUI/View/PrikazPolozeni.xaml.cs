using GUI.DTO;
using osisisi_projekat.Controller;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;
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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for PrikazPolozeni.xaml
    /// </summary>
    public partial class PrikazPolozeni : Window
    {

        public Action OnOcenaPonistena;


        private readonly StudentDTO _studentDTO;
        private readonly OcenaController _ocenaController;
        private readonly PredmetController _predmetController;
        private readonly StudentController _studentController;

        public PrikazPolozeni(StudentDTO studentDTO)
        {
            InitializeComponent();
            _studentDTO = studentDTO;
            _ocenaController = new OcenaController();
            _predmetController = new PredmetController();
            _studentController = new StudentController();

            LoadPolozeni();

           PonistiButton.Click += PonistiButton_Click;
        }

        private void LoadPolozeni()
        {
            var student = new Student { Id = _studentDTO.Id };

            var oceneStudenta = _ocenaController.SviPolozeniStudent(student);
            var prikazOcena = new List<OcenaDTO>();

            foreach (var ocena in oceneStudenta)
            {
                if (ocena.Ocena >= 6)
                {
                    var predmet = _predmetController.GetPredmetById(ocena.PredmetId);
                    if (predmet != null)
                    {
                        prikazOcena.Add(new OcenaDTO
                        {
                            Id = ocena.Id,
                            PredmetId = predmet.Id,
                            StudentId = student.Id,
                            Ocena = ocena.Ocena,
                            DatumIspita = ocena.DatumIspita,
                            NazivPredmeta = predmet.NazivPredmeta,
                            ESPB = predmet.BrESPB
                        });
                    }
                }
            }

            PolozeniGrid.ItemsSource = prikazOcena;

            if (prikazOcena.Count > 0)
            {
                double prosek = prikazOcena.Average(o => o.Ocena);
                int ukupnoESPB = prikazOcena.Sum(o => o.ESPB);

                ProsekText.Text = prosek.ToString("0.00");
                ESPBText.Text = ukupnoESPB.ToString();
            }
            else
            {
                ProsekText.Text = "-";
                ESPBText.Text = "0";
            }



        }

        
        private void PonistiButton_Click(object sender, RoutedEventArgs e)
        {
            var selektovanaOcena = PolozeniGrid.SelectedItem as OcenaDTO;

            if (selektovanaOcena == null)
            {
                MessageBox.Show("Molimo izaberite ocenu koju želite da poništite.");
                return;
            }

            var rezultat = MessageBox.Show("Da li ste sigurni da želite da poništite ovu ocenu?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (rezultat != MessageBoxResult.Yes)
                return;

            try
            {
                var student = _studentController.GetStudentById(_studentDTO.Id);
                var predmet = _predmetController.GetPredmetById(selektovanaOcena.PredmetId);

                if (student == null || predmet == null)
                {
                    MessageBox.Show("Greška pri pronalaženju podataka o studentu ili predmetu.");
                    return;
                }

                _ocenaController.Undo(student, predmet);

                OnOcenaPonistena?.Invoke();

             
                LoadPolozeni();

                MessageBox.Show("Ocena je uspešno poništena.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške prilikom poništavanja ocene: " + ex.Message);
            }
        }
        
    }


    
}




