namespace GenericTask.Models;

class Group : BaseEntity
{
    public string GroupName { get; }
    public List<Student> Students { get; }

    public Group(int id, string groupName, List<Student> students) : base(id)
    {
        GroupName = groupName;
        Students = students;
    }

    public override string ToString()
    {
        return $"{Id}. {GroupName} ({Students.Count} tələbə)";
    }
}
