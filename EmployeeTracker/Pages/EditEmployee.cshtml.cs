using EmployeeTracker.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EmployeeTracker.Pages
{
    public class EditEmployeeModel : PageModel
    {
        [BindProperty]
        public Employee Emp { get; set; } = new Employee();

        private string connectionString = "server=localhost;port=1108;database=CompanyDB;user=root;password=";

        public void OnGet(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM employees WHERE employee_id = @id";

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Emp.Id = reader.GetInt32("employee_id");
                            Emp.Name = reader.GetString("full_name");
                            Emp.Position = reader.GetString("position");
                            Emp.Email = reader.GetString("email");
                        }
                    }
                }
            }
        }

        public IActionResult OnPost()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string sql = @"UPDATE employees 
                               SET full_name = @name, 
                                   position = @position, 
                                   email = @email 
                               WHERE employee_id = @id";

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@name", Emp.Name);
                    command.Parameters.AddWithValue("@position", Emp.Position);
                    command.Parameters.AddWithValue("@email", Emp.Email);
                    command.Parameters.AddWithValue("@id", Emp.Id);

                    command.ExecuteNonQuery();
                }
            }

            return RedirectToPage("Index");
        }
    }
}