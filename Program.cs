using System;

public class Student
{
    public string name;
    public int id;

    public Student()
    {
        name = "Unknown";
        id = 0;
    }

    public Student(String name, int id)
    {
        this.name = name;
        this.id = id;
    }
    public void showInfo()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("ID: " + id);
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Student s1 = new Student();
        Student s3 = new Student("John", 100);
        Student s2 = new Student("Anamul", 101); 
        s1.showInfo();
        s2.showInfo();
        s3.showInfo();
    }
}