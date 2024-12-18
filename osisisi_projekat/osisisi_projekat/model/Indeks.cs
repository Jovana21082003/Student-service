using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class Indeks : ISerializable
    {
        public int Id { get; set; }

        protected string _smer;
        public string Smer
        {
            get { return _smer; }
            set { _smer = value; }
        }

        protected string _brojUpisa;
        public string BrojUpisa
        {
            get { return _brojUpisa; }
            set { _brojUpisa = value; }
        }

        private string _godUpisa;
        public string GodUpisa
        {
            get { return _godUpisa; }
            set { _godUpisa = value; }
        }







        public Indeks() { }

        public Indeks (string smer, string brojUpisa, string godUpisa)
        {
            _smer = smer;
            _brojUpisa = brojUpisa;
            _godUpisa = godUpisa;
           
        }
        public Indeks(int id, string smer, string brojUpisa, string godUpisa)
        {
            Id = id;
            _smer = smer;
            _brojUpisa = brojUpisa;
            _godUpisa = godUpisa;

        }
        public override string ToString()
        {
            String poruka = "Indeks: " + "\n ID:"+ Id + "\n"+ _smer  + _brojUpisa + "/"  + _godUpisa;
            return poruka;
        }
        
        public string[] ToCSV()
        {
            string[] csvValues =
            {

                Id.ToString(),
                _smer,
                _brojUpisa,
                _godUpisa


            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            Id = int.Parse(values[0]);
            Smer = values[1];
            BrojUpisa = values[2];
            GodUpisa = values[3];


        }


        }
}
