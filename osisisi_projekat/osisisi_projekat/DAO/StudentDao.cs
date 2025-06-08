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
    public class StudentDao
    {
        private readonly List<Student> _studenti;
        private readonly Storage<Student> _storage;
        public Subject StudentSubject;


        public StudentDao(){

            _storage = new Storage<Student>("Student.txt");
            _studenti = _storage.Load();
            StudentSubject = new Subject();

        }


        private int GenerateId()
        {
            if (_studenti.Count == 0) return 0;
            return _studenti[_studenti.Count - 1].Id + 1;
        }

        public Student AddStudent(Student s)
        {
            s.Id = GenerateId();
            AdresaDAO adresaDAO = new AdresaDAO();
            IndeksDAO indeksDAO = new IndeksDAO();
            s.AdresaId = adresaDAO.GenerateId();
            s.IndeksId = indeksDAO.GenerateId();
            _studenti.Add(s);
            s.getAdresa().Id = s.AdresaId;
            s.getIndeks().Id = s.IndeksId;
            List<Adresa> _adrese;
            Storage<Adresa> _storage_pom;

            _storage_pom = new Storage<Adresa>("Adresa.txt");
            _adrese = _storage_pom.Load();
            _adrese.Add(s.getAdresa());
            _storage_pom.Save(_adrese);

            List<Indeks> _indeksi;
            Storage<Indeks> _storage_pomocni;

            _storage_pomocni = new Storage<Indeks>("Indeksi.txt");
            _indeksi = _storage_pomocni.Load();
            _indeksi.Add(s.getIndeks());
            _storage_pomocni.Save(_indeksi);
            _storage.Save(_studenti);
            return s;

        }

        public Student GetStudentById(int id)
        {
            return _studenti.Find(s => s.Id == id);
        }

        public Student RemoveStudent(int id)
        {
            Student s = GetStudentById(id);
            if (s == null) return null;

            int id_adrese = s.AdresaId;
            AdresaDAO adresaDAO = new AdresaDAO();
            Adresa a = adresaDAO.RemoveAdresa(id_adrese);

            int id_indeksa = s.AdresaId;
            IndeksDAO indeksDAO = new IndeksDAO();
            Indeks i = indeksDAO.RemoveIndeks(id_indeksa);

            _studenti.Remove(s);
            _storage.Save(_studenti);
            return s;
        }

        

        public List<Student> GetAllStudenti()
        {
            return _studenti;
        }

        public Student UpdateStudent(Student s)
        {
            AdresaDAO adresaDAO = new AdresaDAO();
            Storage<Adresa> _storage_pom;
            List<Adresa> _adrese;
            _storage_pom = new Storage<Adresa>("Adresa.txt");
            _adrese = _storage_pom.Load();
            IndeksDAO indeksDAO = new IndeksDAO();
            Student oldStudent = GetStudentById(s.Id);
            if (oldStudent is null) return null;

            oldStudent.Id = s.Id;
            oldStudent.Ime = s.Ime;
            oldStudent.Prezime = s.Prezime;
            oldStudent.DatumRodjenja = s.DatumRodjenja;
            oldStudent.KontaktTelefon = s.KontaktTelefon;
            oldStudent.Email = s.Email;
            Indeks i = s.getIndeks();
            i.Id = oldStudent.IndeksId;
            Indeks pomocni = indeksDAO.UpdateIndeks(i);
            oldStudent.setIndeks(i);
            oldStudent.TrenutnaGod = s.TrenutnaGod;
            Adresa a = s.getAdresa();
            a.Id = oldStudent.AdresaId;
            Adresa pom = adresaDAO.UpdateAdresa(a);
            oldStudent.setAdresa(a);
            oldStudent.StatusStudiranja = s.StatusStudiranja;
            oldStudent.Prosek = s.Prosek;
            oldStudent.setSpisakPolozenihOcena(s.getSpisakPolozenihOcena());
            _storage.Save(_studenti);
            return oldStudent;
        }

    }
}
