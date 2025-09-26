using CRUD_ADO.net.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CRUD_ADO.net.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        public readonly IConfiguration _cs;

        public EmployeeController(IConfiguration cs)
        {
            _cs = cs;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var cs = _cs.GetConnectionString("DbString");
            var employees = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "Select * from employee";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        employees.Add(new Employee()
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Age = reader.GetInt32(2),
                            Department = reader.GetString(3),
                            Salary = reader.GetInt32(4)
                        });
                    }
                }
            }

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var cs = _cs.GetConnectionString("DbString");
            Employee emp = null;
            using (SqlConnection conn = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("Select * From employee where Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        emp = new Employee()
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Age = reader.GetInt32(2),
                            Department = reader.GetString(3),
                            Salary = reader.GetInt32(4)

                        };
                    }

                }
            }

            if (emp == null)
            {
                return NotFound($"Employee with Id {id} not found");
            }
            return Ok(emp);
        }

        [HttpPost]
        public IActionResult Add(EmployeeDTO empDto)
        {
            var cs = _cs.GetConnectionString("DbString");
            using (var conn = new SqlConnection(cs))
            {
                var query = "Insert into employee (Name,Age,Department,Salary) values (@Name,@Age,@Department,@Salary)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", empDto.Name);
                    cmd.Parameters.AddWithValue("@Age", empDto.Age);
                    cmd.Parameters.AddWithValue("@Department", empDto.Department);
                    cmd.Parameters.AddWithValue("@Salary", empDto.Salary);
                    conn.Open();
                    int res = cmd.ExecuteNonQuery();
                    if (res <= 0)
                    {
                        return BadRequest("Could not add employee");
                    }
                }
            }

            return Ok("Product inserted successfully");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id,EmployeeDTO empDto)
        {
            var cs = _cs.GetConnectionString("DbString");
            using(var conn = new SqlConnection(cs))
            {
                var query = "update employee set Name=@Name,Age=@Age,Department=@Department,Salary=@Salary";
                using(var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", empDto.Name);
                    cmd.Parameters.AddWithValue("@Age", empDto.Age);
                    cmd.Parameters.AddWithValue("@Department", empDto.Department);
                    cmd.Parameters.AddWithValue("@Salary", empDto.Salary);
                    conn.Open();
                    int res = cmd.ExecuteNonQuery();
                    if (res <= 0)
                    {
                        return BadRequest("Cannot update employee");
                    }
                }
            }
            return Ok("Employee updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Update(int id)
        {
            var cs = _cs.GetConnectionString("DbString");
            using (var conn = new SqlConnection(cs))
            {
                var query = "delete from employee where Id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    int res = cmd.ExecuteNonQuery();
                    if (res <= 0)
                    {
                        return BadRequest("Cannot delete employee");
                    }
                }
            }
            return Ok("Employee deleted successfully");
        }
    }
}
