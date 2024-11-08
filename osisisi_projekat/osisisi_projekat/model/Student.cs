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

        private string _adresaStudent;

        public string AdresaStud {

             get { return _adresaStudent; }
            set { _adresaStudent = value; }

        }

        private string _indeks;

        public string IndeksStud
        {

            get { return _indeks; }
            set { _indeks = value; }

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

        

        public Student(String ime, String prez, DateTime dr, string kontakt, String imejl,  String  adresa , String indeks, int god, Status s, double prosek)
        {
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresaStudent = adresa;
            _indeks = indeks ;
            _trenutnaGod = god;
            _statusStudiranja = s;
            _prosek = prosek;
            _spisakNepolozenih = new List<OcenaNaIspitu>();
            _spisakPolozenih = new List<OcenaNaIspitu>();
      

        }

        

        public Student(int id,String ime, String prez, DateTime dr, String kontakt, String imejl, String adresa, String indeks, int god, Status s, double prosek)
        {
            Id = id;
            _ime = ime;
            _prezime = prez;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresaStudent =  adresa;
            _indeks = indeks;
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
               "\n Adresa: " + _adresaStudent + "\n Indeks: " + _indeks +   "\n Trenutna godina studiranja :" + _trenutnaGod.ToString() + "\n Prosek: " + _prosek.ToString() + "\n Nacin finansiranja: ";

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
                 _adresaStudent,
                 _indeks,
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
            _adresaStudent = values[6]; 
            _indeks = values[7];    
            _statusStudiranja = (Status)Enum.Parse(typeof(Status), values[8]);
            _trenutnaGod = int.Parse(values[9]);
            _prosek = double.Parse(values[10]);
           



        }


    }
}
