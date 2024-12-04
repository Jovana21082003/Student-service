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

        private Student _student;

        public void setStudent(Student s)
        {
            _student = s;
        }

        private string _studentId;
        public string StudentId
        {
            get { return _predmetId; }
            set { _predmetId = value; }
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

        public OcenaNaIspitu(int id,string student, string predmet, int ocena, DateTime datum)
        {
            Id = id;
            _studentId = student;
            _predmetId = predmet;
            _ocena = ocena;
            _datumIspita = datum;
        }

        public OcenaNaIspitu() { }

        public override string ToString()
        {
            String poruka = "Ocene: " + "\n ID:" + Id + "\nStudent:" + _studentId + "\n Predmet: "+  _predmetId + "\n Ocena:"+ _ocena + "\nDatum: "+ _datumIspita;
            return poruka;
        }


        public string[] ToCSV()
        {
            string[] csvValues =
            {

                Id.ToString(),
                _studentId,
                _predmetId,
                _ocena.ToString(),
                _datumIspita.ToString()

            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            Id = int.Parse(values[0]);
            StudentId = values[1];
            PredmetId = values[2];
            Ocena = int.Parse(values[3]);
            DatumIspita = DateTime.Parse(values[4]);


        }

    }
}
