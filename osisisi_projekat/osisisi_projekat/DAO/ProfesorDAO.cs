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
        private readonly KatedraDAO _katedraDAO;
        public Subject ProfesorSubject;


        public ProfesorDAO()
        {
            _storage = new Storage<Profesor>("Profesori.txt");
            _profesori = _storage.Load();
            _katedraDAO = new KatedraDAO();
            ProfesorSubject = new Subject();
        }

        public int GenerateId()
        {
            if (_profesori.Count == 0) return 0;
            return _profesori[_profesori.Count - 1].Id + 1;
        }

        public Profesor AddProfesor(Profesor p)
        {
            p.Id = GenerateId();
            AdresaDAO adresaDAO = new AdresaDAO();
            p.AdresaId = adresaDAO.GenerateId();
            _profesori.Add(p);
            //
            if (p.getAdresa() == null)
            {
                p.setAdresa(new Adresa());  // Kreiraj praznu adresu ako je null
            }
            p.getAdresa().Id = p.AdresaId;
             List<Adresa> _adrese;
             Storage<Adresa> _storage_pom;

            _storage_pom = new Storage<Adresa>("Adresa.txt");
            _adrese = _storage_pom.Load();
            _adrese.Add(p.getAdresa());
            _storage_pom.Save(_adrese);

            p.setKatedra(_katedraDAO.GetKatedraById(p.KatedraId));

            _storage.Save(_profesori);
            return p;
        }

        
        public Profesor GetProfesorById(int id)
        {
            return _profesori.Find(v => v.Id == id);
        }
        public Profesor RemoveProfesor(int id)
        {
            Profesor p = GetProfesorById(id);
            if (p == null) return null;

            int id_adrese = p.AdresaId;
            AdresaDAO adresaDAO = new AdresaDAO();

            Adresa a = adresaDAO.RemoveAdresa(id_adrese);
            _profesori.Remove(p);
            _storage.Save(_profesori);
            return p;
        }

        public List<Profesor> GetAllProfesori()
        {
            return _profesori;
        }

        public List<Profesor> getAllNaKatedri(Katedra k)
        {
            List<Profesor> profesori = new List<Profesor>();

            foreach (Profesor p in _profesori)
            {
                if (p.KatedraId == k.Id)
                {
                    profesori.Add(p);
                }
            }

            return profesori;
        }

        public Profesor UpdateProfesor(Profesor p)
        {
            Storage<Adresa> _storage_pom;
            List<Adresa> _adrese;
            _storage_pom = new Storage<Adresa>("Adresa.txt");
            _adrese = _storage_pom.Load();
            AdresaDAO adresaDAO = new AdresaDAO();
            Profesor oldProfesor = GetProfesorById(p.Id);
            oldProfesor.setAdresa(adresaDAO.GetAdresaById(oldProfesor.AdresaId));

            
            if (oldProfesor is null) return null;

            oldProfesor.Id = p.Id;
            oldProfesor.Ime= p.Ime;
            oldProfesor.Prezime = p.Prezime;
            oldProfesor.FullName = p.FullName;
            oldProfesor.DatumRodjenja = p.DatumRodjenja;
            oldProfesor.KontaktTelefon= p.KontaktTelefon;
            oldProfesor.Email = p.Email;
            oldProfesor.BrLicne = p.BrLicne;
            oldProfesor.Zvanje = p.Zvanje;
            Adresa a = p.getAdresa();
            a.Id = oldProfesor.AdresaId;
            Adresa pom = adresaDAO.UpdateAdresa(a);
            oldProfesor.setAdresa(a);
            oldProfesor.GodineStaza = p.GodineStaza;
            oldProfesor.setSpisakPredmeta(p.getSpisakPredmeta());
            oldProfesor.KatedraId = p.KatedraId;
            oldProfesor.setKatedra(p.getKatedra());
            _storage.Save(_profesori);

            return oldProfesor;
        }

        // dobavvljanje svih predmeta koje profesor predaje 
        public List<Predmet> GetSviPredmeti(int profesorId) 
        {
            PredmetDAO predmetDAO = new PredmetDAO();
            List<Predmet> predmetiZaDodavanje = predmetDAO.GetAllPredmeti()
                .Where(p => p.ProfesorId == profesorId)
                .ToList();

            return predmetiZaDodavanje;

        }


        //dodavanje predmeta profesoru

        //NOVO
        public void DodajPredmeteProfesoru(int profesorId, List<int> predmetIds)
        {
            Profesor profesor = GetProfesorById(profesorId);
            if (profesor == null)
            {
                System.Console.WriteLine("Profesor nije pronađen");
                return;
            }

            PredmetDAO predmetDAO = new PredmetDAO();
            List<Predmet> predmetiZaDodavanje = predmetDAO.GetAllPredmeti()
                .Where(p => predmetIds.Contains(p.Id))
                .ToList();

            if (predmetiZaDodavanje.Count == 0)
            {
                System.Console.WriteLine("Nema validnih predmeta za dodavanje");
                return;
            }

            
            if (profesor.getSpisakPredmeta() == null)
            {
                profesor.setSpisakPredmeta(new List<Predmet>());
            }

            profesor.getSpisakPredmeta().AddRange(predmetiZaDodavanje);

            // Dodavanje predmeta profesoru
            foreach (var predmet in predmetiZaDodavanje)
            {
                predmet.ProfesorId = profesor.Id;
                predmet.setNastavnik(profesor);
            }

            
            _storage.Save(_profesori);


        
        }

        

       


    }
}
