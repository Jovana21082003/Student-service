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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using osisisi_projekat.DAO;
using System.Windows;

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
        private Profesor nastavnik;
        public Profesor getProfesor()
        {
            return nastavnik;
        }
        public void setProfesor(Profesor a)
        {
            nastavnik = a;
            OnPropertyChanged("FullName");
        }

        private string _fullName;

        public string FullName
        {
            get
            {
                if (nastavnik == null)
                    return string.Empty;

                return nastavnik.Ime + " " + nastavnik.Prezime;
            }
            set
            {
                if (nastavnik != null)
                {
                    _fullName = nastavnik.Ime + " " + nastavnik.Prezime;
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }




        public void SetFullName(string fullName)
        {
            var names = fullName.Split(' ');
            if (names.Length == 2)
            {
                nastavnik.Ime = names[0];
                nastavnik.Prezime = names[1];
                OnPropertyChanged("FullName");
            }
        }


        private GodinaStudiranja godinaStudiranja;

        public GodinaStudiranja GodinaStudiranja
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
                    OnPropertyChanged("GodinaStudiranja");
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
            nastavnik = new Profesor();
        }

        public PredmetDTO(Predmet p)
        {
            Id = p.Id;
            predmetID = p.PredmetID;
            nazivPredmeta = p.NazivPredmeta;
            
            setProfesor(p.getNastavnik());

            //_fullName = p.getNastavnik().Ime + " " + p.getNastavnik().Prezime;

            if (p.getNastavnik() == null)
            {
                Console.WriteLine("GREŠKA: Nastavnik je null za predmet sa ID: " + p.Id);
                _fullName = "Nema profesora";
            }
            else
            {
                Console.WriteLine("Profesor: " + p.getNastavnik().Ime + " " + p.getNastavnik().Prezime);
                _fullName = p.getNastavnik().Ime + " " + p.getNastavnik().Prezime;
            }

            if (p.ProfesorId==-1)
            {
                setProfesor(null);
            }

            semestar = p.Semestar1;
            brEspb = p.BrESPB;
            godinaStudiranja = p.GodStud;
            setSpisakPali(p.getSpisakPali());
            setSpisakPolozili(p.getSpisakPolozili());

        }

        public string Error => null;
        private Regex _NazivPredmetaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ0-9]+[A-Za-zčćšđžČĆŠĐŽ0-9]*");
        private Regex _SifraPredmetaRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ0-9]+[A-Za-zčćšđžČĆŠĐŽ0-9]*");
        public string this[string columnName]
        {
            get
            {
                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (columnName == "NazivPredmeta")
                {
                    if (string.IsNullOrEmpty(NazivPredmeta))
                    {
                        return currentLanguage == "en-US"
                            ? "Please enter the course name."
                            : "Unesite naziv predmeta.";
                    }

                    Match match = _NazivPredmetaRegex.Match(NazivPredmeta);
                    if (!match.Success)
                    {
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                    }
                }
                else if (columnName == "PredmetID")
                {
                    System.Diagnostics.Debug.WriteLine("provera sifre predmeta");

                    if (string.IsNullOrEmpty(PredmetID))
                    {
                        return currentLanguage == "en-US"
                            ? "Please enter the course code."
                            : "Unesite šifru predmeta.";
                    }

                    Match match = _SifraPredmetaRegex.Match(PredmetID);
                    if (!match.Success)
                    {
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                    }
                }
                else if (columnName == "BrEspb")
                {

                    if (BrEspb <= 0)
                    {
                        return currentLanguage == "en-US"
                            ? "The number of ECTS credits must be a positive number."
                            : "Broj ESPB poena mora biti pozitivan broj.";
                    }
                }

                return null;
            }
        }


        private readonly string[] _validatedProperties = { "NazivPredmeta", "PredmetID", "SemestarStudija", "GodinaStudija", "BrEspb" };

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

        //PROBA


       

        public Predmet ToPredmet()
        {
            int id = -1;
            if (nastavnik != null)
            {
                id = nastavnik.Id;
            }
            return new Predmet(Id, predmetID, nazivPredmeta, semestar, id, godinaStudiranja, brEspb);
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
