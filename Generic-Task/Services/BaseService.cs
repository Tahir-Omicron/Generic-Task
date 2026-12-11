using GenericTask.Models;

namespace GenericTask.Services;

abstract class BaseService<T> where T : BaseEntity
{
    private readonly List<T> items = new List<T>();

    public void Add(T item)
    {
        if (GetById(item.Id) != null)
            throw new ArgumentException("Bu ID ilə qeyd artıq var.");

        items.Add(item);
    }

    public List<T> GetAll()
    {
        return new List<T>(items);
    }

    public T? GetById(int id)
    {
        foreach (T item in items)
        {
            if (item.Id == id)
                return item;
        }

        return null;
    }

    public bool Remove(int id)
    {
        T? item = GetById(id);
        if (item == null)
            return false;

        return items.Remove(item);
    }
}
