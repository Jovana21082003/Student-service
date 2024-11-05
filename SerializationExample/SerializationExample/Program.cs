using SerializationExample.Model;
using SerializationExample.Storage;

namespace SerializationExample;

class Program
{
    static void Main(string[] args)
    {
        List<Professor> professors = ProfessorExample();

        List<Subject> subjects = SubjectExample(professors);

        List<Student> students = StudentExample(subjects);

        PrintProfessors(professors);
        PrintSubjects(subjects);
        PrintStudents(students);

        Console.ReadKey();
    }

    static List<Professor> ProfessorExample()
    {
        // Serijalizacija profesora
        List<Professor> professors = new List<Professor>
        {
            new Professor(1, "Professor1"),
            new Professor(2, "Professor2")
        };
        Storage<Professor> professorStorage = new Storage<Professor>("professors.txt");
        professorStorage.Save(professors);

        // Deserijalizacija profesora
        professors = professorStorage.Load();

        return professors;
    }

    static List<Subject> SubjectExample(List<Professor> professors)
    {
        // Serijalizacija predmeta
        List<Subject> subjects = new List<Subject>
        {
            new Subject(1, "subject1", 8, 1),
            new Subject(2, "subject2", 2, 1),
            new Subject(3, "subject3", 4, 2),
        };
        Storage<Subject> subjectStorage = new Storage<Subject>("subjects.txt");
        subjectStorage.Save(subjects);

        // Deserijalizacija predmeta
        subjects = subjectStorage.Load();

        // Uvezivanje predmeta sa profesoraima (one to many)
        foreach (Subject subject in subjects)
        {
            Professor professor = professors.Find(p => p.Id == subject.ProfessorId);
            professor.Subjects.Add(subject);
            subject.Professor = professor;
        }

        return subjects;
    }

    static List<Student> StudentExample(List<Subject> subjects)
    {
        List<Student> students = new List<Student>
        {
            new Student(1, "student1"),
            new Student(2, "student2")
        };
        // Serijalizacija studenata
        Storage<Student> studentStorage = new Storage<Student>("students.txt");
        studentStorage.Save(students);

        // Deserijalizacija studenata
        students = studentStorage.Load();


        // Veza student - predment je many to many
        // Serijalizujemo je pomocu klase StudentSubject, koja ima one to many vezu sa oba entiteta

        List<StudentSubject> studentSubjects = new List<StudentSubject>
        {
            new StudentSubject(1, 1),
            new StudentSubject(1, 3),
            new StudentSubject(2, 2),
            new StudentSubject(2, 3)
        };
        Storage<StudentSubject> studentSubjectStorage = new Storage<StudentSubject>("studentSubject.txt");
        studentSubjectStorage.Save(studentSubjects);

        // deserijalizacija studenta
        studentSubjects = studentSubjectStorage.Load();


        // Uvezivanje studenata i predmeta
        foreach (StudentSubject studentSubject in studentSubjects)
        {
            Student student = students.Find(s => s.Id == studentSubject.StudentId);
            Subject subject = subjects.Find(s => s.Id == studentSubject.SubjectId);
            student.Subjects.Add(subject);
            subject.Students.Add(student);
        }

        return students;
    }


    static void PrintProfessors(List<Professor> professors)
    {
        Console.WriteLine("### Professors ###");
        foreach (Professor p in professors)
            Console.WriteLine(p);
    }

    static void PrintSubjects(List<Subject> subjects)
    {
        Console.WriteLine("### Subjects ###");
        foreach (Subject s in subjects)
            Console.WriteLine(s);
    }

    static void PrintStudents(List<Student> students)
    {
        Console.WriteLine("### Students ###");
        foreach (Student s in students)
            Console.WriteLine(s);
    }
}