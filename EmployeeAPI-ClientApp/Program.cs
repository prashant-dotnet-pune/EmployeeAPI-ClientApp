using EmployeeAPI_ClientApp;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeClientApp
{
    internal class Program
    {
        static HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            client.BaseAddress = new Uri("https://localhost:7018/api/employee/");

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n===== Employee Client Menu =====");
                Console.WriteLine("1. Get All Employees");
                Console.WriteLine("2. Get Employee by ID");
                Console.WriteLine("3. Add New Employee");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Update Employee Email");
                Console.WriteLine("6. Delete Employee");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": await GetAllEmployees(); break;
                    case "2": await GetEmployeeById(); break;
                    case "3": await AddEmployee(); break;
                    case "4": await UpdateEmployee(); break;
                    case "5": await UpdateEmployeeEmail(); break;
                    case "6": await DeleteEmployee(); break;
                    case "7": exit = true; break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static async Task GetAllEmployees()
        {
            var response = await client.GetAsync("");
            var data = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine("\nAll Employees:\n" + data);
        }

        static async Task GetEmployeeById()
        {
            Console.Write("Enter Employee ID: ");
            int id = int.Parse(Console.ReadLine());
            var response = await client.GetAsync($"{id}");
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }

        static async Task AddEmployee()
        {
            var emp = new Employee();
            Console.Write("Enter ID: "); emp.Id = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: "); emp.Name = Console.ReadLine();
            Console.Write("Enter Department: "); emp.Department = Console.ReadLine();
            Console.Write("Enter Mobile No: "); emp.MobileNo = Console.ReadLine();
            Console.Write("Enter Email: "); emp.Email = Console.ReadLine();

            var json = JsonConvert.SerializeObject(emp);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("", content);
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }

        static async Task UpdateEmployee()
        {
            Console.Write("Enter Employee ID: ");
            int id = int.Parse(Console.ReadLine());
            var emp = new Employee();
            emp.Id = id;
            Console.Write("Enter Name: "); emp.Name = Console.ReadLine();
            Console.Write("Enter Department: "); emp.Department = Console.ReadLine();
            Console.Write("Enter Mobile No: "); emp.MobileNo = Console.ReadLine();
            Console.Write("Enter Email: "); emp.Email = Console.ReadLine();

            var json = JsonConvert.SerializeObject(emp);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"{id}", content);
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }

        static async Task UpdateEmployeeEmail()
        {
            Console.Write("Enter Employee ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter New Email: ");
            string email = Console.ReadLine();

            var response = await client.PutAsync($"updateEmail/{id}?email={email}", null);
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }

        static async Task DeleteEmployee()
        {
            Console.Write("Enter Employee ID: ");
            int id = int.Parse(Console.ReadLine());
            var response = await client.DeleteAsync($"{id}");
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }
    }
}
