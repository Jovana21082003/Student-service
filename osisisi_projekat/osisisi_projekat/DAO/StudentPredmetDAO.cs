using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Model;
using osisisi_projekat.Observer;
using osisisi_projekat.Storage;


namespace osisisi_projekat.DAO
{
    public class StudentPredmetDAO
    {
        private readonly List<StudentPredmet> _nepolozeni;
        private readonly Storage<StudentPredmet> _storage;

        public readonly PredmetDAO _predmetDAO;
        private readonly ProfesorDAO _profesorDAO;
        public readonly StudentDao _studentDao;
        public readonly OcenaDAO _ocenaDAO;

        public Subject _subject;

        public StudentPredmetDAO()
        {

            _storage = new Storage<StudentPredmet>("Nepolozeni.txt");
            _nepolozeni = _storage.Load();

            _predmetDAO = new PredmetDAO();
            _studentDao = new StudentDao();
            _ocenaDAO = new OcenaDAO();
            _profesorDAO = new ProfesorDAO();
            _subject = new Subject();


        }


        private int GenerateId()
        {
            if (_nepolozeni.Count == 0) return 0;
            return _nepolozeni[_nepolozeni.Count - 1].Id + 1;
        }

        public List<StudentPredmet> GetAllNepolozeni()
        {
            return _nepolozeni;
        }

        //profesorStudent tacka
        public List<Student> GetSviStudenti(List<Predmet> p)
        {
            List<int> studentiIds = new List<int>();

            List<StudentPredmet> nepolozeni = GetAllNepolozeni();

            foreach (Predmet predmet in p)
            {
                foreach (StudentPredmet sp in nepolozeni)
                {
                    if (sp.PredmetId == predmet.Id && !studentiIds.Contains(sp.StudentId))
                    {
                        studentiIds.Add(sp.StudentId);
                    }
                }
            }

            List<Student>studenti = _studentDao.GetAllStudenti();
            List<Student> trazeni = new List<Student>();

            foreach (Student s in studenti)
            {
                if (studentiIds.Contains(s.Id))
                {
                    trazeni.Add(s);
                }
            }
            return trazeni;

        }



        public StudentPredmet GetStudentPredmetById(int id)
        {
            return _nepolozeni.Find(s => s.Id == id);
        }

        //Dobavljanje svih nepolozenih predmeta za odredjenog studenta

        public List<Predmet> dobaviNepolozenePredmete(Student s)
        {
            List<Predmet> sviNepolozeni = new List<Predmet>();

            foreach (StudentPredmet odnos in _nepolozeni){

                if (odnos.StudentId == s.Id)
                {
                    Predmet p = _predmetDAO.GetPredmetById(odnos.PredmetId);
                   
                    if(p!= null)
                    {
                        sviNepolozeni.Add(p);   

                    }
                }
            }

            s.setSpisakNepolozenihOcena(sviNepolozeni);
            return sviNepolozeni;
        }
        
        // Dobavljanje svih studenata koji nisu polozili predmet

        public List<Student>dobaviStudenteZaPredmet(Predmet p)
        {
            List<Student> sviNepolozeni = new List<Student>();

            foreach (StudentPredmet odnos in _nepolozeni)
            {

                if (odnos.PredmetId == p.Id)
                {
                    Student s = _studentDao.GetStudentById(odnos.StudentId);

                    if (s != null)
                    {
                        sviNepolozeni.Add(s);

                    }
                }
            }

            p.setSpisakPali(sviNepolozeni);
            return sviNepolozeni;
        }

        // Provera da li se nalazi u spisku nepolozenih odgovarajuci odnos student-predmet

        public StudentPredmet dobaviOdnos(Student s, Predmet p)
        {

            foreach (StudentPredmet o in _nepolozeni)
            {

                if (o.PredmetId == p.Id && o.StudentId == s.Id)
                {
                    return o;
                }
                
            }
            return null;

        }

        //Dodavanje spoja student-predmet
        public void AddNepolozeni(Student  s, Predmet p)
        {
            int id = GenerateId();

            StudentPredmet odnos = dobaviOdnos(s, p);

            if (odnos == null)
            {
                StudentPredmet polaganje = new StudentPredmet(id, s.Id, p.Id);
                _nepolozeni.Add(polaganje);
                _storage.Save(_nepolozeni);
                List<Predmet> predemti = dobaviNepolozenePredmete(s);
                List<Student> studenti = dobaviStudenteZaPredmet(p);
                return;
            }
           
            return;
            
        }

        //Uklanjanje spoja student-predmet

        public StudentPredmet RemoveStudentPredmet(int id)
        {
            StudentPredmet s = GetStudentPredmetById(id);
            if (s == null) return null;
            _nepolozeni.Remove(s);
            _storage.Save(_nepolozeni);
            return s;
        }

