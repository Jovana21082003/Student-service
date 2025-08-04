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
        public readonly IndeksDAO _indeksi;

        public IndeksController()
        {
            _indeksi = new IndeksDAO();
            _indeksi.IndeksSubject = new Subject();
        }

        public List<Indeks> GetAllIndeksi()
        {
            return _indeksi.GetAllIndeksi();
        }

        public void Add(Indeks indeks)
        {
            _indeksi.AddIndeks(indeks);
            _indeksi.IndeksSubject.NotifyObservers();
        }

        public void Update(Indeks indeks)
        {
            _indeksi.UpdateIndeks(indeks);
            _indeksi.IndeksSubject.NotifyObservers();
        }

        public void Delete(int indeksId)
        {
            _indeksi.RemoveIndeks(indeksId);
            _indeksi.IndeksSubject.NotifyObservers();
        }

        public void Subscribe(IObserver observer)
        {
            _indeksi.IndeksSubject.Subscribe(observer);
        }
        //dodatooo

        public void Reload()
        {
            _indeksi.Reload();
        }





    }
}