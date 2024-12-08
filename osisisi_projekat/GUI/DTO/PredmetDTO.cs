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
using System.Diagnostics;

namespace GUI.DTO
{
    public class PredmetDTO : INotifyPropertyChanged, IDataErrorInfo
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
                    System. Diagnostics.Debug.WriteLine($"Promena vrednosti PredmetID na: {value}");
                    predmetID = value;
                    OnPropertyChanged("PredmetID");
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
                    OnPropertyChanged("NazivPredmeta");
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
                    OnPropertyChanged("BrEspb");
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
                    OnPropertyChanged("Nastavnik");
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
                    OnPropertyChanged("GodinaStudija");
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
                    OnPropertyChanged("SemestarStudija");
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
        private Regex _NazivPredmetaRegex = new Regex("[A-Za-z0-9]+[A-Za-z0-9]*");
        private Regex _SifraPredmetaRegex = new Regex("[A-Za-z0-9]+[A-Za-z0-9]*");
        private Regex _ProfesorPredmetaRegex = new Regex("[A-Za-z0-9]+ [A-Za-z0-9]+");
        public string this[string columnName]
        {
            get
            {
                if (columnName == "NazivPredmeta")
                {
                    if (string.IsNullOrEmpty(NazivPredmeta))
                        return "Unesite naziv predmeta.";

                    Match match = _NazivPredmetaRegex.Match(NazivPredmeta);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";

                }
                else if (columnName == "PredmetID")
                {
                    System.Diagnostics.Debug.WriteLine("provera sifre predmeta");
                    if (string.IsNullOrEmpty(PredmetID))
                        return "Unesite sifru predmeta.";

                    Match match = _SifraPredmetaRegex.Match(PredmetID);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "Nastavnik")
                {
                    if (string.IsNullOrEmpty(Nastavnik))
                        return "Unesite profesora koji predaje predmet.";

                    Match match = _ProfesorPredmetaRegex.Match(Nastavnik);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                
                else if (columnName == "BrEspb")
                {
                    Console.WriteLine($"Validacija pokrenuta za svojstvo: {columnName}");
                    if (BrEspb <= 0)
                    {
                        return "Broj ESPB poena mora biti pozitivan broj";
                        System.Diagnostics.Debug.WriteLine("Negativan");
                    }
                }
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "NazivPredmeta", "PredmetID", "Nastavnik", "SemestarStudija", "GodinaStudija", "BrEspb" };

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
