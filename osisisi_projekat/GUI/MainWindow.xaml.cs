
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
using System.Windows.Navigation;
using System.Windows.Shapes;

using osisisi_projekat.Model;
using osisisi_projekat.Controller;
using osisisi_projekat.DAO;
using osisisi_projekat.Observer;
using GUI.DTO;
using System.Collections.ObjectModel;
using GUI.View;

namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }

        public PredmetDTO SelectedPredmet { get; set; }
        private PredmetController subjectsController { get; set; }


        public ObservableCollection<StudentDTO> Studenti { get; set; }
        public StudentDTO SelectedStudent { get; set; }

        private StudentController subjectsController1 { get; set; }

        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ProfesorDTO SelectedProfesor { get; set; }
        private ProfesorController professorsController { get; set; }

        public MainWindow()
        {

            InitializeComponent();
            // Dobavljanje dimenzija ekrana
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;

            // Postavljanje dimenzija prozora na 3/4 širine i visine ekrana
            this.Width = screenWidth * 0.75;
            this.Height = screenHeight * 0.75;

            // Centriranje prozora na ekran
            this.Left = (screenWidth - this.Width) / 2;
            this.Top = (screenHeight - this.Height) / 2;

            DataContext = this;
            Predmeti = new ObservableCollection<PredmetDTO>();

            Studenti = new ObservableCollection<StudentDTO>();

            subjectsController = new PredmetController();
            subjectsController.Subscribe(this);
            

            subjectsController1 = new StudentController();
            subjectsController1.Subscribe(this);

            subjectsController = new PredmetController();
            subjectsController.Subscribe(this);

            
            Profesori = new ObservableCollection<ProfesorDTO>();
            professorsController = new ProfesorController();
            //professorsController.Subscribe(this);

            Update();

        }
       
        public void Update()
        {
            Studenti.Clear();
            foreach (Student s in subjectsController1.GetAllStudenti()) Studenti.Add(new StudentDTO(s));
            Predmeti.Clear();
            foreach (Predmet p in subjectsController.GetAllPredmeti()) Predmeti.Add(new PredmetDTO(p));
            Profesori.Clear();
            foreach (Profesor p in professorsController.GetAllProfesori()) Profesori.Add(new ProfesorDTO(p));
        }

        // File NEW
        private void NewStudent_Click(object sender, RoutedEventArgs e)
        {
            AddStudent addStudent = new AddStudent(subjectsController1);
            addStudent.Show();
        }

        private void NewPredmet_Click(object sender, RoutedEventArgs e)
        {
            AddPredmet addPredmet = new AddPredmet(subjectsController);
            addPredmet.Show();
        }

        private void NewProfesor_Click(object sender, RoutedEventArgs e)
        {

        }
        
        private void NewKatedra_Click(object sender, RoutedEventArgs e)
        {

        }
        //FILE SAVE
        private void Save_Click(object sender, RoutedEventArgs e)
        {

        }
        //FILE OPEN
        private void OpenStudentiTab_Click(object sender, RoutedEventArgs e)
        {

        }
        private void OpenPredmetiTab_Click(object sender, RoutedEventArgs e)
        {

        }

        private void OpenProfesoriTab_Click(object sender, RoutedEventArgs e)
        {

        }
       
        private void OpenKatedreTab_Click(object sender, RoutedEventArgs e)
        {

        }

        //FILE CLOSE
        private void Close_Click(object sender, RoutedEventArgs e)
        {

        }

        //EDIT EDIT
        private void EditStudent_Click(object sender, RoutedEventArgs e)
        {

        }

        private void EditPredmet_Click(object sender, RoutedEventArgs e)
        {

        }

        private void EditProfesor_Click(object sender, RoutedEventArgs e)
        {

        }

        private void EditKatedra_Click(object sender, RoutedEventArgs e)
        {

        }

        //EDIT DELETE

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {

        }
        private bool isDeleteIconClicked = false;
        private bool isPredmetClicked = false;
        private void DeleteIcon_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isDeleteIconClicked = true;
            DeletePredmet();
            DeleteProfesor();
        }

        
        private void Predmet_Click(object sender, RoutedEventArgs e)
        {
            isPredmetClicked = true;
            DeletePredmet();
            
        }

        private void  DeletePredmet()
        {
            if(isDeleteIconClicked && isPredmetClicked)
            {
                if (SelectedPredmet == null)
                {
                    MessageBox.Show("Odaberite predmet za brisanje");
                }
                else
                {
                    subjectsController.Delete(SelectedPredmet.Id);
                }
                isDeleteIconClicked = false;
                isPredmetClicked = false;

             }
        }
        private void DeletePredmet_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPredmet == null)
            {
                MessageBox.Show("Odaberite predmet za brisanje");
            }
            else
            {
                subjectsController.Delete(SelectedPredmet.Id);
            }
        }
       
        private bool isProfesorClicked = false;


        private void Profesor_Click(object sender, RoutedEventArgs e)
        {
            isProfesorClicked = true;
            DeleteProfesor();
        }

        private void DeleteProfesor()
        {
            if (isDeleteIconClicked && isProfesorClicked)
            {
                if (SelectedProfesor == null)
                {
                    MessageBox.Show("Odaberite profesora za brisanje");
                }
                else
                {
                    subjectsController.Delete(SelectedProfesor.Id);
                }
                isDeleteIconClicked = false;
                isProfesorClicked = false;

            }
        }
        private void DeleteProfesor_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfesor == null)
            {
                MessageBox.Show("Odaberite profesora za brisanje");
            }
            else
            {
                professorsController.Delete(SelectedProfesor.Id);
            }
        }

        private void DeleteKatedra_Click(object sender, RoutedEventArgs e)
        {

        }

        //HELP ABOUT
        private void About_Click(object sender, RoutedEventArgs e)
        {

        }

       

    }
}
