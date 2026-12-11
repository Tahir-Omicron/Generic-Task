namespace GenericTask.Models;

class Student : BaseEntity
{
    public string Name { get; }
    public string Surname { get; }

    public Student(int id, string name, string surname) : base(id)
    {
        Name = name;
        Surname = surname;
    }

    public override string ToString()
    {
        return $"{Id}. {Name} {Surname}";
    }
}
