using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Model
{
    public enum Status { B, S}
    public class Student : Osoba
    {
        private Indeks _index;
        public void setIndeks(string s, string b, string g)
        {
            _index = new Indeks(s, b, g);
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

        public Student(String ime, String prez, DateTime dr, string kontakt, String imejl, String ulica, String br, String grad, String drzava, string smer, string brojUpisa, string godUpisa, int god, Status s, double prosek)
        {
            _ime = ime;
            _prezime = Prezime;
            _datumRodjenja = dr;
            _kontaktTelefon = kontakt;
            _email = imejl;
            _adresa = new Adresa(ulica, br, grad, drzava);
            _index = new Indeks(smer, brojUpisa, godUpisa);
            _trenutnaGod = god;
            _statusStudiranja = s;
            _prosek = prosek;  
      

        }



    }
}
