using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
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

        public override string ToString()
        {
            string _recenica = "Id je: "+Id+" Predmet ID je: "+_predmetID+" Naziv predmeta je: "+_nazivPredmeta+" Profesor je: "+_profesor+
                " Broj ESPB poena je: "+_brESPB.ToString() + " Semestar je: ";
            if (_semestar.ToString() == "LETNJI")
            {
                _recenica += "Letnji";
            }
            else _recenica += "Zimski";

            _recenica += " Godina je ";

            if (_godinaStudiranja.ToString() == "PRVA")
            {
                _recenica += " prva";
            } else if( _godinaStudiranja.ToString() == "DRUGA")
            {
                _recenica += " druga";
            }
            else if (_godinaStudiranja.ToString() == "TRECA")
            {
                _recenica += " treca";
            }_recenica += " cetvrta";
            _recenica += " Studenti koji su polozili predmet su: ";
            _recenica += " STudenti koji su pali predmet su: ";

            return _recenica;
        }
        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                _predmetID,
                _nazivPredmeta,
                _semestar.ToString(),
                _profesor,
                _godinaStudiranja.ToString(),
                _brESPB.ToString()



        };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            _predmetID = values[1];
            _nazivPredmeta = values[2];
            _semestar = (Semestar) Enum.Parse(typeof(Semestar),values[3]);
            _profesor=values[4];
            _godinaStudiranja = (GodinaStudiranja)Enum.Parse(typeof(GodinaStudiranja), values[5]);
            _brESPB= int.Parse(values[6]);

        }





    }
}
