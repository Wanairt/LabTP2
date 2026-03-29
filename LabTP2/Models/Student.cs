using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LabTP2.Models
{
    public class Student
    {
        
        [DisplayName("ID студента")]
        public int Id { get; set; }

        
        [DisplayName("Имя")]
        public string FirstName { get; set; }

        
        [DisplayName("Фамилия")]
        public string LastName { get; set; }

        
        [DisplayName("Дата рождения")]
        [DataType(DataType.Date)]
        public string BirthDate { get; set; }

        
        [DisplayName("Средний балл")]
        public double GPA { get; set; }

        
        [DisplayName("Адрес проживания")]
        [DataType(DataType.MultilineText)]
        public string Address { get; set; }

        
        [DisplayName("Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
