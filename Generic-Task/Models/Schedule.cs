namespace GenericTask.Models;

class Schedule : BaseEntity
{
    public int RoomNumber { get; }
    public Group Group { get; }
    public Teacher Teacher { get; }

    public Schedule(int id, int roomNumber, Group group, Teacher teacher) : base(id)
    {
        RoomNumber = roomNumber;
        Group = group;
        Teacher = teacher;
    }

    public override string ToString()
    {
        return $"{Id}. Otaq {RoomNumber}, qrup {Group.GroupName}, müəllim {Teacher.Name} {Teacher.Surname}";
    }
}
