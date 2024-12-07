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

namespace GUI.DTO
{
    public class PredmetDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string predmetID;
        public string PredmetID
        {
            get
            {
                return predmetID;
            }
            set
            {
                if (value != predmetID)
                {
                    predmetID = value;
                    OnPropertyChanged("Sifra predmeta");
                }
            }
        }

        private string nazivPredmeta;
        public string NazivPredmeta
        {
            get
            {
                return nazivPredmeta;
            }
            set
            {
                if (value != nazivPredmeta)
                {
                    nazivPredmeta = value;
                    OnPropertyChanged("Naziv predmeta");
                }
            }
        }

        private int brEspb;
        public int BrEspb
        {
            get
            {
                return brEspb;
            }
            set
            {
                if (value != brEspb)
                {
                    brEspb = value;
                    OnPropertyChanged("Broj ESPB");
                }
            }
        }

        //PROVERITI
        private string nastavnik;
        public string Nastavnik
        {
            get
            {
                return nastavnik;
            }
            set
            {
                if (value != nastavnik)
                {
                    nastavnik = value;
                    OnPropertyChanged("Profesor");
                }
            }
        }

        private GodinaStudiranja godinaStudiranja;

        public GodinaStudiranja GodinaStudija
        {
            get
            {
                return godinaStudiranja;
            }
            set
            {
                if (value != godinaStudiranja)
                {
                    godinaStudiranja = value;
                    OnPropertyChanged("Godina studiranja");
                }
            }
        }

        private Semestar semestar;
        public Semestar SemestarStudija
        {
            get
            {
                return semestar;
            }
            set
            {
                if (value != semestar)
                {
                    semestar = value;
                    OnPropertyChanged("Semestar studiranja");
                }
            }
        }
        private List<Student> spisakPolozenih;
        public void setSpisakPolozili(List<Student> s)
        {
            spisakPolozenih = s;
        }

        public List<Student> getSpisakPolozili()
        {
            return spisakPolozenih;
        }
        private List<Student> spisakNepolozenih;

        public void setSpisakPali(List<Student> s)
        {
            spisakNepolozenih = s;
        }

        public List<Student> getSpisakPali()
        {
            return spisakNepolozenih;
        }

        public PredmetDTO()
        {

        }

        public PredmetDTO(Predmet p)
        {
            Id = p.Id;
            predmetID = p.PredmetID;
            nazivPredmeta = p.NazivPredmeta;
            nastavnik = p.Profesor;
            semestar = p.Semestar1;
            brEspb = p.BrESPB;
            godinaStudiranja = p.GodStud;
            setSpisakPali(p.getSpisakPali());
            setSpisakPolozili(p.getSpisakPolozili());

        }

        public string Error => null;
        private Regex _NazivPredmetaRegex = new Regex("[A-Za-z0-9-]+ [A-Za-z0-9-]*");
        private Regex _SifraPredmetaRegex = new Regex("[A-Za-z0-9-]+ [A-Za-z0-9-]*");
        private Regex _ProfesorPredmetaRegex = new Regex("[A-Za-z0-9-]+ [A-Za-z0-9-]+");
        private Regex _semstarStudiranjaRegex = new Regex("([Ll][Ee][Tt][nN][jJ][iI])|([Zz][iI][mM][sS][Kk][Ii])");
        private Regex _godinaStudiranjaRegex = new Regex("([Pp][Rr][Vv][Aa])|([Dd][Rr][Uu][Gg][Aa])|([Tt][Rr][Ee][Cc][Aa])|([Cc][Ee][Tt][Vv][Rr][Tt][Aa]|[1-4])");
        public string this[string columnName]
        {
            get
            {
                if (columnName == "Naziv predmeta")
                {
                    if (string.IsNullOrEmpty(NazivPredmeta))
                        return "Unesite naziv predmeta.";

                    Match match = _NazivPredmetaRegex.Match(NazivPredmeta);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";

                }
                else if (columnName == "Sifra predmeta")
                {
                    if (string.IsNullOrEmpty(PredmetID))
                        return "Unesite sifru predmeta.";

                    Match match = _SifraPredmetaRegex.Match(PredmetID);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Profesor")
                {
                    if (string.IsNullOrEmpty(Nastavnik))
                        return "Unesite profesora koji predaje predmet.";

                    Match match = _ProfesorPredmetaRegex.Match(Nastavnik);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Semestar studiranja")
                {
                    if (string.IsNullOrEmpty(SemestarStudija.ToString()))
                        return "Unesite semestar studiranja.";

                    Match match = _semstarStudiranjaRegex.Match(SemestarStudija.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Godina studiranja")
                {
                    if (string.IsNullOrEmpty(GodinaStudija.ToString()))
                        return "Unesite godinu studiranja.";

                    Match match = _godinaStudiranjaRegex.Match(GodinaStudija.ToString());
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Broj ESPB")
                {
                    if (BrEspb <= 0)
                        return "Broj ESPB poena mora biti pozitivan broj";
                }
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "Naziv predmeta", "Sifra predmeta","Profesor","Semestar studiranja", "Godina studiranja","Broj ESPB" };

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
        
        public Predmet ToPredmet()
        {
            return new Predmet(predmetID, nazivPredmeta, semestar, nastavnik, godinaStudiranja, brEspb);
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
