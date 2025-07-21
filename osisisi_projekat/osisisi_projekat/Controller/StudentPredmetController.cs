using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using osisisi_projekat.Model;
using osisisi_projekat.DAO;
using osisisi_projekat.Observer;

namespace osisisi_projekat.Controller
{
    public class StudentPredmetController
    {
        private readonly StudentPredmetDAO _studentpredmet;
        private readonly OcenaDAO _ocenaDAO;

        public StudentPredmetController()
        {
            _studentpredmet = new StudentPredmetDAO();
            _ocenaDAO = new OcenaDAO();
     
            _studentpredmet._subject = new Subject();
        }

        public List<StudentPredmet> GetAllOdnosi()
        {
            return _studentpredmet.GetAllNepolozeni();
            
        }

        public List<Student> GetAllPaliStudenti(Predmet p)
        {
            return _studentpredmet.dobaviStudenteZaPredmet(p);
        }

        public List<Predmet> GetAllNepolozeniPredmeti(Student s)
        {
            return _studentpredmet.dobaviNepolozenePredmete(s);
        }

        public List<Student> SlusajuObaPredmeta(Predmet p1, Predmet p2)
        {
            return _studentpredmet.NijePolozioOba(p1, p2);
        }

        public List<Student> GetSviStudenti(List<Predmet> p) { 
        
            return _studentpredmet.GetSviStudenti(p);
        }

        public List<Student> PaoDrugi(Predmet p1, Predmet p2)
        {
            return _studentpredmet.NijePolozioDrugi(p1, p2);
        }

        public StudentPredmet Odnos(Student s, Predmet p)
        {
            return _studentpredmet.dobaviOdnos(s, p);
        }
        public void Add(Student s, Predmet p)
        {
            _studentpredmet.AddNepolozeni(s, p);
            _studentpredmet._subject.NotifyObservers();
        }

        public void Delete(int Id)
        {
            _studentpredmet.RemoveStudentPredmet(Id);
            _studentpredmet._subject.NotifyObservers();
        }

        public void DeleteNepolozeni(Student s, Predmet p)
        {
            _studentpredmet.UkloniNepolozeni(s, p);
            _studentpredmet._subject.NotifyObservers();
        }

        public void Polaganje(Student s,Predmet p, int ocena, DateTime datum)
        {
            _studentpredmet.PolozioPredmet(s, p, ocena, datum);
           _studentpredmet._subject.NotifyObservers();
        }

        //test

       


        public List<Student> GetSviStudentiSaDuplikatima(List<Predmet> predmeti)
        {
            return _studentpredmet.GetSviStudentiSaDuplikatima(predmeti);
        }

        //
        public void Subscribe(IObserver observer)
        {
            _studentpredmet._subject.Subscribe(observer);
        }
    }
}