        //Situacija kada student prestane da slusa predmet
        public void UkloniNepolozeni(Student s, Predmet p)
        {
            StudentPredmet odnos = dobaviOdnos(s, p);

            if(odnos == null)
            {
                return;
            }
            
            //uklanjanje iz odnosa
            RemoveStudentPredmet(odnos.Id);

            //azuriranje lista
            List<Predmet> predemti = dobaviNepolozenePredmete(s);
            List<Student> studenti = dobaviStudenteZaPredmet(p);

        }

        //Situacija kada student polozi predmet

        public void PolozioPredmet(Student s, Predmet p, int ocena, DateTime datum)
        {
            StudentPredmet odnos = dobaviOdnos(s, p);

            if(odnos == null)
            {
                return;

            }
            RemoveStudentPredmet(odnos.Id);
            List<Predmet> predemti = dobaviNepolozenePredmete(s);
            List<Student> studenti = dobaviStudenteZaPredmet(p);
            _ocenaDAO.polozio(s,p,ocena,datum);

        }


        //Trazenje studentaa koji nisu polozili oba predmeta

        public List<Student> NijePolozioOba(Predmet p1, Predmet p2)
        {
            List<Student> studenti = new List<Student>();

            if (p1 == null || p2 == null)
                return studenti;

            // Skupovi studenata koji nisu položili p1 i p2
            List<int> nepoloziliP1 = new List<int>();
            List<int> nepoloziliP2 = new List<int>();
            List<int> zajednickiIds = new List<int>();

            foreach (StudentPredmet o in _nepolozeni)
            {
                if (o.PredmetId == p1.Id)
                    nepoloziliP1.Add(o.StudentId);
                else if (o.PredmetId == p2.Id)
                    nepoloziliP2.Add(o.StudentId);
            }

            foreach (int id in nepoloziliP1)
            {
                if (nepoloziliP2.Contains(id))
                {
                    zajednickiIds.Add(id);
                }
            }

            foreach (int id in zajednickiIds)
            {
                Student s = _studentDao.GetStudentById(id);
                if (s != null)
                    studenti.Add(s);
            }

            return studenti;
        }


        //Nije polozio jedan ali jeste drugi - nije polozio drugi, ali jeste prvi
        public List<Student> NijePolozioDrugi(Predmet p1, Predmet p2)
        {
            List<Student> studenti = new List<Student>();
            HashSet<int> nepoloziliDrugiIds = new HashSet<int>();

            // Pronađi studente koji nisu položili drugi predmet (p2)
            if (p2 != null)
            {
                foreach (StudentPredmet o in _nepolozeni)
                {
                    if (o.PredmetId == p2.Id)
                    {
                        nepoloziliDrugiIds.Add(o.StudentId);
                    }
                }
            }

            // Pronađi ocene (položeni predmeti) i proveri da li je neko položio p1, a nije p2
            if (p1 != null)
            {
                List<OcenaNaIspitu> ocene = _ocenaDAO.GetAllOcene();

                foreach (OcenaNaIspitu o in ocene)
                {
                    if (o.PredmetId == p1.Id && nepoloziliDrugiIds.Contains(o.StudentId))
                    {
                        Student s = _studentDao.GetStudentById(o.StudentId);
                        if (s != null && !studenti.Any(st => st.Id == s.Id))
                        {
                            studenti.Add(s);
                        }
                    }
                }
            }

            return studenti;
        }

        //funkcija za dobavljanje sve predmete koje prof predaje 

        public List<Predmet> dobaviPolozenePredmete(Student s)
        {
            List<Predmet> sviPolozeni = new List<Predmet>();

            foreach (OcenaNaIspitu odnos in _ocenaDAO.GetAllOcene())
            {
                if (odnos.StudentId == s.Id)
                {
                    Predmet p = _predmetDAO.GetPredmetById(odnos.PredmetId);
                    if (p != null)
                    {
                        sviPolozeni.Add(p);
                    }
                }
            }

            return sviPolozeni;
        }

        //test
        public List<Student> GetSviStudentiSaDuplikatima(List<Predmet> predmeti)
        {
            List<Student> studentiSaDuplikatima = new List<Student>();

            foreach (var predmet in predmeti)
            {
                foreach (var odnos in _nepolozeni)
                {
                    if (odnos.PredmetId == predmet.Id)
                    {
                        Student s = _studentDao.GetStudentById(odnos.StudentId);
                        if (s != null)
                        {
                            studentiSaDuplikatima.Add(s);
                        }
                    }
                }
            }

            return studentiSaDuplikatima;
        }

    }
}
