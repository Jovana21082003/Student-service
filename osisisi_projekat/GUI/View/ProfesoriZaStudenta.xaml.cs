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
using System.Reflection;
using System.Collections.ObjectModel;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ProfesoriZaStudenta.xaml
    /// </summary>
    public partial class ProfesoriZaStudenta : Window
    {
        private PredmetController predmetController;
        private ProfesorController profesorController;
        private StudentPredmetController studentpredmetController;
        private StudentDTO Student;
        public ObservableCollection<ProfesorDTO> SviProfesori { get; set; }
        public ProfesoriZaStudenta()
        {
            InitializeComponent();
        }

        public ProfesoriZaStudenta(StudentDTO studentDTO)
        {
            predmetController = new PredmetController();
            profesorController = new ProfesorController();
            studentpredmetController = new StudentPredmetController();
            this.Student = new StudentDTO();
            CopyProperties(studentDTO, Student);
            SviProfesori = new ObservableCollection<ProfesorDTO>();
            DataContext = this;
            LoadProfesori();
            InitializeComponent();
        }

        private void LoadProfesori()
        {
           
                SviProfesori.Clear();

                List<Predmet> predmeti = studentpredmetController.GetAllNepolozeniPredmeti(Student.ToStudent());

                foreach (Predmet p in predmeti)
                {

                    Profesor profesor = profesorController.GetProfesorById(p.ProfesorId);

                    if (!SviProfesori.Any(prof => prof.Id == profesor.Id))
                    {
                        SviProfesori.Add(new ProfesorDTO(profesor));
                    }

                }
           

        }

        private static void CopyProperties<T>(T from, T to)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanWrite))
                property.SetValue(to, property.GetValue(from, null), null);
        }
    }
}
