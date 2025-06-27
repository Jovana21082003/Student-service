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
    public class StudentDTO : INotifyPropertyChanged, IDataErrorInfo
    {

        public int Id { get; set; }

        private string _ime;
        public string Ime
        {
            get
            {
                return _ime;
            }
            set
            {
                if (value != _ime)
                {
                    _ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }
        private string _prezime;
        public string Prezime
        {
            get
            {
                return _prezime;
            }
            set
            {
                if (value != _prezime)
                {
                    _prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateTime _datumRodjenja;
        public DateTime DatumRodjenja
        {
            get
            {
                return _datumRodjenja;
            }
            set
            {
                if (value != _datumRodjenja)
                {
                    _datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string _kontaktTelefon;
        public string KontaktTelefon
        {
            get
            {
                return _kontaktTelefon;
            }
            set
            {
                if (value != _kontaktTelefon)
                {
                    _kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }

        private string _email;
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (value != _email)
                {
                    _email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

   

        private GodinaStudiranja _trenutnaGod;
        public GodinaStudiranja TrenutnaGod
        {
            get
            {
                return _trenutnaGod;
            }
            set
            {
                if (value != _trenutnaGod)
                {
                    _trenutnaGod = value;
                    OnPropertyChanged("GodinaStudiranja");
                }
            }
        }

        private Status _statusStudiranja;
        public Status StatusStudiranja
        {
            get
            {
                return _statusStudiranja;

            }
            set
            {
                if (value != _statusStudiranja)
                {
                    _statusStudiranja = value;
                    OnPropertyChanged("StatusStudiranja");
                }
            }

        }
        public string IndeksString
        {
            get
            {
                // Kombinovanje BrojUpisa, Smer i GodUpisa u jedan string
                return $"{Smer} {BrojUpisa}/{GodUpisa}";
            }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    // Podeliti vrednost u tri dela i dodeliti ih Smer, BrojUpisa i GodUpisa
                    var match = Regex.Match(value, "^([A-Za-z]{2}) ([0-9]{2,3})/([0-9]{4})$");
                    if (match.Success)
                    {
                        Smer = match.Groups[1].Value;
                        BrojUpisa = match.Groups[2].Value;
                        GodUpisa = match.Groups[3].Value;
                        OnPropertyChanged("IndeksString");
                    }




                }
            }
        }





        private double _prosek;
        public double Prosek
        {
            get{ return _prosek; }
            set {
                if (value != _prosek)
                {
                    _prosek = value;
                    OnPropertyChanged("Prosek");
                }
            }
        
        }

        private Adresa adresaStanovanja;
        public Adresa getAdresaStanovanja()
        {
            return adresaStanovanja;
        }
        public void setAdresaStanovanja(Adresa a)
        {
            adresaStanovanja = a;
        }


        private string ulica;
        public string Ulica
        {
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



        private Indeks indeks;
        public Indeks getIndeks()
        {
            return indeks;
        }
        public void setIndeks(Indeks i)
        {
            indeks = i;
        }


        private string brojUpisa;
        public string BrojUpisa
        {

            get { return brojUpisa; }
            set {
                if (value != brojUpisa)
                {
                    brojUpisa = value;
                    OnPropertyChanged("BrojUpisa");
                }
            }
        }
        private string smer;
        public string Smer
        {

            get { return smer; }
            set
            {
                if (value != smer)
                {
                    smer = value;
                    OnPropertyChanged("Smer");
                }
            }
        }
        private string godUpisa;
        public string GodUpisa
        {

            get { return godUpisa; }
            set
            {
                if (value != godUpisa)
                {
                    godUpisa = value;
                    OnPropertyChanged("GodUpisa");
                }
            }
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

        private List<Predmet> _spisakNepolozenih;

        public void setSpisakNepolozenihOcena(List<Predmet> o)
        {
            _spisakNepolozenih = o;
        }

        public List<Predmet> getSpisakNepolozenihOcena()
        {
            return _spisakNepolozenih;
        }

        public StudentDTO()
        {

        }

        public StudentDTO(Student s)
        {

            Id = s.Id;
            _ime = s.Ime;
            _prezime = s.Prezime;

            var adresa = s.getAdresa();
            if (adresa != null)
            {
                ulica = s.getAdresa().Ulica;
                broj = adresa.Broj;
                grad = adresa.Grad;
                drzava = adresa.Drzava;
                Adresa pom = new Adresa(adresa.Ulica, adresa.Broj, adresa.Grad, adresa.Drzava);
                s.setAdresa(pom);
                setAdresaStanovanja(s.getAdresa());
            }
            else
            {
                // Postavite podrazumevanu vrednost za adresaStanovanja ako je adresa null
                setAdresaStanovanja(new Adresa());
            }

            //za indeks
            
            var indeks = s.getIndeks();
            if (indeks != null)
            {
                brojUpisa=indeks.BrojUpisa;
                smer = indeks.Smer; 
                godUpisa = indeks.GodUpisa; 
                Indeks pom = new Indeks(indeks.Smer, indeks.BrojUpisa, indeks.GodUpisa);
                s.setIndeks(pom);
                setIndeks(s.getIndeks());
            }
            else
            {
                // Postavite podrazumevanu vrednost za adresaStanovanja ako je adresa null
                setIndeks(new Indeks());
            }

            

            _email = s.Email;
            _kontaktTelefon = s.KontaktTelefon;
            _datumRodjenja = s.DatumRodjenja;
            _prosek = s.Prosek;
            _trenutnaGod = s.TrenutnaGod;
            _statusStudiranja = s.StatusStudiranja;
            setSpisakPolozenihOcena(s.getSpisakPolozenihOcena());
            setSpisakNepolozenihOcena(s.getSpisakNepolozenihOcena());
            
        }

        public string Error => null;
        private Regex _imeStudentaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _prezimeStudentaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");

        private Regex _adresaUlicaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _adresaBrojRegex = new Regex("[0-9]+[A-Za-zčćšđžČĆŠĐŽ]*");
        private Regex _adresaGradRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");
        private Regex _adresaDrzavaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ]+");



        private Regex _indeksSmerRegex = new Regex("[A-Za-z]{2}"); //ispraviti da budu 2 slova
        private Regex _indeksBrojRegex = new Regex("[0-9]{1,3}"); 
        private Regex _indeksGodinaRegex = new Regex("([0-9]{4})$"); 


        private Regex _emailStudentaRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        private Regex _kontaktTelStudentaRegex = new Regex(@"^\+?[0-9]{1,3}?[ -]?(\(?[0-9]{2,4}\)?[ -]?)?[0-9]{3,4}[ -]?[0-9]{3,4}$");
        private Regex _datumRodjenjaRegex = new Regex(@"^([0-2]?[0-9]|3[01])\.(1[0-2]|0?[1-9])\.\d{4}\.$");
        private Regex _prosekRegex = new Regex(@"^(10\.00|[6-9]\.[0-9]{2})$");
        private Regex _statusStudiranjaRegex = new Regex("([Bb][Uu][Dd][Zz][Ee][Tt])|([Ss][Aa][mM][oO][Ff][Ii][nN][Aa][nN][sS][iI][Rr][aA][nN][jJ][eE])");
        private Regex _trenutnaGodStudiranjaRegex = new Regex("([Pp][Rr][Vv][Aa])|([Dd][Rr][Uu][Gg][Aa])|([Tt][Rr][Ee][Cc][Aa])|([Cc][Ee][Tt][Vv][Rr][Tt][Aa]|[1-4])");
        public string this[string columnName]
        {
            get
            {
                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return currentLanguage == "en-US"
                            ? "Please enter the student's first name."
                            : "Unesite ime studenta.";

                    Match match = _imeStudentaRegex.Match(Ime);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return currentLanguage == "en-US"
                            ? "Please enter the student's last name."
                            : "Unesite prezime studenta.";

                    Match match = _prezimeStudentaRegex.Match(Prezime);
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
                else if (columnName == "BrojUpisa")
                {
                    if (string.IsNullOrEmpty(BrojUpisa))
                        return currentLanguage == "en-US"
                            ? "Please enter the enrollment number."
                            : "Unesite broj indeksa.";

                    Match match = _indeksBrojRegex.Match(BrojUpisa);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "Smer")
                {
                    if (string.IsNullOrEmpty(Smer))
                        return currentLanguage == "en-US"
                            ? "Please enter the study program."
                            : "Unesite smer.";

                    Match match = _indeksSmerRegex.Match(Smer);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "GodUpisa")
                {
                    if (string.IsNullOrEmpty(GodUpisa))
                        return currentLanguage == "en-US"
                            ? "Please enter the enrollment year."
                            : "Unesite godinu upisa.";

                    Match match = _indeksGodinaRegex.Match(GodUpisa);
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

                    Match match = _emailStudentaRegex.Match(Email);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "StatusStudiranja")
                {
                    if (string.IsNullOrEmpty(StatusStudiranja.ToString()))
                        return currentLanguage == "en-US"
                            ? "Please enter the study status."
                            : "Unesite status studiranja.";

                    Match match = _statusStudiranjaRegex.Match(StatusStudiranja.ToString());
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }
                else if (columnName == "GodinaStudiranja")
                {
                    if (string.IsNullOrEmpty(TrenutnaGod.ToString()))
                        return currentLanguage == "en-US"
                            ? "Please enter the year of study."
                            : "Unesite godinu studiranja.";

                    Match match = _trenutnaGodStudiranjaRegex.Match(TrenutnaGod.ToString());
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

                    Match match = _kontaktTelStudentaRegex.Match(KontaktTelefon);
                    if (!match.Success)
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                }

                return null;
            }
        }


        private readonly string[] _validatedProperties = { "Ime", "Prezime", "Ulica", "Broj", "Grad", "Drzava",  "BrojUpisa", "Smer", "GodUpisa" ,"Email", "StatusStudiranja", "GodinaStudiranja"
        , "KontaktTelefon", "DatumRodjenja", "Prosek"};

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

        public Student ToStudent()
        {
            return new Student(Id, _ime, _prezime, _datumRodjenja, _kontaktTelefon, _email, ulica, broj, grad, drzava, smer, brojUpisa, godUpisa, _trenutnaGod, _statusStudiranja);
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
