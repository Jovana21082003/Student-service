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
            _studenti.Add(s);
            _storage.Save(_studenti);
            return s;
        }

        private Student GetStudentById(int id)
        {
            return _studenti.Find(s => s.Id == id);
        }

        public Student RemoveStudent(int id)
        {
            Student s = GetStudentById(id);
            if (s == null) return null;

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
            Student oldStudent = GetStudentById(s.Id);
            if (oldStudent is null) return null;

            oldStudent.Id = s.Id;
            oldStudent.Ime = s.Ime;
            oldStudent.Prezime = s.Prezime;
            oldStudent.DatumRodjenja = s.DatumRodjenja;
            oldStudent.KontaktTelefon = s.KontaktTelefon;
            oldStudent.Email = s.Email;
            oldStudent.setIndeks(s.getIndeks());
            oldStudent.TrenutnaGod = s.TrenutnaGod;
            oldStudent.setAdresa(s.getAdresaStanovanja()); ;
            oldStudent.StatusStudiranja = s.StatusStudiranja;
            oldStudent.Prosek = s.Prosek;
            oldStudent.setSpisakPolozenihOcena(s.getSpisakPolozenihOcena());
            _storage.Save(_studenti);
            return oldStudent;
        }

    }
}
