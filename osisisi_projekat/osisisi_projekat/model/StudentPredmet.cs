using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class StudentPredmet : ISerializable
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int PredmetId { get; set; }

 

        public StudentPredmet() { }

        public StudentPredmet(int s, int p)
        {
            StudentId = s;
            PredmetId = p;
        }

        public StudentPredmet(int id, int s, int p)
        {
            Id = id;
            StudentId = s;
            PredmetId = p;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                 Id.ToString(),
                 StudentId.ToString(),
                 PredmetId.ToString()

        };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            Id = int.Parse(values[0]);
            StudentId = int.Parse(values[1]);
            PredmetId = int.Parse(values[2]);

        }
    }
}
