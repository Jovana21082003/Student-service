using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Model
{
    public class OcenaNaIspitu
    {
        private string _studentId;
        public string StudentId
        {
            get { return _studentId; }
            set { _studentId = value; }
        }

        private string _predmetId;
        public string PredmetId
        {
            get { return _predmetId; }
            set { _predmetId = value; }
        }

        private int _ocena;
        public int Ocena
        {
            get { return _ocena; }
            set { 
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

        public OcenaNaIspitu(string student ,string predmet, int ocena, DateTime datum )
        {
            _studentId = student;
            _predmetId = predmet;
            _ocena = ocena;
            _datumIspita = datum;
        }



    }
}
