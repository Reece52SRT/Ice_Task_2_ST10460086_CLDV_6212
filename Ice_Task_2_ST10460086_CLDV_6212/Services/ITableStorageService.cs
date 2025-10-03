using Azure.Data.Tables;

namespace Ice_Task_2_ST10460086_CLDV_6212.Services
{
    public interface ITableStorageService<T> where T : class, ITableEntity, new()
    {
        Task CreateIfNotExistsAsync(string tableName);
        Task<T?> GetAsync(string tableName, string partitionKey, string rowKey);
        Task<IEnumerable<T>> QueryAsync(string tableName, string partitionKey = null);
        Task UpsertAsync(string tableName, T entity);
        Task DeleteAsync(string tableName, string partitionKey, string rowKey);
    }
}
