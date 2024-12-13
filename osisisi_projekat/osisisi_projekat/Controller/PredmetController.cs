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
    public class PredmetController
    {
        private readonly PredmetDAO _predmeti;

        public PredmetController()
        {
            _predmeti = new PredmetDAO();
            _predmeti.PredmetSubject = new Subject();
        }

        public List<Predmet> GetAllPredmeti()
        {
            return _predmeti.GetAllPredmeti();
        }

        public void Add(Predmet predmet)
        {
            _predmeti.AddPredmet(predmet);
            _predmeti.PredmetSubject.NotifyObservers();
        }

        public void Update(Predmet predmet)
        {
            _predmeti.UpdatePredmet(predmet);
            _predmeti.PredmetSubject.NotifyObservers();
        }

        public void Delete(int predmetId)
        {
            _predmeti.RemovePredmet(predmetId);
            _predmeti.PredmetSubject.NotifyObservers();
        }

        public void Subscribe(IObserver observer)
        {
            _predmeti.PredmetSubject.Subscribe(observer);
        }






    }
}