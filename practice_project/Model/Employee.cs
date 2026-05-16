using System.ComponentModel.DataAnnotations;

namespace practice_project.Model
{
    public class Employee
    {
        [Key]
        public int id { get; set; }
        public string  Name { get; set; }
        public string  address { get; set; }
        public int  sallary { get; set; }
    }
}
