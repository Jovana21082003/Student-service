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
        private int broj;
        public int Broj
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

            var adresa = p.getAdresa();
            if (adresa != null)
            {
                Adresa pom = new Adresa(adresa.Ulica, adresa.Broj, adresa.Grad, adresa.Drzava);
                p.setAdresa(pom);
                setAdresaStanovanja(p.getAdresa());
            }
            else
            {
                // Postavite podrazumevanu vrednost za adresaStanovanja ako je adresa null
                setAdresaStanovanja(new Adresa());
            }

           
           
            System.Diagnostics.Debug.WriteLine("PAAAAZNJAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
            System.Diagnostics.Debug.WriteLine(adresaStanovanja.ToString());
            brLicne = p.BrLicne;
            email = p.Email;
            godineStaza = p.GodineStaza;
            kontaktTelefon = p.KontaktTelefon;
            zvanje = p.Zvanje;
            datumRodjenja = p.DatumRodjenja;
            setSpisakPredmeta(p.getSpisakPredmeta());
        }
        public string Error => null;
        private Regex _imeProfesoraRegex = new Regex("[A-Za-z]+");
        private Regex _prezimeProfesoraRegex = new Regex("[A-Za-z0-9-]+");
        private Regex _adresaUlicaRegex = new Regex("[A-Za-z]+");
        private Regex _adresaBrojRegex = new Regex(@"^(\d+[a-zA-Z]?|bb)$", RegexOptions.IgnoreCase);
        private Regex _adresaGradRegex = new Regex("[A-Za-z]+");
        private Regex _adresaDrzavaRegex = new Regex("[A-Za-z]+");
        private Regex _emailProfesoraRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        private Regex _kontaktTelProfesoraRegex = new Regex(@"^\+?[0-9]{1,3}?[ -]?(\(?[0-9]{2,4}\)?[ -]?)?[0-9]{3,4}[ -]?[0-9]{3,4}$");
        
        private Regex _brojLicneRegex = new Regex("[0-9]{9}");
        private Regex _zvanjeRegex = new Regex("[A-Za-z]+[A-Z-a-z]*");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return "Unesite ime profesora.";

                    Match match = _imeProfesoraRegex.Match(Ime);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";

                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return "Unesite prezime profesora.";

                    Match match = _prezimeProfesoraRegex.Match(Prezime);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Ulica")
                {
                    if (string.IsNullOrEmpty(Ulica))
                        return "Unesite ulicu.";

                    Match match = _adresaUlicaRegex.Match(Ulica);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Broj")
                {
                    Console.WriteLine($"Validacija pokrenuta za svojstvo: {columnName}");
                    if (Broj <= 0)
                    {
                        return "Broj ulice";
                    }
                }
                
                else if (columnName == "Grad")
                {
                    if (string.IsNullOrEmpty(Grad))
                        return "Unesite grad.";

                    Match match = _adresaGradRegex.Match(Grad);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Drzava")
                {
                    if (string.IsNullOrEmpty(Drzava))
                        return "Unesite drzavu.";

                    Match match = _adresaGradRegex.Match(Drzava);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Email")
                {
                    if (string.IsNullOrEmpty(Email))
                        return "Unesite email.";

                    Match match = _emailProfesoraRegex.Match(Email);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
               
                else if (columnName == "KontaktTelefon")
                {
                    if (string.IsNullOrEmpty(KontaktTelefon))
                        return "Unesite broj telefona.";

                    Match match = _kontaktTelProfesoraRegex.Match(KontaktTelefon);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
             /*   else if (columnName == "DatumRodjenja")
                {
                    // Provera da li je datum postavljen (nije default vrednost)
                    if (DatumRodjenja == default(DateTime))
                        return "Unesite datum rođenja.";

                    // Opcionalno, možete dodati proverenje da datum nije u budućnosti
                    if (DatumRodjenja > DateTime.Now)
                        return "Datum rođenja ne može biti u budućnosti.";
                }*/
                else if (columnName == "GodineStaza")
                { 
                    if (GodineStaza <= 0)
                    {
                        return "Broj godina staza mora biti pozitivan broj";
                    }
                }
                else if (columnName == "BrLicne")
                {
                    if (string.IsNullOrEmpty(BrLicne))
                        return "Unesite broj licne karte.";

                    Match match = _brojLicneRegex.Match(BrLicne);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Zvanje")
                {
                    if (string.IsNullOrEmpty(Zvanje))
                        return "Unesite zvanje.";

                    Match match = _zvanjeRegex.Match(Zvanje);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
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
            
            return new Profesor(ime, prezime, datumRodjenja, kontaktTelefon, email, ulica, broj,grad,drzava, brLicne, zvanje, godineStaza);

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
