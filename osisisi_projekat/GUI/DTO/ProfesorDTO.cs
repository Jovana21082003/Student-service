using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using osisisi_projekat.Model;
using System.Xml.Linq;
namespace GUI.DTO
{
    public class ProfesorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string ime;
        public string Ime
        {
            get
            {
                return ime;
            }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }
        private string prezime;
        public string Prezime
        {
            get
            {
                return prezime;
            }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateTime datumRodjenja;
        public DateTime Datumrodjenja
        {
            get
            {
                return datumRodjenja;
            }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }
        private String brLicne;
        public string BrLicne
        {
            get
            {
                return brLicne;
            }
            set
            {
                if (value != brLicne)
                {
                    brLicne = value;
                    OnPropertyChanged("BrLicne");
                }
            }
        }

        private string zvanje;
        public string Zvanje
        {
            get
            {
                return zvanje;
            }
            set
            {
                if (value != zvanje)
                {
                    zvanje = value;
                    OnPropertyChanged("Zvanje");
                }
            }
        }

        private string kontaktTelefon;
        public string KontaktTelefon
        {
            get
            {
                return kontaktTelefon;
            }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }
        private int godineStaza;
        public int GodineStaza
        {
            get
            {
                return godineStaza;
            }
            set
            {
                if (value != godineStaza)
                {
                    godineStaza = value;
                    OnPropertyChanged("GodineStaza");
                }
            }
        }

        private string email;
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private Adresa adresaStanovanja;
        public Adresa AdresaStanovanja
        {
            get
            {
                return adresaStanovanja;
            }
            set
            {
                if (value != adresaStanovanja)
                {
                    adresaStanovanja = value;
                    OnPropertyChanged("AdresaStanovanja");
                }
            }
        }

        private List<Predmet> spisakPredmeta;

        public void setSpisakPredmeta(List<Predmet> p)
        {
            spisakPredmeta = p;
        }

        public List<Predmet> getSpisakPredmeta()
        {
            return spisakPredmeta;
        }

        public ProfesorDTO()
        {

        }

        public ProfesorDTO(Profesor p)
        {
            Id = p.Id;
            ime = p.Ime;
            prezime = p.Prezime;
            adresaStanovanja = p.getAdresaStanovanja();
            brLicne = p.BrLicne;
            email = p.Email;
            godineStaza = p.GodineStaza;
            kontaktTelefon = p.KontaktTelefon;
            zvanje = p.Zvanje;
            datumRodjenja = p.DatumRodjenja;
            setSpisakPredmeta(p.getSpisakPredmeta());
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}
