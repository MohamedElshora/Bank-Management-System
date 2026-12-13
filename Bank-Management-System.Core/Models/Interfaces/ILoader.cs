namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface ILoader<T>
    {
        T? GetById(string id);
        IReadOnlyList<T> GetAll();
        void Add(T entity);
        bool Update(T entity);
        bool Delete(string id);
    }
}
