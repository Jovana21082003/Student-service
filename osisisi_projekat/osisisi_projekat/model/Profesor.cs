using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Model
{
    class Profesor : Osoba {

        private String _profesorID;

        public String ProfesorID {

            get { return _profesorID; }
            set { _profesorID = value; }

        }


        private String _brLicne;

        public string BrLicne { 
        
            get { return _brLicne; }    
            set { _brLicne = value;}
        }

        private string _zvanje;

        public string Zvanje { 
        
            get { return _zvanje; }
            set { _zvanje = value; }
        }

        private int _godineStaza;

        public int GodineStaza { 
        
            get {return _godineStaza;}
            set {_godineStaza = value;}
        }

        public Profesor(String ime, String prz, DateTime datR, String kontTelefon, String email, String ulica, String broj, String grad, String drzava, String pID, String brLicne, String zvanje, int godStaza) {

            _ime = ime;
            _prezime = prz;
            _datumRodjenja = datR;
            _kontaktTelefon = kontTelefon;
            _email = email;
            _adresa = new Adresa(ulica, broj, grad, drzava);
            _profesorID = pID;
            _brLicne = brLicne;
            _zvanje = zvanje;  
            _godineStaza= godStaza;
        }


        public override string ToString()
        {
            String poruka_prof = "Profesor: " + _ime + " " + _prezime + ", zvanje: " + _zvanje + ", godine staza" + _godineStaza + _adresa.ToString() ;
            return poruka_prof;
        }

    }
    }
