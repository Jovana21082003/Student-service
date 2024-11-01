using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Model
{
    public class Adresa
    {
        protected string _ulica;
        public string Ulica
        {
            get { return _ulica;   }
            set { _ulica = value; }
        }

        protected string _broj;

        public string Broj
        {
            get { return _broj; }
            set { _broj = value; }
        }

        protected string _grad;
        public string Grad
        {
            get { return _grad; }
            set { _grad = value; }
        }

        protected string _drzava;
        public string Drzava
        {
            get { return _drzava; }
            set { _drzava = value; }
        }

        public Adresa()
        {

        }
        public Adresa(string u, string b, string g, string d)
        {
            _ulica = u;
            _broj = b;
            _grad = g;
            _drzava = d;
        }

        public override string ToString()
        {
            String poruka = "Adresa: " + _ulica + " " + _broj + "," + _grad + "," + _drzava;
            return poruka;
        }
    }
}
