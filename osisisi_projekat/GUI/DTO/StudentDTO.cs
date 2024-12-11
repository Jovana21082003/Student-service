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

        private Adresa _adresaStanovanja;
        public Adresa AdresaStanovanja
        {
            get
            {
                return _adresaStanovanja;
            }
            set
            {
                if (value != _adresaStanovanja)
                {
                    _adresaStanovanja = value;
                    OnPropertyChanged("AdresaStanovanja");
                }
            }
        }

        private Indeks _indeks;

        public Indeks Index
        {
            get
            {
                return _indeks;
            }
            set
            {
                if (value != _indeks)
                {
                    _indeks = value;
                    OnPropertyChanged("BrIndeksa");
                }

            }
        }

        private int _trenutnaGod;
        public int TrenutnaGod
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

        private string brojUpisa;
        private string smer;
        private string godUpisa;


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
            _adresaStanovanja = s.getAdresa();
            _indeks = s.getIndeks();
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
        private Regex _imeStudentaRegex = new Regex("[A-Za-z]+");
        private Regex _prezimeStudentaRegex = new Regex("[A-Za-z0-9-]+");
        private Regex _adresaStudentaRegex = new Regex(@"^[A-Z][a-z]*(\s[A-Z][a-z]*)*\s\d+$");
        private Regex _indeksStudentaRegex = new Regex(@"^[A-Za-z]{2}\d{1,3}[/-]\d{4}$");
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
                if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return "Unesite ime studenta.";

                    Match match = _imeStudentaRegex.Match(Ime);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";

                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return "Unesite prezime studenta.";

                    Match match = _prezimeStudentaRegex.Match(Prezime);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "AdresaStanovanja")
                {
                    if (string.IsNullOrEmpty(AdresaStanovanja.ToString()))
                        return "Unesite adresu studenta.";

                    Match match = _adresaStudentaRegex.Match(AdresaStanovanja.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "BrIndeksa")
                {
                    if (string.IsNullOrEmpty(Index.ToString()))
                        return "Unesite indeks.";

                    Match match = _indeksStudentaRegex.Match(Index.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Email")
                {
                    if (string.IsNullOrEmpty(Email))
                        return "Unesite email.";

                    Match match = _emailStudentaRegex.Match(Email);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "StatusStudiranja")
                {
                    if (string.IsNullOrEmpty(StatusStudiranja.ToString()))
                        return "Unesite status studiranja.";

                    Match match = _statusStudiranjaRegex.Match(StatusStudiranja.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "GodinaStudiranja")
                {
                    if (string.IsNullOrEmpty(TrenutnaGod.ToString()))
                        return "Unesite godinu studiranja.";

                    Match match = _trenutnaGodStudiranjaRegex.Match(TrenutnaGod.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "KontaktTelefon")
                {
                    if (string.IsNullOrEmpty(KontaktTelefon))
                        return "Unesite broj telefona.";

                    Match match = _kontaktTelStudentaRegex.Match(KontaktTelefon);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "DatumRodjenja")
                {
                    if (string.IsNullOrEmpty(DatumRodjenja.ToString("dd.MM.yyyy")))
                        return "Unesite datum rodjenja.";

                    Match match = _datumRodjenjaRegex.Match(DatumRodjenja.ToString("dd.MM.yyyy"));
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                //prosek?
                else if (columnName == "Prosek")
                {

                    if (string.IsNullOrEmpty(Prosek.ToString()))
                        return "Unesite prosek.";

                    Match match = _prosekRegex.Match(Prosek.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";

                }
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "Ime", "Prezime", "AdresaStanovanja", "BrIndeksa", "Email", "StatusStudiranja", "GodinaStudiranja"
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
            return new Student(_ime, _prezime, _datumRodjenja, _kontaktTelefon, _email, ulica, broj, grad, drzava, smer, brojUpisa, godUpisa, _trenutnaGod, _statusStudiranja);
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
