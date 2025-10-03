using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ice_Task_2_ST10460086_CLDV_6212.Services
{
    public class TableStorageService<T> : ITableStorageService<T> where T : class, ITableEntity, new()
    {
        private readonly TableServiceClient _tableServiceClient;

        public TableStorageService(TableServiceClient tableServiceClient)
        {
            _tableServiceClient = tableServiceClient;
        }

        public async Task CreateIfNotExistsAsync(string tableName)
        {
            await _tableServiceClient.CreateTableIfNotExistsAsync(tableName);
        }

        public async Task<T?> GetAsync(string tableName, string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            try
            {
                var response = await tableClient.GetEntityAsync<T>(partitionKey, rowKey);
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task<IEnumerable<T>> QueryAsync(string tableName, string? partitionKey = null)
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);

            // Build filter if partitionKey specified
            string? filter = null;
            if (!string.IsNullOrWhiteSpace(partitionKey))
            {
                filter = TableClient.CreateQueryFilter($"PartitionKey eq {partitionKey}");
            }

            var query = tableClient.QueryAsync<T>(filter: filter);
            var results = new List<T>();
            await foreach (var item in query)
            {
                results.Add(item);
            }
            return results;
        }

        public async Task UpsertAsync(string tableName, T entity)
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            await tableClient.UpsertEntityAsync(entity, TableUpdateMode.Replace);
        }

        public async Task DeleteAsync(string tableName, string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            await tableClient.DeleteEntityAsync(partitionKey, rowKey);
        }
    }
}
