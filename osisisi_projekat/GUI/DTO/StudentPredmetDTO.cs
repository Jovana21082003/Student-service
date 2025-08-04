using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Model;

namespace GUI.DTO
{
    public class StudentPredmetDTO: INotifyPropertyChanged
    {
        public int Id { get; set; }

        private int _studentId;
        public int StudentId
        {
            get { return _studentId; }
            set { _studentId = value; }
        }


        private int _predmetId;
        public int PredmetId
        {
            get { return _predmetId; ; }
            set { _predmetId = value; }
        }

        public StudentPredmet ToStudentPredmet()
        {
            return new StudentPredmet(Id, _studentId, _predmetId);
        }

        public StudentPredmetDTO()
        {
        }


        public StudentPredmetDTO(StudentPredmet o)
        {
            Id = o.Id;
            _studentId = o.StudentId;
            _predmetId = o.PredmetId;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}
