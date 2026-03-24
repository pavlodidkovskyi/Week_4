public class Course
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public string Teacher { get; private set; }

    public Course(int id, string name, string teacher)
    {
        Id = id;
        Name = name;
        Teacher = teacher;
    }

    public string GetInfo()
    {
        return Id + " - " + Name + " (Викладач: " + Teacher + ")";
    }
}

public class Student
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public List<Course> EnrolledCourses { get; private set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
        EnrolledCourses = new List<Course>();
    }

    public void AddCourse(Course course)
    {
        EnrolledCourses.Add(course);
    }

    public string GetInfo()
    {
        return Id + " - " + Name + " (Курсів: " + EnrolledCourses.Count + ")";
    }

    public void ShowMyCourses()
    {
        Console.WriteLine("Курси студента " + Name + ":");
        foreach (Course c in EnrolledCourses)
        {
            Console.WriteLine(c.GetInfo());
        }
    }
}

public class University
{
    private List<Course> allCourses = new List<Course>();
    private Dictionary<int, Student> students = new Dictionary<int, Student>();
    private Queue<Student> registrationQueue = new Queue<Student>();
    private Stack<string> history = new Stack<string>();

    public void AddCourse(Course course)
    {
        if (course != null)
        {
            allCourses.Add(course);
            history.Push("Додано новий курс: " + course.Name);
        }
        else
        {
            Console.WriteLine("EROR неможливо додати порожній курс");
        }
    }

    public void RegisterStudent(Student student)
    {
        if (student != null && !students.ContainsKey(student.Id))
        {
            students[student.Id] = student;
            history.Push("Зареєстровано студента: " + student.Name);
        }
        else
        {
            Console.WriteLine("EROR студент порожній або ID вже існує");
        }
    }

    public void EnrollStudent(int studentId, Course course)
    {
        if (students.ContainsKey(studentId))
        {
            if (course != null)
            {
                Student s = students[studentId];
                s.AddCourse(course);
                history.Push("Студента " + s.Name + " записано на курс " + course.Name);
            }
            else
            {
                Console.WriteLine("EROR курс не задано");
            }
        }
        else
        {
            Console.WriteLine("EROR студента з ID " + studentId + " не знайдено");
        }
    }

    public void AddToQueue(int studentId)
    {
        if (students.ContainsKey(studentId))
        {
            Student s = students[studentId];
            registrationQueue.Enqueue(s);
            history.Push("Студента " + s.Name + " поставлено в чергу");
        }
        else
        {
            Console.WriteLine("EROR студента з ID " + studentId + " немає в базі");
        }
    }

    public void EnrollNextFromQueue(Course course)
    {
        if (registrationQueue.Count > 0)
        {
            if (course != null)
            {
                Student s = registrationQueue.Dequeue();
                s.AddCourse(course);
                history.Push("Студента " + s.Name + " з черги записано на курс " + course.Name);
            }
            else
            {
                Console.WriteLine("EROR курс не задано");
            }
        }
        else
        {
            Console.WriteLine("EROR черга порожня, немає кого записувати");
        }
    }

    public void ShowAllCourses()
    {
        Console.WriteLine("ALL COURSES");
        if (allCourses.Count == 0)
        {
            Console.WriteLine("Список курсів порожній");
        }
        foreach (Course c in allCourses)
        {
            Console.WriteLine(c.GetInfo());
        }
    }

    public void ShowStudentCourses(int studentId)
    {
        if (students.ContainsKey(studentId))
        {
            students[studentId].ShowMyCourses();
        }
        else
        {
            Console.WriteLine("EROR студента з ID " + studentId + " не знайдено");
        }
    }

    public void ShowHistory()
    {
        Console.WriteLine("History");
        if (history.Count == 0)
        {
            Console.WriteLine("No History");
        }
        while (history.Count > 0)
        {
            Console.WriteLine(history.Pop());
        }
    }
}

class Program
{
    static void Main()
    {
        University myUni = new University();

        Course math = new Course(1, "Calculus", "Daria Stola");
        Course prog = new Course(2, "OOP", "Illia Prykhodko");

        myUni.AddCourse(math);
        myUni.AddCourse(prog);

        Student s1 = new Student(101, "Ваня");
        Student s2 = new Student(102, "Коля");
        Student s3 = new Student(103, "Вася");

        myUni.RegisterStudent(s1);
        myUni.RegisterStudent(s2);
        myUni.RegisterStudent(s3);

        myUni.EnrollStudent(101, math);

        myUni.AddToQueue(102);
        myUni.AddToQueue(103);

        myUni.EnrollNextFromQueue(prog);
        myUni.EnrollNextFromQueue(math);

        myUni.ShowAllCourses();
        myUni.ShowStudentCourses(101);
        myUni.ShowStudentCourses(102);

        myUni.ShowHistory();
    }
}