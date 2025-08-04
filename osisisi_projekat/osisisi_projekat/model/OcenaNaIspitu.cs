using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using osisisi_projekat.Observer;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class OcenaNaIspitu : ISerializable
    {

        public int Id { get; set; }

        private int _studentId;
        public int StudentId
        {
            get { return _studentId ; }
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

        public OcenaNaIspitu(int student ,int predmet, int ocena, DateTime datum )
        {
            StudentId = student;
            PredmetId = predmet;
            Ocena = ocena;
            DatumIspita = datum;
        }

        public OcenaNaIspitu(int id,int student, int predmet, int ocena, DateTime datum)
        {
            Id = id;
            StudentId = student;
            PredmetId = predmet;
            Ocena = ocena;
            DatumIspita = datum;
        }

        public OcenaNaIspitu() { }

        public override string ToString()
        {
            String poruka = "Ocene: " + "\n ID:" + Id + "\nStudent:" + StudentId + "\n Predmet: "+  PredmetId + "\n Ocena:"+ _ocena + "\nDatum: "+ _datumIspita;
            return poruka;
        }


        public string[] ToCSV()
        {
            string[] csvValues =
            {

                Id.ToString(),
                StudentId.ToString(),
                PredmetId.ToString(),
                _ocena.ToString(),
                _datumIspita.ToString()

            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            Id = int.Parse(values[0]);
            StudentId = int.Parse(values[1]);
            PredmetId = int.Parse(values[2]);
            Ocena = int.Parse(values[3]);
            DatumIspita = DateTime.Parse(values[4]);


        }

    }
}
