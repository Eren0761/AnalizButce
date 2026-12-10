using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Mail;
namespace AnalizButce.Models
{
    public class User : BaseEntity
    {
        public string? ProfileImagePath { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PendingEmail { get; set; }
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime BirthDate { get; set; }
        [NotMapped]
        public int Age
        {
            get
            {
                int age = DateTime.Now.Year - BirthDate.Year;
                if (DateTime.Now.DayOfYear < BirthDate.DayOfYear)
                {
                    age--;
                }
                return age;
            }
        }
        public string Gender { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public bool IsKvkkAccepted {  get; set; }
        public int SalaryCycleDay { get; set; } = 1;
        public bool IsSoundEnabled { get; set; } = true;
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<HelpRequest> HelpRequests { get; set; } = new List<HelpRequest>();
    }
}
