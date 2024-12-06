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
        }

        public List<OcenaNaIspitu> GetAllOcene()
        {
            return _ocene.GetAllOcene();
        }

        public void Add(OcenaNaIspitu ocena)
        {
            _ocene.AddOcena(ocena);
        }

        public void Update(OcenaNaIspitu ocena)
        {
            _ocene.UpdateOcena(ocena);
        }


        public void Delete(int ocenaId)
        {
            _ocene.RemoveOcena(ocenaId);
        }

        public void Subscribe(IObserver observer)
        {
            _ocene.OcenaSubject.Subscribe(observer);
        }






    }
}