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
        private readonly KatedraDAO _katedre;

        public KatedraController()
        {
            _katedre = new KatedraDAO();
        }

        public List<Katedra> GetAllKatedre()
        {
            return _katedre.GetAllKatedre();
        }

        public void Add(Katedra katedra)
        {
            _katedre.AddKatedra(katedra);
        }

        public void Update(Katedra katedra)
        {
            _katedre.UpdateKatedra(katedra);
        }

        public void Delete(int katedraId)
        {
            _katedre.RemoveKatedra(katedraId);
        }

        public void Subscribe(IObserver observer)
        {
            _katedre.KatedraSubject.Subscribe(observer);
        }






    }
}