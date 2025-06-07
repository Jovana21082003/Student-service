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
        PRVA = 0,
        DRUGA = 1,
        TRECA = 2,
        CETVRTA = 3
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
        public void setSpisakPolozili(List<Student> s)
        {
            _spisakPolozenih = s;
        }

        public List<Student> getSpisakPolozili()
        {
            return _spisakPolozenih;
        }

        private List<Student> _spisakNepolozenih;

        public void setSpisakPali(List<Student> s)
        {
            _spisakNepolozenih = s;
        }

        public List<Student> getSpisakPali()
        {
            return _spisakNepolozenih;
        }


        public Predmet(String predmetID, String naziv, Semestar s, int p, GodinaStudiranja gs, int brE)
        {

            _predmetID = predmetID;
            _nazivPredmeta = naziv;
            _semestar = s;
            _profesorId = p;
            _profesorNaPredmetu = _profesorNaPredmetu = (p == -1) ? null : new Profesor();
            _godinaStudiranja = gs;
            _brESPB = brE;

            _spisakNepolozenih = new List<Student>();
            _spisakPolozenih = new List<Student>();



        }
        public Predmet(int id, String predmetID, String naziv, Semestar s, int p, GodinaStudiranja gs, int brE)
        {
            Id = id;
            _predmetID = predmetID;
            _nazivPredmeta = naziv;
            _semestar = s;
            _profesorId = p;
            _profesorNaPredmetu = _profesorNaPredmetu = (p == -1) ? null : new Profesor();

            _godinaStudiranja = gs;
            _brESPB = brE;

            _spisakNepolozenih = new List<Student>();
            _spisakPolozenih = new List<Student>();


        }

        public Predmet()
        {
            _profesorNaPredmetu = new Profesor();
        }

        public override string ToString()
        {
            string _recenica ="Predmet je: "+" \n id je: "+Id+"\n predmet ID je: "+_predmetID+"\n naziv predmeta je: "+_nazivPredmeta+"\n"+
                "\n broj ESPB poena je: "+_brESPB.ToString() + "\n semestar je: ";
            if (_semestar.ToString() == "LETNJI")
            {
                _recenica += "Letnji";
            }
            else _recenica += "Zimski";

            _recenica += "\n Godina je: ";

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
            }else _recenica += " cetvrta";
            _recenica += "\n studenti koji su polozili predmet su: ";
            _recenica += "\n studenti koji su pali predmet su: ";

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
                _profesorId.ToString(),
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
            _profesorId= int.Parse(values[4]);
            _profesorNaPredmetu = (_profesorId == -1) ? null : new Profesor();
            _godinaStudiranja = (GodinaStudiranja)Enum.Parse(typeof(GodinaStudiranja), values[5]);
            _brESPB= int.Parse(values[6]);

        }





    }
}
