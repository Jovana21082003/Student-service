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
    public class KatedraDAO
    {
        private  List<Katedra> _katedre;
        private readonly Storage<Katedra> _storage;


        public Subject KatedraSubject;

        public KatedraDAO()
        {

            _storage = new Storage<Katedra>("Katedra.txt");
            _katedre = _storage.Load();
            KatedraSubject = new Subject();
        }

        private int GenerateId()
        {
            if (_katedre.Count == 0) return 0;
            return _katedre[_katedre.Count - 1].Id + 1;
        }

        public Katedra AddKatedra(Katedra k)
        {
            k.Id = GenerateId();
            _katedre.Add(k);
            _storage.Save(_katedre);
            _katedre = _storage.Load();
            return k;
        }

        public Katedra GetKatedraById(int id)
        {
            return _katedre.Find(k => k.Id == id);
        }
        public Katedra RemoveKatedra(int id)
        {
            Katedra k = GetKatedraById(id);
            if (k == null) return null;

            _katedre.Remove(k);
            _storage.Save(_katedre);
            return k;
        }

        public Katedra UpdateKatedra(Katedra k)
        {
            Katedra oldKatedra = GetKatedraById(k.Id);
            if (oldKatedra is null) return null;

            oldKatedra.Id = k.Id;
            oldKatedra.SifraKatedre = k.SifraKatedre;
            oldKatedra.NazivKatedre = k.NazivKatedre;
            oldKatedra.ProfesorId = k.ProfesorId;
            oldKatedra.setNastavnik(k.getNastavnik());
            oldKatedra.setSpisakProfesora(k.getSpisakProfesora());
            _storage.Save(_katedre);
            KatedraSubject.NotifyObservers();
            return oldKatedra;
        }

        public List<Katedra> GetAllKatedre()
        {
            _katedre = _storage.Load();
            return _katedre;
        }

        //Postavljanje sefa katedre
        public void PostaviSefa(Katedra k, Profesor p)
        {
            Katedra oldKatedra = GetKatedraById(k.Id);
            if (oldKatedra is null) return;
            oldKatedra.ProfesorId = p.Id;
            oldKatedra.setNastavnik(p);
            UpdateKatedra(k);
            KatedraSubject.NotifyObservers();
            _storage.Save(_katedre);
        }

    }
}
