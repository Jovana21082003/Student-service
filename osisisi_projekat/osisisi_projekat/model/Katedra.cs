using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Model
{
    public class Katedra
    {
        private string _sifraKatedre;
        public string SifraKatedre
        {
            get { return _sifraKatedre; }
            set { _sifraKatedre = value; }
        }

       private string _nazivKatedre;
        public string NazivKatedre
        {
            get { return _nazivKatedre; }
            set { _nazivKatedre = value; }
        }

        private string _sefKatedre;
        public string SefKatedre
        {
            get { return _sefKatedre; }
            set { _sefKatedre = value; }
        }

        private List<string> _profesoriNaKatedri;

        public Katedra(string sifraKatedre, string nazivKatedre, string sefKatedre)
        {
            _sifraKatedre = sifraKatedre;
            _nazivKatedre = nazivKatedre;
            _sefKatedre = sefKatedre;
            _profesoriNaKatedri = new List<string>();

        }


    }
}
