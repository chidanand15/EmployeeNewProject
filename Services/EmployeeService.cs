using EmployeeNewProject.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;



namespace EmployeeNewProject.Services
{
    public class EmployeeService
    {
        private readonly IMongoCollection<Employee> _collection;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(IConfiguration config, ILogger<EmployeeService> logger)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var db = client.GetDatabase(config["MongoDB:Database"]);
            _collection = db.GetCollection<Employee>(config["MongoDB:Collection"]);
            _logger = logger;
        }

        public List<Employee> GetAll() => _collection.Find(emp => true).ToList();

        public Employee GetById(string id) => _collection.Find(emp => emp.Id == id).FirstOrDefault();

        public Employee Create(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.Name))
            {
                _logger.LogWarning("Attempted to create employee with empty name");
                return null;
            }

            if (!new EmailAddressAttribute().IsValid(employee.Email))
            {
                _logger.LogWarning($"Invalid email: {employee.Email}");
                return null;
            }

            var exists = _collection.Find(e => e.Email == employee.Email).FirstOrDefault();
            if (exists != null)
            {
                _logger.LogWarning($"Duplicate email: {employee.Email}");
                return null;
            }

            _collection.InsertOne(employee);
            _logger.LogInformation($"Employee created: {employee.Name} ({employee.Email})");
            return employee;
        }

        public bool Update(string id, Employee employee)
        {
            var exists = _collection.Find(e => e.Id == id).FirstOrDefault();
            if (exists == null) return false;

            var emailExists = _collection.Find(e => e.Email == employee.Email && e.Id != id).FirstOrDefault();
            if (emailExists != null) return false;

            _collection.ReplaceOne(e => e.Id == id, employee);
            _logger.LogInformation($"Employee updated: {employee.Name} ({employee.Email})");
            return true;
        }

        public bool Delete(string id)
        {
            var result = _collection.DeleteOne(e => e.Id == id);
            _logger.LogInformation($"Employee deleted: {id}");
            return result.DeletedCount > 0;
        }
    }
}
