using System.ComponentModel.DataAnnotations;

namespace Samai.Controllers
{
    public class AttedanceJob
    {
        [Key]
        public string JobId { get; set; } 
        public DateTime? JobDate {  get; set; }    
        public string? HasJobExecuted { get; set; }
    }
}
