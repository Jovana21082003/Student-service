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
    public class KatedraController
    {
       public readonly KatedraDAO _katedre;

        public KatedraController()
        {
            _katedre = new KatedraDAO();
            _katedre.KatedraSubject = new Subject();
        }

        public List<Katedra> GetAllKatedre()
        {
            return _katedre.GetAllKatedre();
        }

        public void Add(Katedra katedra)
        {
            _katedre.AddKatedra(katedra);
            _katedre.KatedraSubject.NotifyObservers();
        }

        public void Update(Katedra katedra)
        {
            _katedre.UpdateKatedra(katedra);
            _katedre.KatedraSubject.NotifyObservers();
        }

        public void Delete(int katedraId)
        {
            _katedre.RemoveKatedra(katedraId);
            _katedre.KatedraSubject.NotifyObservers();
        }

        public void DodavanjeSefa(Katedra k, Profesor p)
        {
            _katedre.PostaviSefa(k, p);
            _katedre.KatedraSubject.NotifyObservers();
        }
        public void Subscribe(IObserver observer)
        {
            _katedre.KatedraSubject.Subscribe(observer);
        }






    }
}