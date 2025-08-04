using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using osisisi_projekat.Observer;
using osisisi_projekat.Storage;


namespace osisisi_projekat.DAO
{
    public class OcenaDAO
    {

        private readonly List<OcenaNaIspitu> _ocene;
        private readonly Storage<OcenaNaIspitu> _storage;

        private readonly PredmetDAO _predmetDAO;
        private readonly StudentDao _studentDao;
        public Subject OcenaSubject;

        public OcenaDAO()
        {
            _storage = new Storage<OcenaNaIspitu>("Ocene.txt");
            _ocene = _storage.Load();

            _predmetDAO = new PredmetDAO();
            _studentDao = new StudentDao();
            
            OcenaSubject = new Subject();
        }
        private int GenerateId()
        {
            if (_ocene.Count == 0) return 0;
            return _ocene[_ocene.Count - 1].Id + 1;
        }

        public OcenaNaIspitu AddOcena(OcenaNaIspitu o)
        {
            o.Id = GenerateId();
            _ocene.Add(o);
            _storage.Save(_ocene);
            return o;
        }

        private OcenaNaIspitu GetOcenaById(int id)
        {
            return _ocene.Find(o => o.Id == id);
        }
        public OcenaNaIspitu RemoveOcena(int id)
        {
            OcenaNaIspitu o = GetOcenaById(id);
            if (o == null) return null;

            _ocene.Remove(o);
            _storage.Save(_ocene);
            return o;
        }

        public OcenaNaIspitu UpdateOcena(OcenaNaIspitu o)
        {
            OcenaNaIspitu oldOcena = GetOcenaById(o.Id);
            if (oldOcena is null) return null;

            oldOcena.Id = o.Id;
            oldOcena.StudentId = o.StudentId;
            oldOcena.PredmetId = o.PredmetId;
            oldOcena.Ocena = o.Ocena;
            oldOcena.DatumIspita = o.DatumIspita;

            _storage.Save(_ocene);
            return oldOcena;
        }

       

        public List<OcenaNaIspitu> GetAllOcene()
        {
            return _ocene;
        }

        //Dobavljanje liste svih polozenih ispita studenta
        public List<OcenaNaIspitu> dobaviPolozeneIspite(Student s)
        {
            List<OcenaNaIspitu> sviPolozeni = new List<OcenaNaIspitu>();

            foreach (OcenaNaIspitu odnos in _ocene)
            {

                if (odnos.StudentId == s.Id)
                {   
                        sviPolozeni.Add(odnos);
     
                }
            }

            s.setSpisakPolozenihOcena(sviPolozeni);
            return sviPolozeni;
        }

        //Dobavljanje liste svih polozenih predmeta
        public List<Predmet> dobaviPolozenePredmete(Student s)
        {
            List<Predmet> sviPolozeni = new List<Predmet>();

            foreach (OcenaNaIspitu odnos in _ocene)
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

        //Dobavljanje liste svih studenata koji su polozili predmet
        public List<Student> dobaviStudenteZaPredmet(Predmet p)
        {
            List<Student> sviPolozeni = new List<Student>();

            foreach (OcenaNaIspitu odnos in _ocene)
            {

                if (odnos.PredmetId == p.Id)
                {
                    Student s = _studentDao.GetStudentById(odnos.StudentId);

                    if (s != null)
                    {
                        sviPolozeni.Add(s);

                    }
                }
            }

            p.setSpisakPolozili(sviPolozeni);
            return sviPolozeni;
        }

        //Informacija o tome da li spoj vec postoji u fajlu
        public OcenaNaIspitu dobaviOdnos(Student s, Predmet p)
        {
            OcenaNaIspitu odnos = new OcenaNaIspitu();

            foreach (OcenaNaIspitu o in _ocene)
            {

                if (o.PredmetId == p.Id && o.StudentId == s.Id)
                {
                    return o;
                }

            }
            return null;

        }



        //Situacija kada student polozi predmet
        public void polozio(Student s, Predmet p, int ocena, DateTime d)
        {
            OcenaNaIspitu odnos = dobaviOdnos(s, p);

            if (odnos == null)
            {
                OcenaNaIspitu o = new OcenaNaIspitu(s.Id, p.Id, ocena, d);
                OcenaNaIspitu m = AddOcena(o);
                List<OcenaNaIspitu> j = dobaviPolozeneIspite(s);
                List<Student> k = dobaviStudenteZaPredmet(p);
                prosek(s);

                OcenaSubject.NotifyObservers();
                return;
            }


            return;
        }
        
        public void prosek(Student s)
        {
            List<OcenaNaIspitu> svi = dobaviPolozeneIspite(s);
            double prosecnaOcena = 0;
            if (svi != null && svi.Count > 0)
            {
                prosecnaOcena = svi.Average(o => o.Ocena);

            }
            s.Prosek = prosecnaOcena;

        }
        
        //Situacija kada student zeli da ponisti ocenu
        //8.14 




        public void ponisti(Student s, Predmet p)
           {
               OcenaNaIspitu odnos = dobaviOdnos(s, p);

               if (odnos == null)
               {
                   return;
               }
               //obrisi ocenu iz fajla
               RemoveOcena(odnos.Id);

               //azuriraj spiskove
               List<OcenaNaIspitu> j = dobaviPolozeneIspite(s);
               List<Student> n =dobaviStudenteZaPredmet(p);

            StudentPredmetDAO nepolozeniDAO = new StudentPredmetDAO();
            nepolozeniDAO.AddNepolozeni(s, p);

            // notifikuj observatore (ako koristiš observer pattern)
            OcenaSubject.NotifyObservers();

        }







    }
}
