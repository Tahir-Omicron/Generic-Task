namespace GenericTask.Models;

class BaseEntity
{
    public int Id { get; }

    protected BaseEntity(int id)
    {
        Id = id;
    }
}
