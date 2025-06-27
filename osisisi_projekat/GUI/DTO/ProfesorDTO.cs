using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using osisisi_projekat.Model;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;
using System.Windows;
namespace GUI.DTO
{
    public class ProfesorDTO : INotifyPropertyChanged , IDataErrorInfo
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

        
        public string ImePrezime
        {
            get { return Ime + " " + Prezime; }
        }

        private DateTime datumRodjenja;
        public DateTime DatumRodjenja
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
        public Adresa getAdresaStanovanja() {
            return adresaStanovanja;
        }
        public void  setAdresaStanovanja(Adresa a)
        {
            adresaStanovanja = a;
        }
      

        private string ulica;
        public string Ulica {
            get
            {
                return ulica;
            }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }

        }
        private string broj;
        public string Broj
        {
            get
            {
                return broj;
            }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }

        }
        private string grad;
        public string Grad
        {
            get
            {
                return grad;
            }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }

        }
        private string drzava;
        public string Drzava
        {
            get
            {
                return drzava;
            }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }

        }
        //DODATO
        public bool IsSef { get; set; }
        public List<PredmetDTO> Predmeti { get; set; } = new List<PredmetDTO>();

        //

        private List<Predmet> spisakPredmeta;

        public void setSpisakPredmeta(List<Predmet> p)
        {
            spisakPredmeta = p;
        }

        public List<Predmet> getSpisakPredmeta()
        {
            return spisakPredmeta;
        }

        private Katedra _katedra;
        public Katedra getKatedraFakulteta()
        {
            return _katedra;
        }
        public void setKatedraFakulteta(Katedra a)
        {
            _katedra = a;
            OnPropertyChanged("KatedraName");

        }

        private string _katedraName;

        public string KatedraName
        {
            get { return _katedra.NazivKatedre ; }
            set
            {
                _katedraName = _katedra.NazivKatedre;
                OnPropertyChanged("KatedraName");

            }
        }



        public void SetKatedraName(string Name)
        {
            var trimmedName = Name.Trim();
            if (!string.IsNullOrEmpty(trimmedName))
            {
                _katedra.NazivKatedre = trimmedName;
                OnPropertyChanged("KatedraName");
            }
        }

        

        public ProfesorDTO()
        {
            _katedra = new Katedra();
        }
        


 
    public ProfesorDTO(Profesor p)
        {
            Id = p.Id;
            ime = p.Ime;
            prezime = p.Prezime;

            var adresa = p.getAdresa();
            if (adresa != null)
            {
                ulica = p.getAdresa().Ulica;
                broj = adresa.Broj;
                grad = adresa.Grad;
                drzava = adresa.Drzava;
                Adresa pom = new Adresa(adresa.Ulica, adresa.Broj, adresa.Grad, adresa.Drzava);
                p.setAdresa(pom);
                setAdresaStanovanja(p.getAdresa());
            }
            else
            {
                // Postavite podrazumevanu vrednost za adresaStanovanja ako je adresa null
                setAdresaStanovanja(new Adresa());
            }


            
            setKatedraFakulteta(p.getKatedra());

            brLicne = p.BrLicne;
            email = p.Email;
            godineStaza = p.GodineStaza;
            kontaktTelefon = p.KontaktTelefon;
            zvanje = p.Zvanje;
            datumRodjenja = p.DatumRodjenja;
            setSpisakPredmeta(p.getSpisakPredmeta());
            if (p.getKatedra() != null)
            {
                _katedraName = p.getKatedra().NazivKatedre;
            }
        }
        public string Error => null;
        private Regex _imeProfesoraRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _prezimeProfesoraRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _adresaUlicaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _adresaBrojRegex = new Regex("[0-9]+[A-Za-z]*");
        private Regex _adresaGradRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _adresaDrzavaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
       

        private Regex _emailProfesoraRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        private Regex _kontaktTelProfesoraRegex = new Regex(@"^\+?[0-9]{1,3}?[ -]?(\(?[0-9]{2,4}\)?[ -]?)?[0-9]{3,4}[ -]?[0-9]{3,4}$");
        
        private Regex _brojLicneRegex = new Regex("[0-9]{9}");
        private Regex _zvanjeRegex = new Regex("[A-Za-z]+[A-Z-a-z]*");

        public string this[string columnName]
        {
            get
            {
                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return currentLanguage == "en-US"
                            ? "Please enter the professor's first name."
                            : "Unesite ime profesora.";

                    Match match = _imeProfesoraRegex.Match(Ime);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return currentLanguage == "en-US"
                            ? "Please enter the professor's last name."
                            : "Unesite prezime profesora.";

                    Match match = _prezimeProfesoraRegex.Match(Prezime);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Ulica")
                {
                    if (string.IsNullOrEmpty(Ulica))
                        return currentLanguage == "en-US"
                            ? "Please enter the street."
                            : "Unesite ulicu.";

                    Match match = _adresaUlicaRegex.Match(Ulica);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Broj")
                {
                    if (string.IsNullOrEmpty(Broj))
                        return currentLanguage == "en-US"
                            ? "Please enter the number."
                            : "Unesite broj.";

                    Match match = _adresaBrojRegex.Match(Broj);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Grad")
                {
                    if (string.IsNullOrEmpty(Grad))
                        return currentLanguage == "en-US"
                            ? "Please enter the city."
                            : "Unesite grad.";

                    Match match = _adresaGradRegex.Match(Grad);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Drzava")
                {
                    if (string.IsNullOrEmpty(Drzava))
                        return currentLanguage == "en-US"
                            ? "Please enter the country."
                            : "Unesite državu.";

                    Match match = _adresaDrzavaRegex.Match(Drzava);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Email")
                {
                    if (string.IsNullOrEmpty(Email))
                        return currentLanguage == "en-US"
                            ? "Please enter the email."
                            : "Unesite email.";

                    Match match = _emailProfesoraRegex.Match(Email);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "KontaktTelefon")
                {
                    if (string.IsNullOrEmpty(KontaktTelefon))
                        return currentLanguage == "en-US"
                            ? "Please enter the phone number."
                            : "Unesite broj telefona.";

                    Match match = _kontaktTelProfesoraRegex.Match(KontaktTelefon);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "GodineStaza")
                {
                    if (GodineStaza <= 0)
                        return currentLanguage == "en-US"
                            ? "Number of years of experience must be a positive number."
                            : "Broj godina staža mora biti pozitivan broj.";
                }
                else if (columnName == "BrLicne")
                {
                    if (string.IsNullOrEmpty(BrLicne))
                        return currentLanguage == "en-US"
                            ? "Please enter the ID card number."
                            : "Unesite broj lične karte.";

                    Match match = _brojLicneRegex.Match(BrLicne);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Zvanje")
                {
                    if (string.IsNullOrEmpty(Zvanje))
                        return currentLanguage == "en-US"
                            ? "Please enter the academic title."
                            : "Unesite zvanje.";

                    Match match = _zvanjeRegex.Match(Zvanje);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }

                return null;
            }
        }

        private readonly string[] _validatedProperties = { "Zvanje", "BrLicne", "GodineStaza", "KontaktTelefon", "Email", "Ime", "Prezime", "Ulica", "Broj", "Grad", "Drzava", "DatumRodjenja" };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null)
                        return false;
                }

                return true;
            }
        }

        public Profesor ToProfesor()
        {
            
            return new Profesor(Id,ime, prezime, datumRodjenja, kontaktTelefon, email, ulica, broj,grad,drzava, brLicne, zvanje, godineStaza, _katedra.Id);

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
