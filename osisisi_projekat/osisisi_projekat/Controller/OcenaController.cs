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
    public class OcenaController
    {
        private readonly OcenaDAO _ocene;

        public OcenaController()
        {
            _ocene = new OcenaDAO();
            _ocene.OcenaSubject = new Subject();
        }

        public List<OcenaNaIspitu> GetAllOcene()
        {
            return _ocene.GetAllOcene();
        }

        public void Add(OcenaNaIspitu ocena)
        {
            _ocene.AddOcena(ocena);
            _ocene.OcenaSubject.NotifyObservers();
        }

        public void Update(OcenaNaIspitu ocena)
        {
            _ocene.UpdateOcena(ocena);
            _ocene.OcenaSubject.NotifyObservers();

        }


        public void Delete(int ocenaId)
        {
            _ocene.RemoveOcena(ocenaId);
            _ocene.OcenaSubject.NotifyObservers();
        }

        public void Pass(Student s, Predmet p, int ocena, DateTime d)
        {
            _ocene.polozio(s, p,ocena,d);
            _ocene.OcenaSubject.NotifyObservers();
        }

        public List<OcenaNaIspitu> SviPolozeniStudent(Student s) 
        
        {
          
            return  _ocene.dobaviPolozeneIspite(s);
            
        }

        //dodala ovo
        public List<Predmet> PolozeniPredmeti(Student s)
        {
            return _ocene.dobaviPolozenePredmete(s);
        }

        public void Undo(Student s, Predmet p)
        {
            _ocene.ponisti(s,p);
            _ocene.OcenaSubject.NotifyObservers();
        }

        public OcenaNaIspitu Odnos(Student s, Predmet p)
        {
           return  _ocene.dobaviOdnos(s, p);
        }

        public void Subscribe(IObserver observer)
        {
            _ocene.OcenaSubject.Subscribe(observer);
        }






    }
}