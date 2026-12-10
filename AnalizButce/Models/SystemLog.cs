using System;
using System.ComponentModel.DataAnnotations;
namespace AnalizButce.Models
{
    public class SystemLog
    {
        [Key]
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public string Action {  get; set; }
        public string Details { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
