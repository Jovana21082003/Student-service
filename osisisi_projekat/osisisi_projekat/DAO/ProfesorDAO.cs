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
    public class ProfesorDAO
    {
        private readonly List<Profesor> _profesori;
        private readonly Storage<Profesor> _storage;

        public Subject ProfesorSubject;


        public ProfesorDAO()
        {
            
            _storage = new Storage<Profesor>("Profesori.txt");
            _profesori = _storage.Load();
            ProfesorSubject = new Subject();
        }

        private int GenerateId()
        {
            if (_profesori.Count == 0) return 0;
            return _profesori[_profesori.Count - 1].Id + 1;
        }

        public Profesor AddProfesor(Profesor p)
        {
            p.Id = GenerateId();
            _profesori.Add(p);
            _storage.Save(_profesori);
            return p;
        }

        private Profesor GetProfesorById(int id)
        {
            return _profesori.Find(v => v.Id == id);
        }
        public Profesor RemoveProfesor(int id)
        {
            Profesor p = GetProfesorById(id);
            if (p == null) return null;

            _profesori.Remove(p);
            _storage.Save(_profesori);
            return p;
        }

        public List<Profesor> GetAllProfesori()
        {
            return _profesori;
        }

        public Profesor UpdateProfesor(Profesor p)
        {
            Profesor oldProfesor = GetProfesorById(p.Id);
            if (oldProfesor is null) return null;

            oldProfesor.Id = p.Id;
            oldProfesor.Ime= p.Ime;
            oldProfesor.Prezime = p.Prezime;
            oldProfesor.DatumRodjenja = p.DatumRodjenja;
            oldProfesor.KontaktTelefon= p.KontaktTelefon;
            oldProfesor.Email = p.Email;
            oldProfesor.BrLicne = p.BrLicne;
            oldProfesor.Zvanje = p.Zvanje;
            oldProfesor.setAdresa(p.getAdresaStanovanja());
            oldProfesor.GodineStaza = p.GodineStaza;
            oldProfesor.setSpisakPredmeta(p.getSpisakPredmeta());
            _storage.Save(_profesori);
            return oldProfesor;
        }

    }
}
