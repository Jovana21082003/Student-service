using osisisi_projekat.Model;
using osisisi_projekat.Observer;
using osisisi_projekat.Storage;
using System.Collections.Generic;
using System.IO;
using System.Linq;


    namespace osisisi_projekat.DAO
    {
        public class PredmetDAO

        {
        private  List<Predmet> _predmeti;
        private readonly List<Profesor> _profesori;
        private readonly Storage<Predmet> _storage;
        private readonly Storage<Profesor> _storagePom;
        public Subject PredmetSubject;


        public PredmetDAO() {
            
            _storage = new Storage<Predmet>("Predmet.txt");
            _predmeti = _storage.Load();
            PredmetSubject = new Subject();
            _storagePom = new Storage<Profesor>("Profesori.txt");
            _profesori = _storagePom.Load();
        }
        private int GenerateId()
        {
            if (_predmeti.Count == 0) return 0;
            return _predmeti[_predmeti.Count-1].Id + 1;
        }

        public Predmet AddPredmet(Predmet p)
        {
            _predmeti = _storage.Load();
            p.Id = GenerateId();

            if (p.getNastavnik() == null)
            {
                p.ProfesorId = -1;
            }
            _predmeti.Add(p);
            p.setNastavnik(_profesori.Find(v => v.Id == p.ProfesorId));
            _storage.Save(_predmeti);
            PredmetSubject.NotifyObservers();
            return p;
        }

        public Predmet GetPredmetById(int id)
        {
            return _predmeti.Find(v => v.Id == id);
        }
        public Predmet RemovePredmet(int id)
        {
            Predmet p = GetPredmetById(id);
            if (p == null) return null;

            _predmeti.Remove(p);
            _storage.Save(_predmeti);
            PredmetSubject.NotifyObservers();
            return p;
        }

        public Predmet UpdatePredmet(Predmet p)
        {
            Predmet oldPredmet = GetPredmetById(p.Id);
            if (oldPredmet is null) return null;

            oldPredmet.Id=p.Id;
            oldPredmet.PredmetID=p.PredmetID;
            oldPredmet.NazivPredmeta = p.NazivPredmeta;
            oldPredmet.Semestar1 = p.Semestar1;
            oldPredmet.ProfesorId = p.ProfesorId;
            oldPredmet.setNastavnik(p.getNastavnik());
            oldPredmet.GodStud = p.GodStud;
            oldPredmet.BrESPB = p.BrESPB;
            _storage.Save(_predmeti);
            PredmetSubject.NotifyObservers();
            return oldPredmet;
        }

        public List<Predmet> GetAllPredmeti()
        {
            _predmeti = _storage.Load();
            return _predmeti;
        }

        //Za prosledjenog profesora dobaviti listu predmeta koju ne predaje
        public List<Predmet> GetAllNepredaje(Profesor p)
        {
            List<Predmet> _nepredaje = new List<Predmet>();

            foreach(Predmet _predmet in _predmeti)
            {
                if (_predmet.ProfesorId != p.Id)
                {
                    _nepredaje.Add(_predmet);
                }
            }


            return _nepredaje;
        }

        //Za prosledjenog profesora dobaviti listu predmeta koje predaje
        public List<Predmet> GetAllPredaje(Profesor p)
        {
            _predmeti = _storage.Load();
            List<Predmet> _nepredaje = new List<Predmet>();

            foreach (Predmet _predmet in _predmeti)
            {
                if (_predmet.ProfesorId == p.Id)
                {
                    _nepredaje.Add(_predmet);
                }
            }

            return _nepredaje;

        }
        // dodato 
        public void SavePredmeti()
        {
            _storage.Save(_predmeti);
        }

        //Uklanjanje predmeta profesoru

        public void UkloniPredmet(int id)
        {
            Predmet p = GetPredmetById(id);
            p.ProfesorId = -1;
            p.setNastavnik(null);
            _storage.Save(_predmeti);
        }

    }

}