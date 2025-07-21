using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GUI.View;
using System.CodeDom.Compiler;
using System.Windows;

namespace GUI.DTO
{
    public class KatedraDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        
        public int Id { get; set; }

        private string sifraKatedre;
        public string SifraKatedre
        {
            get
            {
                return sifraKatedre;
            }
            set
            {
                if (value != sifraKatedre)
                {
                    sifraKatedre = value;
                    OnPropertyChanged("SifraKatedre");
                }
            }
        }

        private string nazivKatedre;
        public string NazivKatedre
        {
            get
            {
                return nazivKatedre;
            }
            set
            {
                if (value != nazivKatedre)
                {
                    nazivKatedre = value;
                    OnPropertyChanged("NazivKatedre");
                }
            }
        }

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

        private List<Profesor> _profesoriNaKatedri;

        public void setSpisakProfesora(List<Profesor> p)
        {
            _profesoriNaKatedri = p;
        }

        public List<Profesor> getSpisakProfesora()
        {
            return _profesoriNaKatedri;
        }
        
        public KatedraDTO()
        {
            nastavnik = new Profesor(); 
        }

        public KatedraDTO(Katedra k)
        {
          

            Id = k.Id;

            
            //_fullName = p.getNastavnik().Ime + " " + p.getNastavnik().Prezime;

            if (k.getNastavnik() == null)
            {
                Console.WriteLine("GREŠKA: Nastavnik je null za predmet sa ID: " + k.Id);
                _fullName = "Nema profesora";
            }
            else
            {
                setProfesor(k.getNastavnik());
                Console.WriteLine("Profesor: " + k.getNastavnik().Ime + " " + k.getNastavnik().Prezime);
                _fullName = k.getNastavnik().Ime + " " + k.getNastavnik().Prezime;
            }
            NazivKatedre = k.NazivKatedre;
            SifraKatedre = k.SifraKatedre;
            setSpisakProfesora(k.getSpisakProfesora());
        }
        public string Error => null;
        private Regex _NazivKatedreRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ0-9]+[A-Za-zčćšđžČĆŠĐŽ0-9]*");
        private Regex _SifraKatedreRegex = new Regex("[A-Za-zčćšđžČĆŠĐŽ0-9]+[A-Za-zčćšđžČĆŠĐŽ0-9]*");
        

        public string this[string columnName]
        {
            get
            {
                string currentLanguage = (Application.Current as App)?.CurrentLanguage() ?? "sr-RS";

                if (columnName == "NazivKatedre")
                {
                    if (string.IsNullOrEmpty(NazivKatedre))
                    {
                        return currentLanguage == "en-US"
                            ? "Please enter the department name."
                            : "Unesite naziv katedre.";
                    }

                    Match match = _NazivKatedreRegex.Match(NazivKatedre);
                    if (!match.Success)
                    {
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                    }
                }
                else if (columnName == "SifraKatedre")
                {
                    if (string.IsNullOrEmpty(SifraKatedre))
                    {
                        return currentLanguage == "en-US"
                            ? "Please enter the department code."
                            : "Unesite šifru katedre.";
                    }

                    Match match = _SifraKatedreRegex.Match(SifraKatedre);
                    if (!match.Success)
                    {
                        return currentLanguage == "en-US"
                            ? "Invalid format. Please try again."
                            : "Format nije dobar. Pokušajte opet.";
                    }
                }

                return null;
            }

        }
        private readonly string[] _validatedProperties = {"NazivKatedre", "SifraKatedre" };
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

        public Katedra ToKatedra()
        {
            if (getProfesor() != null)
            {
                return new Katedra(Id, sifraKatedre, nazivKatedre, nastavnik.Id);
            }
            return new Katedra(Id, sifraKatedre, nazivKatedre, -1);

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
