using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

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

        private string sefKatedre;
        public string SefKatedre
        {
            get
            {
                return sefKatedre;
            }
            set
            {
                if (value != sefKatedre)
                {
                    sefKatedre= value;
                    OnPropertyChanged("SefKatedre");
                }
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

        }

        public KatedraDTO(Katedra k)
        {
            Id = k.Id;
            SefKatedre = k.SefKatedre;
            NazivKatedre = k.NazivKatedre;
            SifraKatedre = k.SifraKatedre;
            setSpisakProfesora(k.getSpisakProfesora());
        }
        public string Error => null;
        private Regex _NazivKatedreRegex = new Regex("[A-Za-z0-9]+[A-Za-z0-9]*");
        private Regex _SifraKatedreRegex = new Regex("[A-Za-z0-9]+[A-Za-z0-9]*");
        private Regex _SefKatedreRegex = new Regex("[A-Za-z]+ [A-Za-z]+");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "NazivKatedre")
                {
                    if (string.IsNullOrEmpty(NazivKatedre))
                        return "Unesite naziv katedre.";

                    Match match = _NazivKatedreRegex.Match(NazivKatedre);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";

                }
                else if (columnName == "SefKatedre")
                {
                    if (string.IsNullOrEmpty(SefKatedre))
                        return "Unesite sefa katedre.";

                    Match match = _SefKatedreRegex.Match(SefKatedre);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }
                else if (columnName == "SifraKatedre")
                {
                    if (string.IsNullOrEmpty(SifraKatedre))
                        return "Unesite sifru Katedre.";

                    Match match = _SifraKatedreRegex.Match(SifraKatedre);
                    if (!match.Success)
                        return "Format nije dobar. Pokusajte opet.";
                }

                return null;
            }
        }
        private readonly string[] _validatedProperties = { "SefKatedre", "NazivKatedre", "SifraKatedre" };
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
            return new Katedra(Id,sifraKatedre, nazivKatedre, sefKatedre);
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
