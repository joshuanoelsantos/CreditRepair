using Dapper;
using CreditRepair.Core.Interfaces;
using CreditRepair.Core.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace CreditRepair.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public TaskRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<List<TaskItem>> GetAll()
        {
            const string sql = @"
                SELECT Id, Title, Description, Status, CreatedAt
                FROM Tasks 
                ORDER BY CreatedAt DESC";

            using (var connection = CreateConnection())
            {
                var result = await connection.QueryAsync<TaskItem>(sql);
                return result.ToList();
            }
        }

        public async Task<TaskItem> GetById(Guid id)
        {
            const string sql = @"
                SELECT Id, Title, Description, Status, CreatedAt 
                FROM Tasks 
                WHERE Id = @Id";

            using (var connection = CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<TaskItem>(sql, new { Id = id });
            }
        }

        public async Task<List<TaskItem>> GetByStatus(Core.Enums.TaskStatus taskStatus)
        {
            const string sql = @"
                SELECT Id, Title, Description, Status, CreatedAt 
                FROM Tasks 
                WHERE Status = @Status 
                ORDER BY CreatedAt DESC";

            using (var connection = CreateConnection())
            {
                var result = await connection.QueryAsync<TaskItem>(sql, new { Status = (int)taskStatus });
                return result.ToList();
            }
        }

        public async Task Create(TaskItem item)
        {
            const string sql = @"
                INSERT INTO Tasks (Id, Title, Description, Status, CreatedAt)
                VALUES (@Id, @Title, @Description, @Status, @CreatedAt)";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(sql, item);
            }
        }

        public async Task Update(TaskItem item)
        {
            const string sql = @"
                UPDATE Tasks 
                SET Title = @Title, 
                    Description = @Description, 
                    Status = @Status
                WHERE Id = @Id";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(sql, item);
            }
        }

        public async Task Delete(Guid id)
        {
            const string sql = "DELETE FROM Tasks WHERE Id = @Id";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}