namespace GenericTask.Models;

class Teacher : BaseEntity
{
    public string Name { get; }
    public string Surname { get; }

    public Teacher(int id, string name, string surname) : base(id)
    {
        Name = name;
        Surname = surname;
    }

    public override string ToString()
    {
        return $"{Id}. {Name} {Surname}";
    }
}
