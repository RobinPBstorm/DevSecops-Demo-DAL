using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_DevSevcops_Garage.Dapper.DAL.Interfaces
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
