using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using osisisi_projekat.Model;

namespace GUI.DTO
{
    public class OcenaDTO: INotifyPropertyChanged
    {
        public int Id { get; set; }

        private int _studentId;
        public int StudentId
        {
            get { return _studentId; }
            set { _studentId = value; }
        }


        private int _predmetId;
        public int PredmetId
        {
            get { return _predmetId; ; }
            set { _predmetId = value; }
        }

        private int _ocena;
        public int Ocena
        {
            get { return _ocena; }
            set
            {
                if (value >= 6 && value <= 10)
                {
                    _ocena = value;
                }
            }
        }

        private DateTime _datumIspita;
        public DateTime DatumIspita
        {
            get { return _datumIspita; }
            set { _datumIspita = value; }
        }

        public OcenaNaIspitu ToOcena()
        {
            return new OcenaNaIspitu(Id, _studentId, _predmetId, _ocena, _datumIspita);
        }


        public int ESPB { get; set; }
        public string NazivPredmeta { get; set; }


        public OcenaDTO()
        {
        }


        public OcenaDTO(OcenaNaIspitu o)
        {
            Id = o.Id;
            _studentId = o.StudentId;
            _predmetId = o.PredmetId;
            _ocena = o.Ocena;
            _datumIspita = o.DatumIspita;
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
