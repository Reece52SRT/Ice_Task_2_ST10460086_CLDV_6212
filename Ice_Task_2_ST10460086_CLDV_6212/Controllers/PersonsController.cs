using Ice_Task_2_ST10460086_CLDV_6212.Models;
using Ice_Task_2_ST10460086_CLDV_6212.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Ice_Task_2_ST10460086_CLDV_6212.Controllers
{
    public class PersonsController : Controller
    {
        private readonly ITableStorageService<PersonEntity> _tableService;
        private const string TableName = "Persons";

        public PersonsController(ITableStorageService<PersonEntity> tableService)
        {
            _tableService = tableService;
        }

        public async Task<IActionResult> Index(string? partitionKey)
        {
            await _tableService.CreateIfNotExistsAsync(TableName);

            var items = await _tableService.QueryAsync(TableName, partitionKey);
            return View(items);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PersonEntity entity)
        {
            if (!ModelState.IsValid)
                return View(entity);

            // You may generate keys if none provided
            if (string.IsNullOrEmpty(entity.PartitionKey))
                entity.PartitionKey = "default";
            if (string.IsNullOrEmpty(entity.RowKey))
                entity.RowKey = Guid.NewGuid().ToString();

            await _tableService.UpsertAsync(TableName, entity);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            var entity = await _tableService.GetAsync(TableName, partitionKey, rowKey);
            if (entity == null)
                return NotFound();
            return View(entity);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PersonEntity entity)
        {
            if (!ModelState.IsValid)
                return View(entity);

            await _tableService.UpsertAsync(TableName, entity);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            var entity = await _tableService.GetAsync(TableName, partitionKey, rowKey);
            if (entity == null)
                return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            await _tableService.DeleteAsync(TableName, partitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
