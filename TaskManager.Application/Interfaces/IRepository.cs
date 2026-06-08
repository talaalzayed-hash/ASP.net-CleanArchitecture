namespace TaskManager.Application.Interfaces;

public interface IRepository
{
    void AddEntity<T>(T entity);
    void RemoveEntity<T>(T entity);
    bool SaveChanges();
}