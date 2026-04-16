using System.Collections.Generic;
using EmployeeTracker.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;

namespace EmployeeTracker.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public List<Employee> EmployeeList  = new List<Employee>();

        string connectionString = "server=localhost;port=1108;database=CompanyDB;user=root;password=";

        public void OnGet()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM employees";

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeList.Add(new Employee
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Position = reader.GetString(2),
                                Email = reader.GetString(3)
                            });
                        }
                    }
                }
            }
        }
        public IActionResult OnPostDelete(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM employees WHERE" + " employee_id=@id";

                using(MySqlCommand command = new MySqlCommand( sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();  
                }
            }
                return RedirectToPage("Index");
        }
    }
}