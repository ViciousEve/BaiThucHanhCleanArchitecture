using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Application.Ports;
using Domain.ValueObjects;
using Infrastructure.Persistence;
using Task = Domain.Entities.Task;

namespace Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _filePath;

        public TaskRepository(string filePath)
        {
            _filePath = filePath;

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }
        public void Delete(TaskId id)
        {             
            var records = LoadAll();
            var recordToDelete = records.FirstOrDefault(r => r.Id == id.Value);
            if (recordToDelete != null)
            {
                records.Remove(recordToDelete);
                SaveAll(records);
            }
        }

        public Task? FindById(TaskId id)
        {
            var records = LoadAll();
            var record = records.FirstOrDefault(r => r.Id == id.Value);
            return record != null ? ToEntity(record) : null;
        }

        public List<Task> FindByStatus(Domain.ValueObjects.TaskStatus status)
        {
            return LoadAll()
                .Where(r => r.Status == status.ToString())
                .Select(ToEntity)
                .ToList();
        }

        public void Save(Task task)
        {
            var records = LoadAll();
            var existing = records.FirstOrDefault(r => r.Id == task.Id.Value);

            if (existing != null)
            {
                existing.Title = task.Title;
                existing.Description = task.Description;
                existing.Status = task.Status.ToString();
            }
            else
            {
                records.Add(ToRecord(task));
            }

            SaveAll(records);
        }

        //helpers
        private List<FileTaskRecord> LoadAll()
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<FileTaskRecord>>(json)
                   ?? new List<FileTaskRecord>();
        }

        private void SaveAll(List<FileTaskRecord> records)
        {
            var json = JsonSerializer.Serialize(records, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }

        private static FileTaskRecord ToRecord(Task task)
        {
            return new FileTaskRecord
            {
                Id = task.Id.Value,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status.ToString(),
                CreatedAt = task.CreatedAt
            };
        }

        private static Task ToEntity(FileTaskRecord record)
        {
            var task = new Task(
                new TaskId(record.Id),
                record.Title,
                record.Description
            );

            task.ChangeStatus(Enum.Parse<Domain.ValueObjects.TaskStatus>(record.Status));

            return task;
        }
    }
}
