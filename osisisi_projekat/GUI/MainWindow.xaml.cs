
using System.IO;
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
using System.ComponentModel;
using osisisi_projekat.Model;
using osisisi_projekat.Controller;
using osisisi_projekat.DAO;
using osisisi_projekat.Observer;
using GUI.DTO;
using System.Collections.ObjectModel;
using GUI.View;
using System.Drawing.Printing;
using System.Diagnostics;
using Newtonsoft.Json;
using System.Windows.Threading;
using System.IO.Ports;
using GUI.Localization;


namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window, IObserver
    {
        private DispatcherTimer timer;
        private App app;
        public const string SRB = "sr-RS";
        public const string ENG = "en-US";
        public string StatusBarString;

        public ObservableCollection<PredmetDTO> Predmeti { get; set; }
        public ObservableCollection<KatedraDTO> Katedre { get; set; }

        public ObservableCollection<OcenaDTO> Ocene { get; set; }

        private OcenaController ocenaController {  get; set; }  
        public PredmetDTO SelectedPredmet { get; set; }
        public KatedraDTO SelectedKatedra { get; set; }

        private KatedraController katedraController { get; set; }
        private PredmetController subjectsController { get; set; }


        private AdresaController adressaController { get; set; }

        private IndeksController indeksController { get; set; } 

        public ObservableCollection<StudentDTO> Studenti { get; set; }
       public StudentDTO SelectedStudent { get; set; }

        private StudentController studentsController { get; set; }

        public ObservableCollection<ProfesorDTO> Profesori { get; set; }

        public ObservableCollection<IndeksDTO> Indeksi { get; set; }
        public ObservableCollection<AdresaDTO> Adrese { get; set; }
        public ProfesorDTO SelectedProfesor { get; set; }
        private ProfesorController professorsController { get; set; }

        private List<ProfesorDTO> filteredProfesori = new List<ProfesorDTO>();
        private List<StudentDTO> filteredStudenti = new List <StudentDTO>();
        private List<PredmetDTO> filteredPredmeti = new List<PredmetDTO>();
        private List<KatedraDTO> filteredKatedre = new List<KatedraDTO>();
        public MainWindow()
        {

            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1); // osvežava svake sekunde
            timer.Tick += Timer_Tick;
            timer.Start();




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
            Adrese = new ObservableCollection<AdresaDTO>();
            Profesori = new ObservableCollection<ProfesorDTO>();
            Predmeti = new ObservableCollection<PredmetDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            Katedre = new ObservableCollection<KatedraDTO>();
            Indeksi = new ObservableCollection<IndeksDTO>();
            Ocene = new ObservableCollection<OcenaDTO>();

            adressaController = new AdresaController();
            professorsController = new ProfesorController();
            subjectsController = new PredmetController();
            studentsController = new StudentController();
            katedraController = new KatedraController();
            indeksController  = new IndeksController();
            ocenaController = new OcenaController();

            adressaController.Subscribe(this);
            professorsController.Subscribe(this);
            subjectsController.Subscribe(this);
            studentsController.Subscribe(this);
            katedraController.Subscribe(this);
            indeksController.Subscribe(this);
            ocenaController.Subscribe(this);    

            Update();
            app = (App)Application.Current;
            app.ChangeLanguage(SRB);
            

        }


    
        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy. HH:mm:ss");
        }



        public void Update()
        {
            Adrese.Clear();
            Profesori.Clear();
            

            Indeksi.Clear();
            indeksController._indeksi.Reload();


            foreach (Adresa p in adressaController.GetAllAdrese()) Adrese.Add(new AdresaDTO(p));
           

            foreach (Indeks i in indeksController.GetAllIndeksi())
                Indeksi.Add(new IndeksDTO(i));

            Studenti.Clear();
            //STUDENT
            foreach (Student s in studentsController.GetAllStudenti())
            {
                // StudentDTO studentDTO = new StudentDTO(s);

                // Pronađi adresu
                /*   var adresa = Adrese.FirstOrDefault(a => a.Id == s.AdresaId);
                   if (adresa != null)
                   {
                       studentDTO.setAdresaStanovanja(adresa.ToAdresa());
                   }
                */
            List<OcenaNaIspitu>svi = ocenaController.SviPolozeniStudent(s);
                double prosecnaOcena = 0;
                if (svi != null && svi.Count > 0)
                {
                     prosecnaOcena = svi.Average(o => o.Ocena);
                    
                }
                s.Prosek = prosecnaOcena;

         

                // Pronađi indeks
                Indeks indeks = indeksController._indeksi.GetIndeksById(s.IndeksId);
                s.setIndeks(indeks);
                Studenti.Add(new StudentDTO(s));
            }
            filteredStudenti = Studenti.ToList();
            UpdateStudentDataGrid();
            Katedre.Clear();
            foreach (Katedra k in katedraController.GetAllKatedre())
            {
                Profesor profa = professorsController._profesori.GetProfesorById(k.ProfesorId);
                k.setNastavnik(profa);
                Console.WriteLine("ProfesorId: " + k.ProfesorId);
                Katedre.Add(new KatedraDTO(k));


            }
            filteredKatedre = Katedre.ToList();
            UpdateKatedraDataGrid();
            Predmeti.Clear();
            foreach (Predmet p in subjectsController.GetAllPredmeti())
            {
                Profesor profa = professorsController._profesori.GetProfesorById(p.ProfesorId);
                p.setNastavnik(profa);
                Predmeti.Add(new PredmetDTO(p));

            }
            filteredPredmeti = Predmeti.ToList();
            UpdatePredmetDataGrid();

            Profesori.Clear();
            foreach (Profesor p in professorsController.GetAllProfesori()) Profesori.Add(new ProfesorDTO(p));
            filteredProfesori = Profesori.ToList(); //zbog paginacije
            UpdateProfesorDataGrid();



        }

        private void MenuItem_Click_Serbian(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(SRB);
        }

        private void MenuItem_Click_English(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(ENG);
        }

        // File NEW

        private bool isPredmetClicked = false;

        private void Predmet_Clicked(object sender, RoutedEventArgs e)
        {
            isPredmetClicked=true;
            

        }

        private bool isProfesorClicked = false;

        private void Profesor_Clicked(object sender, RoutedEventArgs e)
        {
            isProfesorClicked = true;
            

        }

        private bool isStudentClicked = false;

        private void Student_Clicked(object sender, RoutedEventArgs e)
        {
            isStudentClicked = true;
            

        }

        private bool isKatedraClicked = false;

        private void Katedra_Clicked(object sender, RoutedEventArgs e)
        {
            isKatedraClicked = true;
           

        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Ignorišemo promene koje se dešavaju dok se TabControl tek učitava
            if (TabKatedra.IsSelected)
            {
                Katedra_Clicked(null, null);
                isPredmetClicked = false;
                isProfesorClicked = false;
                isStudentClicked = false;
                
            }
            else if (TabStudenti.IsSelected)
            {
                Student_Clicked(null, null);
                isPredmetClicked = false;
                isProfesorClicked = false;
                isKatedraClicked = false;
               
            }
            else if (TabPredmeti.IsSelected)
            {
                Predmet_Clicked(null, null);
                isProfesorClicked = false;
                isKatedraClicked = false;
                isStudentClicked = false;
                
            }
            else if (TabProfesori.IsSelected) 
            {
                Profesor_Clicked(null, null);
                isKatedraClicked = false;
                isStudentClicked = false;
                isPredmetClicked = false;
               
            }



            if (MainTabControl.SelectedItem is TabItem selectedTab)
            {
                ActiveTabTextBlock.Text = "- " + selectedTab.Header.ToString();
            }



        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Inicijalno postavljanje imena taba
            if (MainTabControl.SelectedItem is TabItem selectedTab)
            {
                ActiveTabTextBlock.Text = "- " + selectedTab.Header.ToString();
            }
        }

        private void DeleteIcon_Click(object sender, RoutedEventArgs e) { 
            
            isDeleteIconClicked = true;
            DeletePredmet();
            DeleteProfesor();
            DeleteStudent();
            DeleteKatedra();
        
        }

        private void EditIcon_Click(object sender, RoutedEventArgs e) { 
            
            isEditIconClicked = true;
            EditKatedra();
            EditStudent();
            EditPredmet();
            EditProfesor();

        }

        private void AddIcon_Click(object sender, RoutedEventArgs e)
        {
            isAddIconClicked = true;
            NewPredmet();
            NewProfesor();
            NewStudent();
            NewKatedra();


        }



        private bool isAddIconClicked = false;
        private void AddIcon_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isAddIconClicked = true;
            NewPredmet();
            NewProfesor();
            NewKatedra();
            NewStudent();
           
        }

        private void NewKatedra()
        {
            if (isAddIconClicked && isKatedraClicked)
            {

                AddKatedra addKatedra = new AddKatedra(katedraController);
                addKatedra.Show();
                addKatedra.Owner = this;
                addKatedra.WindowStartupLocation = WindowStartupLocation.Manual;
                addKatedra.Left = this.Left + (this.Width - addKatedra.Width) / 2;
                addKatedra.Top = this.Top + (this.Height - addKatedra.Height) / 2;
                Update();
                isAddIconClicked = false;
                isKatedraClicked = false;
            }

        }

        private void NewStudent()
        {
            if (isAddIconClicked && isStudentClicked)
            {

                AddStudent addStudent = new AddStudent(studentsController);
                addStudent.Show();
                addStudent.Owner = this;
                addStudent.WindowStartupLocation = WindowStartupLocation.Manual;
                addStudent.Left = this.Left + (this.Width - addStudent.Width) / 2;
                addStudent.Top = this.Top + (this.Height - addStudent.Height) / 2;
                Update();
                isAddIconClicked = false;
                isStudentClicked = false;
            }

        }

        private void NewProfesor()
        {
            if (isAddIconClicked && isProfesorClicked)
            {

                AddProfesor addProfesor = new AddProfesor(professorsController);
                addProfesor.Owner = this;
                addProfesor.WindowStartupLocation = WindowStartupLocation.Manual;
                addProfesor.Left = this.Left + (this.Width - addProfesor.Width) / 2;
                addProfesor.Top = this.Top + (this.Height - addProfesor.Height) / 2;
                addProfesor.Show();
                Update();
                isAddIconClicked = false;
                isProfesorClicked = false;
            }
        }
        private void NewPredmet()
        {
            if (isAddIconClicked && isPredmetClicked)
            {
                
                AddPredmet addPredmet = new AddPredmet(subjectsController);
                addPredmet.Show();
                addPredmet.Owner = this;
                addPredmet.WindowStartupLocation = WindowStartupLocation.Manual;
                addPredmet.Left = this.Left + (this.Width - addPredmet.Width) / 2;
                addPredmet.Top = this.Top + (this.Height - addPredmet.Height) / 2;
                Update();
                isAddIconClicked = false;
                isPredmetClicked = false;
            }
            
        }


        //FILE SAVE
        /*
        public void SaveData()
        {
            try
            {
                var podaci = new
                {
                    Predmeti = Predmeti,
                    Katedre = Katedre,
                    Studenti = Studenti,
                    Profesori = Profesori,
                    Indeksi = Indeksi,
                    Adrese = Adrese
                };

                // Serijalizacija u JSON format
                string json = JsonConvert.SerializeObject(podaci, Formatting.Indented);

                // Sačuvaj u fajl
                File.WriteAllText("podaci.json", json);
                MessageBox.Show("Podaci su uspešno sačuvani!", "Sačuvano", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri čuvanju: " + ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {


            SaveData();


        }

        */

        public void SaveData()
        {
            string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            try
            {
                var podaci = new
                {
                    Predmeti = Predmeti,
                    Katedre = Katedre,
                    Studenti = Studenti,
                    Profesori = Profesori,
                    Indeksi = Indeksi,
                    Adrese = Adrese
                };

                // Serijalizacija u JSON format
                string json = JsonConvert.SerializeObject(podaci, Formatting.Indented);

                // Sačuvaj u fajl
                File.WriteAllText("podaci.json", json);

                string successMessage = currentLanguage == "en-US"
                    ? "Data saved successfully!"
                    : "Podaci su uspešno sačuvani!";
                string successTitle = currentLanguage == "en-US"
                    ? "Saved"
                    : "Sačuvano";

                System.Windows.MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                string errorMessage = currentLanguage == "en-US"
                    ? "Error while saving: " + ex.Message
                    : "Greška pri čuvanju: " + ex.Message;
                string errorTitle = currentLanguage == "en-US"
                    ? "Error"
                    : "Greška";

                System.Windows.MessageBox.Show(errorMessage, errorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }


        //FILE OPEN
        private void OpenStudentiTab_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedItem = TabStudenti;
        }

        private void ShowStudents()
        {
           
        }
        private void OpenPredmetiTab_Click(object sender, RoutedEventArgs e)
        {

           MainTabControl.SelectedItem = TabPredmeti;

        }

        private void OpenProfesoriTab_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedItem = TabProfesori;
        }
       
        private void OpenKatedreTab_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedItem = TabKatedra;
        }

        //FILE CLOSE
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        //EDIT EDIT
        private bool isEditIconClicked = false;
        private void EditIcon_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isEditIconClicked = true;
            EditProfesor();
            EditStudent();
            EditKatedra();
            EditPredmet();
        }
        private void EditPredmet()
        {
            if (isEditIconClicked && SelectedPredmet != null)
            {
                int broj = SelectedPredmet.Id;
                Predmet p = subjectsController._predmeti.GetPredmetById(broj);
                Profesor profa = professorsController._profesori.GetProfesorById(p.ProfesorId);
                SelectedPredmet.setProfesor(profa);
                EditPredmet editPredmet = new EditPredmet(subjectsController, professorsController, SelectedPredmet);
                editPredmet.Owner = this;

                
                editPredmet.WindowStartupLocation = WindowStartupLocation.Manual;

                
                editPredmet.Left = this.Left + (this.Width - editPredmet.Width) / 2;
                editPredmet.Top = this.Top + (this.Height - editPredmet.Height) / 2;
                editPredmet.ShowDialog();
                Update();
                isEditIconClicked = false;

            }
        }
        private void EditStudent()
        {
            if (isEditIconClicked && SelectedStudent != null)
            {
                int broj = SelectedStudent.Id;
                Student s = studentsController._studenti.GetStudentById(broj);
                Adresa a = adressaController._adrese.GetAdresaById(s.AdresaId);
                Indeks i = indeksController._indeksi.GetIndeksById(s.IndeksId);
                if (a != null)
                {
                    SelectedStudent.Ulica = a.Ulica;
                    SelectedStudent.Broj = a.Broj;
                    SelectedStudent.Grad = a.Grad;
                    SelectedStudent.Drzava = a.Drzava;
                }
                if (i != null)
                {
                    SelectedStudent.Smer = i.Smer;
                    SelectedStudent.BrojUpisa = i.BrojUpisa;
                    SelectedStudent.GodUpisa = i.GodUpisa;
                }

                EditStudent editStudent = new EditStudent(studentsController, SelectedStudent, adressaController, indeksController);
                editStudent.Owner = this;
                editStudent.WindowStartupLocation = WindowStartupLocation.Manual;
                editStudent.Left = this.Left + (this.Width - editStudent.Width) / 2;
                editStudent.Top = this.Top + (this.Height - editStudent.Height) / 2;

                bool? result = editStudent.ShowDialog();

                if (result == true) // ako je korisnik sačuvao izmene
                {
                    // Ponovo učitaj studenta iz baze (da bude sve ažurno)
                    Student updatedStudent = studentsController._studenti.GetStudentById(broj);

                    // Izračunaj novi prosek
                    List<OcenaNaIspitu> sveOcene = ocenaController.SviPolozeniStudent(updatedStudent);
                    double noviProsek = sveOcene.Any() ? sveOcene.Average(o => o.Ocena) : 0;

                    // Nađi DTO u ObservableCollection
                    var studentDTO = Studenti.FirstOrDefault(st => st.Id == broj);
                    if (studentDTO != null)
                    {
                        // Postavi novi prosek, ovo treba da podigne PropertyChanged i osveži UI
                        studentDTO.Prosek = noviProsek;

                        // Po potrebi možeš osvežiti i ostale podatke iz updatedStudent ako želiš
                    }
                }

                isEditIconClicked = false;
            }
        }


        private void EditProfesor()
        {
            if (isEditIconClicked && SelectedProfesor != null)
            {
               
                int broj = SelectedProfesor.Id;
                Profesor p=professorsController._profesori.GetProfesorById(broj);
                Adresa a = adressaController._adrese.GetAdresaById(p.AdresaId);

                if (a != null)
                {
                    SelectedProfesor.Ulica = a.Ulica;
                    SelectedProfesor.Broj = a.Broj;
                    SelectedProfesor.Grad = a.Grad;
                    SelectedProfesor.Drzava = a.Drzava;
                }

                Katedra k = katedraController._katedre.GetKatedraById(p.KatedraId);
                SelectedProfesor.setKatedraFakulteta(k);

                EditProfesor editProfesor = new EditProfesor(professorsController, adressaController, katedraController,SelectedProfesor);
                editProfesor.Owner = this;


                editProfesor.WindowStartupLocation = WindowStartupLocation.Manual;


                editProfesor.Left = this.Left + (this.Width - editProfesor.Width) / 2;
                editProfesor.Top = this.Top + (this.Height - editProfesor.Height) / 2;
               
                editProfesor.ShowDialog();
                Update();
                
                isEditIconClicked = false;
            }
           
        }

        private void EditKatedra()
        {
            if (isEditIconClicked && SelectedKatedra != null)
            {

               EditKatedra editKatedra = new EditKatedra(katedraController, SelectedKatedra);
                editKatedra.Owner = this;
                editKatedra.WindowStartupLocation = WindowStartupLocation.Manual;
                editKatedra.Left = this.Left + (this.Width - editKatedra.Width) / 2;
                editKatedra.Top = this.Top + (this.Height - editKatedra.Height) / 2;
                editKatedra.Show();
                Update();
                isEditIconClicked = false;
            }

        }
       

        private bool isDeleteIconClicked = false;
        private void DeleteIcon_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isDeleteIconClicked = true;
            DeletePredmet();
            DeleteStudent();
            DeleteProfesor();
            DeleteKatedra();
        }

     
        
        private void DeletePredmet()
        {
            if (isDeleteIconClicked && SelectedPredmet != null)
            {
                CustomMessageBox dialog = new CustomMessageBox();
                dialog.ShowDialog();

                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (dialog.IsConfirmed)
                {
                    subjectsController.Delete(SelectedPredmet.Id);

                    string successMessage = currentLanguage == "en-US"
                        ? "The subject was successfully deleted."
                        : "Predmet je uspešno obrisan.";
                    string successTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK);
                }
                else
                {
                    string cancelMessage = currentLanguage == "en-US"
                        ? "Deletion was cancelled."
                        : "Brisanje je otkazano.";
                    string cancelTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(cancelMessage, cancelTitle, MessageBoxButton.OK);
                }
                Update();
                isDeleteIconClicked = false;
            }
        }
        private void DeleteStudent()
        {
            if (isDeleteIconClicked && SelectedStudent != null)
            {
                CustomMessageBoxStudent dialog = new CustomMessageBoxStudent();
                dialog.ShowDialog();

                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (dialog.IsConfirmed)
                {
                    studentsController.Delete(SelectedStudent.Id);

                    string successMessage = currentLanguage == "en-US"
                        ? "The student was successfully deleted."
                        : "Student je uspešno obrisan.";
                    string successTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK);
                }
                else
                {
                    string cancelMessage = currentLanguage == "en-US"
                        ? "Deletion was cancelled."
                        : "Brisanje je otkazano.";
                    string cancelTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(cancelMessage, cancelTitle, MessageBoxButton.OK);
                }


                Update();

                isDeleteIconClicked = false;
            }
        }

       

        private void DeleteProfesor()
        {
            if (isDeleteIconClicked && SelectedProfesor != null)
            {
                CustomMessageBoxProf dialog = new CustomMessageBoxProf();
                dialog.ShowDialog();

                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (dialog.IsConfirmed)
                {
                    professorsController.Delete(SelectedProfesor.Id);

                    string successMessage = currentLanguage == "en-US"
                        ? "The professor was successfully deleted."
                        : "Profesor je uspešno obrisan.";
                    string successTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK);
                }
                else
                {
                    string cancelMessage = currentLanguage == "en-US"
                        ? "Deletion was cancelled."
                        : "Brisanje je otkazano.";
                    string cancelTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(cancelMessage, cancelTitle, MessageBoxButton.OK);
                }
                Update();

                isDeleteIconClicked = false;
            }
        }

        private void DeleteKatedra()
        {
            if (isDeleteIconClicked && SelectedKatedra != null)
            {
                CustomMessageBoxKatedra dialog = new CustomMessageBoxKatedra();
                dialog.ShowDialog();


                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (dialog.IsConfirmed)
                {
                    katedraController.Delete(SelectedKatedra.Id);

                    string successMessage = currentLanguage == "en-US"
                        ? "The departmant was successfully deleted."
                        : "Katedra je uspešno obrisan.";
                    string successTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK);
                }
                else
                {
                    string cancelMessage = currentLanguage == "en-US"
                        ? "Deletion was cancelled."
                        : "Brisanje je otkazano.";
                    string cancelTitle = currentLanguage == "en-US"
                        ? "Information"
                        : "Obaveštenje";

                    MessageBox.Show(cancelMessage, cancelTitle, MessageBoxButton.OK);
                }

                Update();

                isDeleteIconClicked = false;
            }
        }
      

        //HELP ABOUT
        private void About_Click(object sender, RoutedEventArgs e)
        {
           
                AboutWindow aboutWindow = new AboutWindow();
                aboutWindow.Owner = this;
                aboutWindow.ShowDialog();
            
        }

        //AKCELERATORI

        private void Akcelerator(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N && isPredmetClicked)
            {
                AddPredmet addPredmet = new AddPredmet(subjectsController);
                addPredmet.Show();
                Update();
                isPredmetClicked = false;

            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N && isProfesorClicked)
            {
                AddProfesor addProfesor = new AddProfesor(professorsController);
                addProfesor.Show();
                Update();
                isProfesorClicked = false;

            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N && isStudentClicked)
            {
                AddStudent addStudent = new AddStudent(studentsController);
                addStudent.Show();
                Update();
                isStudentClicked = false;

            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N && isKatedraClicked)
            {
                AddKatedra addKatedra = new AddKatedra(katedraController);
                addKatedra.Show();
                Update();
                isKatedraClicked = false;

            }//EDITOVANJE
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.E && SelectedPredmet != null)
            {
                int broj = SelectedPredmet.Id;
                Predmet p = subjectsController._predmeti.GetPredmetById(broj);
                Profesor profa = professorsController._profesori.GetProfesorById(p.ProfesorId);
                SelectedPredmet.setProfesor(profa);
                EditPredmet editPredmet = new EditPredmet(subjectsController, professorsController, SelectedPredmet);
                editPredmet.Show();
                Update();
                isEditIconClicked = false;
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.E && SelectedProfesor != null)
            {
                int broj = SelectedProfesor.Id;
                Profesor p = professorsController._profesori.GetProfesorById(broj);
                Adresa a = adressaController._adrese.GetAdresaById(p.AdresaId);


                SelectedProfesor.Ulica = a.Ulica;
                SelectedProfesor.Broj = a.Broj;
                SelectedProfesor.Grad = a.Grad;
                SelectedProfesor.Drzava = a.Drzava;

                EditProfesor editProfesor = new EditProfesor(professorsController, adressaController, katedraController, SelectedProfesor);
                editProfesor.Show();
                Update();
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.E && SelectedKatedra != null)
            {
                EditKatedra editKatedra = new EditKatedra(katedraController, SelectedKatedra);
                editKatedra.Show();
                Update();

            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.E && SelectedStudent != null)
            {
                int broj = SelectedStudent.Id;
                Student s = studentsController._studenti.GetStudentById(broj);
                Adresa a = adressaController._adrese.GetAdresaById(s.AdresaId);
                Indeks i = indeksController._indeksi.GetIndeksById(s.IndeksId);

                if (s != null && a != null && i != null)
                {
                    SelectedStudent.Ulica = a.Ulica;
                    SelectedStudent.Broj = a.Broj;
                    SelectedStudent.Grad = a.Grad;
                    SelectedStudent.Drzava = a.Drzava;

                    SelectedStudent.Smer = i.Smer;
                    SelectedStudent.BrojUpisa = i.BrojUpisa;
                    SelectedStudent.GodUpisa = i.GodUpisa;

                    EditStudent editStudent = new EditStudent(studentsController, SelectedStudent, adressaController, indeksController);
                    editStudent.Show();
                    Update();
                }

                else
                {
                    // Prikazivanje odgovarajuće greške ako su podaci nevalidni
                    Console.WriteLine("Invalid data for student, address, or index.");
                }
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && e.Key == Key.C)
            {
                this.Close();

            }
            //BRISANJE
            /*
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D && SelectedPredmet != null)
            {
                CustomMessageBox dialog = new CustomMessageBox();
                dialog.ShowDialog();

                if (dialog.IsConfirmed)
                {
                    subjectsController.Delete(SelectedPredmet.Id);
                    MessageBox.Show("Predmet je uspešno obrisan.");
                }
                else
                {
                    MessageBox.Show("Brisanje je otkazano.");
                }
                Update();
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D && SelectedProfesor != null)
            {
                CustomMessageBoxProf dialog = new CustomMessageBoxProf();
                dialog.ShowDialog();

                if (dialog.IsConfirmed)
                {
                    professorsController.Delete(SelectedProfesor.Id);
                    MessageBox.Show("Profesor je uspešno obrisan.");
                }
                else
                {
                    MessageBox.Show("Brisanje je otkazano.");
                }
                Update();
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D && SelectedStudent != null)
            {
                CustomMessageBoxStudent dialog = new CustomMessageBoxStudent();
                dialog.ShowDialog();

                if (dialog.IsConfirmed)
                {
                    studentsController.Delete(SelectedStudent.Id);
                    MessageBox.Show("Student je uspešno obrisan.");
                }
                else
                {
                    MessageBox.Show("Brisanje je otkazano.");
                }
                Update();
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D && SelectedKatedra != null)
            {
                CustomMessageBoxKatedra dialog = new CustomMessageBoxKatedra();
                dialog.ShowDialog();

                if (dialog.IsConfirmed)
                {
                    katedraController.Delete(SelectedKatedra.Id);
                    MessageBox.Show("Katedra je uspešno obrisana.");
                }
                else
                {
                    MessageBox.Show("Brisanje je otkazano.");
                }
                Update();
            }
            else if (e.Key == Key.F1)
            {
                AboutWindow about = new AboutWindow();
                about.ShowDialog();

                e.Handled = true;  
            }
        }
        */
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D)
            {
                string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (SelectedPredmet != null)
                {
                    CustomMessageBox dialog = new CustomMessageBox();
                    dialog.ShowDialog();

                    if (dialog.IsConfirmed)
                    {
                        subjectsController.Delete(SelectedPredmet.Id);
                        string successMsg = currentLanguage == "en-US"
                            ? "Subject was successfully deleted."
                            : "Predmet je uspešno obrisan.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(successMsg, infoTitle, MessageBoxButton.OK);
                    }
                    else
                    {
                        string cancelMsg = currentLanguage == "en-US"
                            ? "Deletion was cancelled."
                            : "Brisanje je otkazano.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(cancelMsg, infoTitle, MessageBoxButton.OK);
                    }
                    Update();
                }
                else if (SelectedProfesor != null)
                {
                    CustomMessageBoxProf dialog = new CustomMessageBoxProf();
                    dialog.ShowDialog();

                    if (dialog.IsConfirmed)
                    {
                        professorsController.Delete(SelectedProfesor.Id);
                        string successMsg = currentLanguage == "en-US"
                            ? "Professor was successfully deleted."
                            : "Profesor je uspešno obrisan.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(successMsg, infoTitle, MessageBoxButton.OK);
                    }
                    else
                    {
                        string cancelMsg = currentLanguage == "en-US"
                            ? "Deletion was cancelled."
                            : "Brisanje je otkazano.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(cancelMsg, infoTitle, MessageBoxButton.OK);
                    }
                    Update();
                }
                else if (SelectedStudent != null)
                {
                    CustomMessageBoxStudent dialog = new CustomMessageBoxStudent();
                    dialog.ShowDialog();

                    if (dialog.IsConfirmed)
                    {
                        studentsController.Delete(SelectedStudent.Id);
                        string successMsg = currentLanguage == "en-US"
                            ? "Student was successfully deleted."
                            : "Student je uspešno obrisan.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(successMsg, infoTitle, MessageBoxButton.OK);
                    }
                    else
                    {
                        string cancelMsg = currentLanguage == "en-US"
                            ? "Deletion was cancelled."
                            : "Brisanje je otkazano.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(cancelMsg, infoTitle, MessageBoxButton.OK);
                    }
                    Update();
                }
                else if (SelectedKatedra != null)
                {
                    CustomMessageBoxKatedra dialog = new CustomMessageBoxKatedra();
                    dialog.ShowDialog();

                    if (dialog.IsConfirmed)
                    {
                        katedraController.Delete(SelectedKatedra.Id);
                        string successMsg = currentLanguage == "en-US"
                            ? "Department was successfully deleted."
                            : "Katedra je uspešno obrisana.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(successMsg, infoTitle, MessageBoxButton.OK);
                    }
                    else
                    {
                        string cancelMsg = currentLanguage == "en-US"
                            ? "Deletion was cancelled."
                            : "Brisanje je otkazano.";
                        string infoTitle = currentLanguage == "en-US" ? "Information" : "Obaveštenje";

                        System.Windows.MessageBox.Show(cancelMsg, infoTitle, MessageBoxButton.OK);
                    }
                    Update();
                }
            }
            else if (e.Key == Key.F1)
            {
                AboutWindow about = new AboutWindow();
                about.ShowDialog();

                e.Handled = true;
            }
        }

            //SORITRANJE
            bool nazivRastuce = false;
        private void SortAscendingIconNaziv_Click(object sender, MouseButtonEventArgs e)
        {
            nazivRastuce = true;
            SortBy();

        }


        bool nazivOpadajuce = false;
        private void SortDescendingIconNaziv_Click(object sender, MouseButtonEventArgs e)
        {
            nazivOpadajuce = true;
            SortBy();
        }

        bool ESPBRastuci = false;
        private void SortAscendingIconESPB_Click(object sender, MouseButtonEventArgs e)
        {
            ESPBRastuci = true;
            SortBy();

        }

        bool ESPBOpadajuci = false;
        private void SortDescendingIconESPB_Click(object sender, MouseButtonEventArgs e)
        {
            ESPBOpadajuci = true;
            SortBy();
        }


        bool sifraRastuca = false;
        private void SortAscendingIconSifra_Click(object sender, MouseButtonEventArgs e)
        {
            sifraRastuca = true;
            SortBy();

        }

        bool sifraOpadajuca = false;
        private void SortDescendingIconSifra_Click(object sender, MouseButtonEventArgs e)
        {
            sifraOpadajuca = true;
            SortBy();
        }

        bool godinaRastuca = false;
        private void SortAscendingIconGodina_Click(object sender, MouseButtonEventArgs e)
        {
            godinaRastuca = true;
            SortBy();

        }


        bool godinaOpadajuca = false;
        private void SortDescendingIconGodina_Click(object sender, MouseButtonEventArgs e)
        {
            godinaOpadajuca = true;
            SortBy();
        }


        bool semestarRastuci = false;
        private void SortAscendingIconSemestar_Click(object sender, MouseButtonEventArgs e)
        {
            semestarRastuci = true;
            SortBy();

        }


        bool semestarOpadajuci = false;
        private void SortDescendingIconSemestar_Click(object sender, MouseButtonEventArgs e)
        {
            semestarOpadajuci = true;
            SortBy();
        }
        bool imeRastuce = false;
        private void SortAscendingIconIme_Click(object sender, MouseButtonEventArgs e)
        {
            imeRastuce = true;
            SortBy();
           
        }


        bool imeOpadajuce = false;
        private void SortDescendingIconIme_Click(object sender, MouseButtonEventArgs e)
        {
            imeOpadajuce = true;
            SortBy();
        }

        bool prezimeRastuce = false;
        private void SortAscendingIconPrezime_Click(object sender, MouseButtonEventArgs e)
        {
            prezimeRastuce = true;
            SortBy();

        }


        bool prezimeOpadajuce = false;
        private void SortDescendingIconPrezime_Click(object sender, MouseButtonEventArgs e)
        {
            prezimeOpadajuce = true;
            SortBy();
        }

        bool emailRastuci = false;
        private void SortAscendingIconEmail_Click(object sender, MouseButtonEventArgs e)
        {
            emailRastuci = true;
            SortBy();

        }

        bool emailOpadajuci = false;
        private void SortDescendingIconEmail_Click(object sender, MouseButtonEventArgs e)
        {
            emailOpadajuci = true;
            SortBy();
        }

        bool zvanjeRastuce = false;
        private void SortAscendingIconZvanje_Click(object sender, MouseButtonEventArgs e)
        {
            zvanjeRastuce = true;
            SortBy();

        }

        bool zvanjeOpadajuce = false;
        private void SortDescendingIconZvanje_Click(object sender, MouseButtonEventArgs e)
        {
            zvanjeOpadajuce = true;
            SortBy();
        }

        bool indeksRastuci = false;

        private void SortAscendingIconIndex_Click(object sender, MouseButtonEventArgs e)
        { 
            indeksRastuci =true;
            SortBy();
        }

        bool indeksOpadajuci = false;

        private void SortDescendingIconIndex_Click(object sender, MouseButtonEventArgs e) {
            indeksOpadajuci = true;
            SortBy() ;
        }

        bool statusRastuci = false;
        private void SortAscendingIconStatus_Click(object sender, MouseButtonEventArgs e) {

            statusRastuci = true;
            SortBy();
        }

        bool statusOpadajuci = false;
        
        private void SortDescendingIconStatus_Click(object sender, MouseButtonEventArgs e)
        {
            statusOpadajuci = true;
            SortBy();
        }

        bool prosekRastuci = false;
        private void SortAscendingIconProsek_Click (object sender, MouseButtonEventArgs e) 
        
        {
            prosekRastuci = true;
            SortBy();
        }

        bool prosekOpadajuci = false;

        private void SortDescendingIconProsek_Click(object sender, MouseButtonEventArgs e) 
        {
            prosekOpadajuci = true;
            SortBy();
        }

        private void SortBy()
        {
            if (nazivRastuce)
            {

                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderBy(p => p.NazivPredmeta).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderBy(p => p.NazivPredmeta).ToList();
                }
                nazivRastuce = false;
            }

            if (nazivOpadajuce)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderByDescending(p => p.NazivPredmeta).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderByDescending(p => p.NazivPredmeta).ToList();
                }
                nazivOpadajuce = false;
            }

            if (ESPBRastuci)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderBy(p => p.BrEspb).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderBy(p => p.BrEspb).ToList();
                }
                ESPBRastuci = false;
            }

            if (ESPBOpadajuci)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderByDescending(p => p.BrEspb).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderByDescending(p => p.BrEspb).ToList();
                }
                ESPBOpadajuci = false;
            }

            if (sifraRastuca)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderBy(p => p.PredmetID).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderBy(p => p.PredmetID).ToList();
                }
                sifraRastuca = false;
            }

            if (sifraOpadajuca)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderByDescending(p => p.PredmetID).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderByDescending(p => p.PredmetID).ToList();
                }
                sifraOpadajuca = false;
            }


            if (godinaRastuca)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderBy(p => p.GodinaStudiranja).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderBy(p => p.GodinaStudiranja).ToList();
                }
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderBy(s => s.TrenutnaGod).ToList();
                }
                else
                {
                    filteredStudenti = Studenti.OrderBy(s => s.TrenutnaGod).ToList();
                }
                godinaRastuca = false;
            }

            if (godinaOpadajuca)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderByDescending(p => p.GodinaStudiranja).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderByDescending(p => p.GodinaStudiranja).ToList();
                }
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderByDescending(s => s.TrenutnaGod).ToList();
                }
                else
                { 
                    filteredStudenti = Studenti.OrderByDescending(s => s.TrenutnaGod).ToList();
                }
                godinaOpadajuca = false;
            }

            if (semestarRastuci)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderBy(p => p.SemestarStudija).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderBy(p => p.SemestarStudija).ToList();
                }
                semestarRastuci = false;
            }

            if (semestarOpadajuci)
            {
                if (filteredPredmeti.Count() != 0)
                {
                    filteredPredmeti = filteredPredmeti.OrderByDescending(p => p.SemestarStudija).ToList();
                }
                else
                {
                    filteredPredmeti = Predmeti.OrderByDescending(p => p.SemestarStudija).ToList();
                }
                semestarOpadajuci = false;
            }
            if (imeRastuce)
            {
                if (filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderBy(p => p.Ime).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderBy(p => p.Ime).ToList();
                }

                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderBy(s => s.Ime).ToList();

                }
                else { 
                    filteredStudenti = Studenti.OrderBy(s => s.Ime).ToList();   
                }
                imeRastuce = false;
            }

            if (imeOpadajuce)
            {
                if (filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderByDescending(p => p.Ime).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderByDescending(p => p.Ime).ToList();
                }
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderByDescending(s => s.Ime).ToList();
                }
                else
                {
                    filteredStudenti = Studenti.OrderByDescending(s => s.Ime).ToList();
                }
                imeOpadajuce = false;

                
            }


            if (prezimeRastuce)
            {
                if (filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderBy(p => p.Prezime).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderBy(p => p.Prezime).ToList();
                }
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderBy(s => s.Prezime).ToList();
                }
                else
                {
                    filteredStudenti = Studenti.OrderBy(s => s.Prezime).ToList();
                }


                prezimeRastuce = false;

            }

            if (prezimeOpadajuce)
            {
                if (filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderByDescending(p => p.Prezime).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderByDescending(p => p.Prezime).ToList();
                }
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderByDescending(s => s.Prezime).ToList();
                }
                else 
                {
                    filteredStudenti = Studenti.OrderByDescending(s => s.Prezime).ToList();
                }
                prezimeOpadajuce = false;
            }

            if (emailRastuci)
            {
                if (filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderBy(p => p.Email).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderBy(p => p.Email).ToList();
                }
                emailRastuci = false;
            }

            if (emailOpadajuci)
            {
                if(filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderByDescending(p => p.Email).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderByDescending(p => p.Email).ToList();
                }
                emailOpadajuci = false;
            }

            if (zvanjeRastuce)
            {

                if(filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderBy(p => p.Zvanje).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderBy(p => p.Zvanje).ToList();
                }
                zvanjeRastuce = false;
            }

            if (zvanjeOpadajuce)
            {
                if (filteredProfesori.Count() != 0)
                {
                    filteredProfesori = filteredProfesori.OrderByDescending(p => p.Zvanje).ToList();
                }
                else
                {
                    filteredProfesori = Profesori.OrderByDescending(p => p.Zvanje).ToList();
                }
                zvanjeOpadajuce = false;
            }

            if (indeksRastuci)
            { 
                if(filteredStudenti.Count() != 0) 
                {
                    filteredStudenti = filteredStudenti.OrderBy (s => s.IndeksString).ToList(); 
                }
                else
                {
                    filteredStudenti = Studenti.OrderBy(s => s.IndeksString).ToList();
                }
                indeksRastuci = false;

            }

            if (indeksOpadajuci)
            {
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderByDescending(s => s.IndeksString).ToList();
                }
                else
                {
                    filteredStudenti = Studenti.OrderByDescending(s => s.IndeksString).ToList();
                }
                indeksOpadajuci = false;

            }

            if (statusRastuci)
            {
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderBy(s => s.StatusStudiranja).ToList();
                }
                else
                {
                    filteredStudenti = Studenti.OrderBy(s => s.StatusStudiranja).ToList();
                }
                statusRastuci = false;
            }

            if (statusOpadajuci)
            {
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderByDescending(s => s.StatusStudiranja).ToList();
                }
                else
                {
                    filteredStudenti = Studenti.OrderByDescending(s => s.StatusStudiranja).ToList();
                }
                statusOpadajuci = false;
            
            }

            if (prosekRastuci)
            {
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderBy(s => s.Prosek).ToList();
                }
                else 
                {
                    filteredStudenti = Studenti.OrderBy(s => s.Prosek).ToList();
                }
                prosekRastuci = false;    
            }

            if (prosekOpadajuci) 
            {
                if (filteredStudenti.Count() != 0)
                {
                    filteredStudenti = filteredStudenti.OrderByDescending(s => s.Prosek).ToList();

                }
                else 
                {
                    filteredStudenti = Studenti.OrderByDescending(s => s.Prosek).ToList();
                }
                prosekOpadajuci = false;
            }


            UpdateStudentDataGrid();
            UpdateProfesorDataGrid();
            UpdatePredmetDataGrid();
            
        }
        
        private void DataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        { 
            e.Handled = true;
            
            SortBy();   

        }


        //FILTRIRANJE
        
        
        private void SearchIcon_Click(object sender, MouseButtonEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower(); //pretraga je nezavisna od malih/velikih slova
            //  var words = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); //splitovanje unetog stringa
            var parts = searchText.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(w => w.Trim().ToLower())
                                 .ToArray();

            if (isProfesorClicked)
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    filteredProfesori = Profesori.ToList(); // Vrati sve profesore
                }
                else if (parts.Length == 1)
                {
                    filteredProfesori = Profesori.Where(p => p.Prezime.ToLower().Contains(parts[0])).ToList();
                }
                else if (parts.Length == 2)
                {
                    filteredProfesori = Profesori.Where(p =>
                        p.Prezime.ToLower().Contains(parts[0]) && p.Ime.ToLower().Contains(parts[1])
                    ).ToList();
                }
                else
                {
                    MessageBox.Show("Pretraga profesora može da bude samo za jednu ili dve reči.");
                }

                currentPageProfesor = 1;
                isProfesorClicked = false;
                
                UpdateProfesorDataGrid();

            }

            if (isPredmetClicked)
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    filteredPredmeti = Predmeti.ToList();
                }
                else if (parts.Length == 1)
                {
                    filteredPredmeti = Predmeti.Where(p => p.NazivPredmeta.ToLower().Contains(parts[0])).ToList();
                }
                else if (parts.Length == 2)
                {
                    filteredPredmeti = Predmeti.Where(p => p.NazivPredmeta.ToLower().Contains(parts[0]) && p.PredmetID.ToLower().Contains(parts[1])).ToList();
                }
                else
                {
                    MessageBox.Show("Pretraga predmeta može da bude samo za jednu ili dve reči.");
                }
                currentPagePredmet = 1;
                isPredmetClicked = false;
                UpdatePredmetDataGrid();
            }

           
            if (isStudentClicked)
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {

                    filteredStudenti = Studenti.ToList();
                    currentPageStudent = 1;      
                    isStudentClicked = false;    
                    UpdateStudentDataGrid();

                }
                else
                {
                    

                    if (parts.Length == 1)
                    {
                        // Samo prezime
                        filteredStudenti = Studenti.Where(s =>
                            s.Prezime != null && s.Prezime.ToLower().Contains(parts[0])
                        ).ToList();
                    }
                    else if (parts.Length == 2)
                    {
                        // Prezime i ime
                        filteredStudenti = Studenti.Where(s =>
                            s.Prezime != null && s.Prezime.ToLower().Contains(parts[0]) &&
                            s.Ime != null && s.Ime.ToLower().Contains(parts[1])
                        ).ToList();
                    }
                    else if (parts.Length == 3)
                    {
                        filteredStudenti = Studenti.Where(s =>
                            s.IndeksString != null && s.IndeksString.ToLower().Replace(" ", "").Contains(parts[0].Replace(" ", "")) &&
                            s.Ime != null && s.Ime.ToLower().Contains(parts[1]) &&
                            s.Prezime != null && s.Prezime.ToLower().Contains(parts[2])
                        ).ToList();
                    }

                    currentPageStudent = 1;
                    isStudentClicked = false;
                    UpdateStudentDataGrid();

                    StudentiDataGrid.SelectedItem = null;
                }

            }

        
        
          



        }

        //PAGINACIJA
        private int currentPageStudent = 1;
        private int currentPageProfesor = 1;
        private int currentPagePredmet = 1;
        private int currentPageKatedra = 1;
        private const int itemsPerPage = 10; // Broj stavki po stranici
        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)filteredProfesori.Count / itemsPerPage);
            if (currentPageProfesor < totalPages)
            {
                currentPageProfesor++;
                UpdateProfesorDataGrid();
            }
        }


        private void PreviousPage_Click(object sender, RoutedEventArgs e)
        {
            if (currentPageProfesor > 1)
            {
                currentPageProfesor--;
                UpdateProfesorDataGrid();
            }
        }

        private void PreviousPagePredmet_Click(object sender, RoutedEventArgs e)
        {
            if (currentPagePredmet > 1)
            {
                currentPagePredmet--;
                UpdatePredmetDataGrid();
            }
        }
        private void NextPagePredmet_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)filteredPredmeti.Count / itemsPerPage);
            if (currentPagePredmet < totalPages)
            {
                currentPagePredmet++;
                UpdatePredmetDataGrid();
            }
        }

        private void PreviousPageKatedra_Click(object sender, RoutedEventArgs e)
        {
            if (currentPageKatedra > 1)
            {
                currentPageKatedra--;
                UpdateKatedraDataGrid();
            }
        }

        private void NextPageKatedra_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)filteredKatedre.Count / itemsPerPage);
            if (currentPageKatedra < totalPages)
            {
                currentPageKatedra++;
                UpdateKatedraDataGrid();
            }
        }


        private void PreviousPageStudnet_Click(object sender, RoutedEventArgs e)
        {
            if (currentPageStudent > 1)
            {
                currentPageStudent--;
                UpdateStudentDataGrid();
            }
        } 

        private void NextPageStudent_Click(object sender, RoutedEventArgs e) 
        {
            int totalPages = (int)Math.Ceiling((double)filteredStudenti.Count / itemsPerPage);
            if(currentPageStudent < totalPages)
            {
                currentPageStudent++;
                UpdateStudentDataGrid();
            }
        }

            private void UpdateProfesorDataGrid()
        {
            var paginatedData = filteredProfesori.Skip((currentPageProfesor - 1) * itemsPerPage).Take(itemsPerPage).ToList();
            ProfesoriDataGrid.ItemsSource = paginatedData;     
        }

        private void UpdatePredmetDataGrid()
        {
            var paginatedData = filteredPredmeti.Skip((currentPagePredmet - 1) * itemsPerPage).Take(itemsPerPage).ToList();
           PredmetiDataGrid.ItemsSource = paginatedData;
        }

        private void UpdateKatedraDataGrid() 
        {
            var paginatedData = filteredKatedre.Skip((currentPageKatedra - 1) * itemsPerPage).Take(itemsPerPage).ToList();
           KatedreDataGrid.ItemsSource = paginatedData;
        }

        private void UpdateStudentDataGrid() 
        {

            var paginatedData = filteredStudenti.Skip((currentPageStudent - 1) * itemsPerPage).Take(itemsPerPage).ToList();
          StudentiDataGrid.ItemsSource = paginatedData;
        }

        private void PreviousPageButton3_Click(object sender, RoutedEventArgs e)
        {

        }

        bool isPrikazClicked = false;
        private void Predmeti_na_Katedri_Click(object sender, RoutedEventArgs e)
        {
            isPrikazClicked = true;
            prikaziPredmete();
        }

        private void prikaziPredmete()
        {
            if (isPrikazClicked && SelectedKatedra != null)
            {

                PredmetiNaKatedri k = new PredmetiNaKatedri(SelectedKatedra);
                k.Show();
                isPrikazClicked = false;
                Update();
                

            }
        }

        bool isPrikazProfesoraClicked = false;
        private void Profesori_na_Katedri_Click(object sender, RoutedEventArgs e)
        {
            isPrikazProfesoraClicked = true;
            prikaziProfesora();
        }

        private void prikaziProfesora()
        {
            if (isPrikazProfesoraClicked && SelectedKatedra != null)
            {
               int sefId = -1;

                if (SelectedKatedra.getProfesor() != null) {
                    sefId = SelectedKatedra.getProfesor().Id;
                }

                Profesor p = new Profesor();

                if (sefId != -1)
                {
                   p = professorsController.GetProfesorById(sefId);
                }
               
                ProfesoriNaKatedri k = new ProfesoriNaKatedri(SelectedKatedra, new ProfesorDTO(p));
                k.ShowDialog();
                isPrikazClicked = false;
                Update();
            }
        }

        bool openstudentprofesor = false;

        private void OpenStudentProfesori_Click(object sender, RoutedEventArgs e)
        {
            openstudentprofesor = true;
            prikaziProfesore();
        }
        /*
        private void prikaziProfesore()
        {
            if (openstudentprofesor && SelectedStudent != null)
            {

                ProfesoriZaStudenta k = new ProfesoriZaStudenta(SelectedStudent);
                k.Show();
                openstudentprofesor = false;
            }
            else if (openstudentprofesor && SelectedStudent == null)
            {
                MessageBox.Show("Morate izabrati studenta!", "Upozorenje", MessageBoxButton.OK);
            }

        }*/
        private void prikaziProfesore()
        {
            string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (openstudentprofesor && SelectedStudent != null)
            {
                ProfesoriZaStudenta k = new ProfesoriZaStudenta(SelectedStudent);
                k.Show();
                openstudentprofesor = false;
            }
            else if (openstudentprofesor && SelectedStudent == null)
            {
                string warningMessage = currentLanguage == "en-US"
                    ? "You must select a student!"
                    : "Morate izabrati studenta!";
                string warningTitle = currentLanguage == "en-US"
                    ? "Warning"
                    : "Upozorenje";

                System.Windows.MessageBox.Show(warningMessage, warningTitle, MessageBoxButton.OK);
            }
        }

        //funkcija za open profesor student

        /*
        private void OpenProfesorStudent_Click(object sender, RoutedEventArgs e)
        {
          
            if (SelectedProfesor != null)
            {
                ProfesorStudentWindow window = new ProfesorStudentWindow(SelectedProfesor);
                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Morate selektovati profesora.");
            }
        }

        */

        private void OpenProfesorStudent_Click(object sender, RoutedEventArgs e)
        {
            string currentLanguage = (System.Windows.Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

            if (SelectedProfesor != null)
            {
                ProfesorStudentWindow window = new ProfesorStudentWindow(SelectedProfesor);
                window.ShowDialog();
            }
            else
            {
                string warningMessage = currentLanguage == "en-US"
                    ? "You must select a professor."
                    : "Morate selektovati profesora.";
                string warningTitle = currentLanguage == "en-US"
                    ? "Warning"
                    : "Upozorenje";

                System.Windows.MessageBox.Show(warningMessage, warningTitle, MessageBoxButton.OK);
            }
        }

        private void OpenStudentUslovPredmet_Click(object sender, RoutedEventArgs e)
        {
            StudentUslov k = new StudentUslov();
            k.Show();
        }
}
}
