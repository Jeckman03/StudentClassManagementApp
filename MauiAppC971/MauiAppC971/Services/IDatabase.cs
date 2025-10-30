using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C971.Services
{
    public interface IDatabase<T> where T : class
    {
        Task<List<T>> GetItemsAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T item);
        Task DeleteAsync(T item);

    }
}
