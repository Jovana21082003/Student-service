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


        protected Indeks _index;
        public void setIndeks(string s, string b, string g)
        {
            _index = new Indeks(s, b, g);
        }

        public void setIndeks(Indeks index)
        {
            _index = index;
        }

        public Indeks getIndeks() { 
            return _index;
        }

        private int _trenutnaGod;
        public int TrenutnaGod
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


        private List<OcenaNaIspitu> _spisakNepolozenih;

        public void setSpisakNepolozenihOcena(List<OcenaNaIspitu> o)
        {
            _spisakNepolozenih = o;
        }

        public List<OcenaNaIspitu> getSpisakNepolozenihOcena()
        {
            return _spisakNepolozenih;
        }

        public Student(String ime, String prez, DateTime dr, string kontakt, String imejl, String ulica, int br, String grad, String drzava, string smer, string brojUpisa, string godUpisa, int god, Status s, double prosek)
        {
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresa = new Adresa(ulica, br, grad, drzava);
            _index = new Indeks(smer, brojUpisa, godUpisa);
            _trenutnaGod = god;
            _statusStudiranja = s;
            _prosek = prosek;
            _spisakNepolozenih = new List<OcenaNaIspitu>();
            _spisakPolozenih = new List<OcenaNaIspitu>();
      

        }

         public Student(String ime, String prez, DateTime dr, string kontakt, String imejl, String adresa,  String index, int god, Status s, double prosek)
        {
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresa = new Adresa();
            _index = new Indeks();
            _trenutnaGod = god;
            _statusStudiranja = s;
            _prosek = prosek;

            _spisakNepolozenih = new List<OcenaNaIspitu>();
            _spisakPolozenih = new List<OcenaNaIspitu>();

        }

        public Student(int id,String ime, String prez, DateTime dr, string kontakt, String imejl, String ulica, int br, String grad, String drzava, string smer, string brojUpisa, string godUpisa, int god, Status s, double prosek)
        {
            Id = id;
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresa = new Adresa(ulica, br, grad, drzava);
            _index = new Indeks(smer, brojUpisa, godUpisa);
            _trenutnaGod = god;
            _statusStudiranja = s;
            _prosek = prosek;

            _spisakNepolozenih = new List<OcenaNaIspitu>();
            _spisakPolozenih = new List<OcenaNaIspitu>();

        }

        public Student() { }

        public override string ToString()
        {
            String poruka_stud = "Student: \n" + "Id je: " + Id + "\n Ime: " + _ime + "\n Prezime: " + _prezime + " \n Datum rodjenja: " + _datumRodjenja.ToString() + "\n Kontakt telefon: " + _kontaktTelefon + "\n email: " + _email + 
                  "\nTrenutna godina studiranja" + _trenutnaGod.ToString() + "\n Prosek" + _prosek.ToString() + "\n Nacin finansiranja: ";

            if (_statusStudiranja.ToString() == "BUDZET")
            {
                poruka_stud += "Na budzetu";
            }
            else poruka_stud += "Na samofinansiranju";

           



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
               // _statusStudiranja.ToString(),
                // _trenutnaGod.ToString(),
                 //_prosek.ToString()
                 
                 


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
           // _statusStudiranja = (Status)Enum.Parse(typeof(Status), values[6]);
            //_trenutnaGod = int.Parse(values[7]);
            //_prosek = double.Parse(values[8]);
           



        }


    }
}
