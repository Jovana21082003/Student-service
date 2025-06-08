using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;


namespace osisisi_projekat.Model
{
    public class Katedra : ISerializable
    {

        public int Id { get; set; }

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

        private int _profesorId = -1;
        public int ProfesorId
        {
            get { return _profesorId; }
            set { _profesorId = value; }
        }

        private Profesor _profesorNaPredmetu;

        public void setNastavnik(Profesor p)
        {
            _profesorNaPredmetu = p;
        }

        public Profesor getNastavnik()
        {
            return _profesorNaPredmetu;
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

        public Katedra(string sifraKatedre, string nazivKatedre, int p)
        {
            _sifraKatedre = sifraKatedre;
            _nazivKatedre = nazivKatedre;
            _profesorId = p;
            _profesorNaPredmetu = _profesorNaPredmetu = (p == -1) ? null : new Profesor();
            _profesoriNaKatedri = new List<Profesor>();

        }

        public Katedra(int id,string sifraKatedre, string nazivKatedre, int p)
        {
            Id = id;
            _sifraKatedre = sifraKatedre;
            _nazivKatedre = nazivKatedre;
            _profesorId = p;
            _profesorNaPredmetu = _profesorNaPredmetu = (p == -1) ? null : new Profesor();
            _profesoriNaKatedri = new List<Profesor>();

        }

        public Katedra() {
            
        }

        public override string ToString()
        {
            String poruka = "Katedra: " + "\n ID:" + Id + "\n" + " Sifra katedre:"+ _sifraKatedre + "\n Naziv:" + _nazivKatedre + "\n Sef katedre: " + _profesorId.ToString() + "\n Spisak profesora: " ;
            return poruka;
        }
        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                _sifraKatedre,
                _nazivKatedre,
                _profesorId.ToString()

            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            _sifraKatedre = values[1];
            _nazivKatedre = values[2];
            _profesorId = int.Parse(values[3]);
            _profesorNaPredmetu = (_profesorId == -1) ? null : new Profesor();



        }
        }
}
