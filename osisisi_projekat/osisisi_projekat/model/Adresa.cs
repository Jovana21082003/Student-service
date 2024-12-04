using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class Adresa : ISerializable
    {
        public int Id { get; set; }

        protected string _ulica;
        public string Ulica
        {
            get { return _ulica;   }
            set { _ulica = value; }
        }

        protected int _broj;

        public int Broj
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
        public Adresa(string u, int b, string g, string d)
        {
            _ulica = u;
            _broj = b;
            _grad = g;
            _drzava = d;
        }

        public Adresa(int id,string u, int b, string g, string d)
        {
            Id = id;
            _ulica = u;
            _broj = b;
            _grad = g;
            _drzava = d;
        }
        public override string ToString()
        {
            String poruka = "Adresa je: \n" + " id je: " + Id + " ulica je: "+ _ulica + "\n " +"broj je: "+ _broj.ToString() + "\n" + " grad je: "+ _grad + "\n drzava je: " + _drzava;
            return poruka;
        }

        public string CSVpom()
        {
            string csvValues =  _ulica + "|" + _broj.ToString() + "|" + _grad + "|" + _drzava;
            
            return csvValues;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                 Id.ToString(),
                 _ulica,
                 _broj.ToString(),
                 _grad,
                 _drzava
             };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            _ulica = values[1];
            _broj = int.Parse(values[2]);
            _grad = values[3];
            _drzava = values[4];


        }

    }
}
