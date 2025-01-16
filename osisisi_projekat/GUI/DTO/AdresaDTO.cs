using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using osisisi_projekat.Model;
namespace GUI.DTO
{
    public class AdresaDTO
    {
        public int Id { get; set; }

        protected string _ulica;
        public string Ulica
        {
            get { return _ulica; }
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


        public Adresa ToAdresa()
        {
            return new Adresa(Id,_ulica, _broj, _grad, _drzava);
        }

        public AdresaDTO()
        {
        }


        public AdresaDTO(Adresa a)
        {
            Id = a.Id;
            _ulica = a.Ulica;
            _broj = a.Broj;
            _grad = a.Grad;
            _drzava = a.Drzava;
        }
    }
    
}
