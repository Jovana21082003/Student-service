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
    public class IndeksController
    {
        private readonly IndeksDAO _indeksi;

        public IndeksController()
        {
            _indeksi = new IndeksDAO();
        }

        public List<Indeks> GetAllIndeksi()
        {
            return _indeksi.GetAllIndeksi();
        }

        public void Add(Indeks indeks)
        {
            _indeksi.AddIndeks(indeks);
        }

        public void Update(Indeks indeks)
        {
            _indeksi.UpdateIndeks(indeks);
        }

        public void Delete(int indeksId)
        {
            _indeksi.RemoveIndeks(indeksId);
        }

        public void Subscribe(IObserver observer)
        {
            _indeksi.IndeksSubject.Subscribe(observer);
        }






    }
}