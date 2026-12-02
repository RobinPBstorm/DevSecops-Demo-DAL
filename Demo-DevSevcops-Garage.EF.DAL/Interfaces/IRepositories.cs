namespace Demo_DevSevcops_Garage.EF.DAL.Interfaces
{
    public interface IRepositories<K,T>
    {
        // CRUD
        // Create
        K Create(T toInsert);

        // Read
        IEnumerable<T> GetAll();
        T? GetById(K id);

        // Update
        bool Update(K  id, T toUpdate);
        // Delete
        bool Delete(K id);

    }
}
