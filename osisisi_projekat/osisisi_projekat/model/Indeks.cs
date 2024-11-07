using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class Indeks
    {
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
        public override string ToString()
        {
            String poruka = "Indeks: " + _smer  + _brojUpisa + "/"  + _godUpisa;
            return poruka;
        }
    }
}
