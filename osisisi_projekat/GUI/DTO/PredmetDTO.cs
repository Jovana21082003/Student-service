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
                    OnPropertyChanged("PredmetID");
                }
            }
        }

        private string nazivPredmeta;
        public string NaziPredmeta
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
