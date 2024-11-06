using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Model
{
    public  class Osoba
    {
        protected string _ime;
        public string Ime
        {
            get { return _ime;  }
            set { _ime = value; }
        }

        protected string _prezime;
        public string Prezime
        {
            get { return _prezime; }
            set { _prezime = value; }
        }

        protected DateTime _datumRodjenja;
        public DateTime DatumRodjenja
        {
            get { return _datumRodjenja; }
            set { _datumRodjenja = value; }
        }


        protected string _kontaktTelefon;
        public string KontaktTelefon
        {
            get { return _kontaktTelefon; }
            set { _kontaktTelefon = value; }

        }

        protected string _email;
        public string Email
        {
            get { return _email; }
            set { _email= value; }
        }

        protected Adresa _adresa;


        public Adresa getAdresaStanovanja()
        {
            return _adresa;
        }

        public void setAdresa(Adresa a)
        {
            _adresa = a;
        }

        public void setAdresaStanovanja(String u, String b, String g, String d) {

            _adresa = new Adresa(u, b, g, d);
        
        }
    
    }
}
