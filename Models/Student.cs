using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CRUD2nd.Models
{
    public class Student
    {
        [Key]
        public int Stud_ID { get; set; }
        [Required]
        public string Stude_name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public int Dept_id { get; set; }
        public int Course_id { get; set; }


    }
}