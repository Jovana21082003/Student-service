using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public enum Status {BUDZET, SAMOFINANSIRANJE}

    


    public class Student : Osoba, ISerializable
    {
        public int Id { get; set; }

        private Indeks _indeks;


        public Indeks getIndeks()
        {
            return _indeks;
        }

        public void setIndeks(Indeks i)
        {
            _indeks = i;
        }

        private int _indeksId;
        public int IndeksId
        {
            get { return _indeksId; }
            set { _indeksId = value; }
        }
        private GodinaStudiranja _trenutnaGod;
        public GodinaStudiranja TrenutnaGod
        {
            get { return _trenutnaGod; }
            set { _trenutnaGod = value; }
        }

        private Status _statusStudiranja;
        public Status StatusStudiranja
        {
            get { return _statusStudiranja; }
            set { _statusStudiranja = value; }
        }

        private double _prosek;
        public double Prosek
        {
            get { return _prosek; }
            set { _prosek = value; }
        }

        private List<OcenaNaIspitu> _spisakPolozenih;
        public void setSpisakPolozenihOcena(List<OcenaNaIspitu> o)
        {
            _spisakPolozenih = o;
        }

        public List<OcenaNaIspitu> getSpisakPolozenihOcena()
        {
            return _spisakPolozenih;
        }


        private List<Predmet> _spisakNepolozenih;

        public void setSpisakNepolozenihOcena(List<Predmet> o)
        {
            _spisakNepolozenih = o;
        }

        public List<Predmet> getSpisakNepolozenihOcena()
        {
            return _spisakNepolozenih;
        }

        

        public Student(String ime, String prez, DateTime dr, string kontakt, String imejl, string ulica, int broj, string grad, string drzava, string smer, string brojUpisa, string godUpisa, GodinaStudiranja god, Status s)
        {
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresa = new Adresa(ulica, broj, grad, drzava); 
            _indeks = new Indeks(smer,brojUpisa,godUpisa);
            _trenutnaGod = god;
            _statusStudiranja = s;
            _spisakNepolozenih = new List<Predmet>();
            _spisakPolozenih = new List<OcenaNaIspitu>();

            double suma = 0;
            _prosek = 0;

            foreach (OcenaNaIspitu o in _spisakPolozenih)
            {
                suma += suma + o.Ocena; 
            }

            if (_spisakPolozenih.Count == 0)
            {
                _prosek = 0;
            }
            else
            {
                _prosek = suma / _spisakPolozenih.Count;
            }


        }

        

        public Student(int id,String ime, String prez, DateTime dr, String kontakt, String imejl, string ulica, int broj, string grad, string drzava, string smer, string brojUpisa, string godUpisa, GodinaStudiranja god, Status s)
        {
            Id = id;
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresa = new Adresa(ulica, broj, grad, drzava); ;
            _indeks = new Indeks(smer, brojUpisa, godUpisa);
            _trenutnaGod = god;
            _statusStudiranja = s;
            _spisakNepolozenih = new List<Predmet>();
            _spisakPolozenih = new List<OcenaNaIspitu>();

            double suma = 0; 

            foreach (OcenaNaIspitu o in _spisakPolozenih)
            {
                suma += suma + o.Ocena;
            }
            if (_spisakPolozenih.Count == 0)
            {
                _prosek = 0;
            }
            else
            {
                _prosek = suma / _spisakPolozenih.Count;
            }

        }

        public Student() { }

        public override string ToString()
        {
            String poruka_stud = "Student: \n" + "Id je: " + Id + "\n Ime: " + _ime + "\n Prezime: " + _prezime + " \n Datum rodjenja: " + _datumRodjenja.ToString() + "\n Kontakt telefon: " + _kontaktTelefon + "\n email: " + _email + 
               "\n Adresa: " + _adresaId + "\n Indeks:"+ _indeksId +   "\n Trenutna godina studiranja :" + "\n Prosek: " + _prosek.ToString() + "\n Nacin finansiranja: ";

            if (_statusStudiranja.ToString() == "BUDZET")
            {
                poruka_stud += "Na budzetu";
            }
            else poruka_stud += "Na samofinansiranju";

            if (_trenutnaGod.ToString() == "PRVA")
            {
                poruka_stud += "1 prva";
            }
            else if (_trenutnaGod.ToString() == "DRUGA")
            {
                poruka_stud += "2 druga";
            }
            else if (_trenutnaGod.ToString() == "TRECA")
            {
                poruka_stud += "3 treca";
            }
            else poruka_stud += "4 cetvrta";



                return poruka_stud;
        }



        public string[] ToCSV()
        {
            string[] csvValues =
            {
                 Id.ToString(),
                 _ime,
                 _prezime,
                 _datumRodjenja.ToString(),
                 _kontaktTelefon,
                 _email,
                 _adresaId.ToString(),
                 _indeksId.ToString(),
                _statusStudiranja.ToString(),
                 _trenutnaGod.ToString(),
                 _prosek.ToString()
                 
                 


        };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            
            Id = int.Parse(values[0]);
            _ime = values[1];
            _prezime = values[2];
            _datumRodjenja = DateTime.Parse(values[3]);
            _kontaktTelefon = values[4];
            _email = values[5];
            _adresaId = int.Parse(values[6]); 
            _indeksId = int.Parse(values[7]);
            _statusStudiranja = (Status)Enum.Parse(typeof(Status), values[8]);
            _trenutnaGod = (GodinaStudiranja)Enum.Parse(typeof(GodinaStudiranja), values[9]);
            _prosek = double.Parse(values[10]);
           



        }


    }
}
