using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;
namespace osisisi_projekat.Model
{
    public enum GodinaStudiranja
    {
        PRVA = 1,
        DRUGA = 2,
        TRECA = 3,
        CETVRTA = 4
    }
    public enum Semestar { LETNJI, ZIMSKI }

   public class Predmet : ISerializable
    {
        public int Id { get; set; }

        private String _predmetID;
        public String PredmetID
        {
            get { return _predmetID; }
            set { _predmetID = value; }
        }
        private String _nazivPredmeta;
        public String NazivPredmeta
        {
            get { return _nazivPredmeta; }
            set { _nazivPredmeta = value; }
        }
        private Semestar _semestar;
        public Semestar Semestar1

        {
            get { return _semestar; }
            set { _semestar = value; }
        }

        //PROVERITI OVO ZA PROFERSORA, da li ovo ili objekat 
        private string _profesor;
        public String Profesor
        {
            get { return _profesor; }
            set { _profesor = value; }
        }
        private GodinaStudiranja _godinaStudiranja;

        public GodinaStudiranja GodStud

        {
            get { return _godinaStudiranja; }
            set { _godinaStudiranja = value; }
        }
        private int _brESPB;
        public int BrESPB
        {
            get { return _brESPB; }
            set { _brESPB = value; }

        }
        private List<Student> _spisakPolozenih;
        private List<Student> _spisakNepolozenih;

        public Predmet(String predmetID, String naziv, Semestar s, String p, GodinaStudiranja gs, int brE)
        {

            _predmetID = predmetID;
            _nazivPredmeta = naziv;
            _semestar = s;
            _profesor = p;
            _godinaStudiranja = gs;
            _brESPB = brE;

            _spisakNepolozenih = new List<Student>();
            _spisakPolozenih = new List<Student>();


        }
        public Predmet(int id, String predmetID, String naziv, Semestar s, String p, GodinaStudiranja gs, int brE)
        {
            Id = id;
            _predmetID = predmetID;
            _nazivPredmeta = naziv;
            _semestar = s;
            _profesor = p;
            _godinaStudiranja = gs;
            _brESPB = brE;

            _spisakNepolozenih = new List<Student>();
            _spisakPolozenih = new List<Student>();


        }

        public Predmet()
        {

        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {

        };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {

        }





    }
}
