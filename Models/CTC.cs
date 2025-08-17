using System.ComponentModel.DataAnnotations.Schema;
namespace Samai.Models
{
    public class CTC
    {
        public string CTCID { get; set; }
        public string EmployeeId {  get; set; } 
        public decimal YealyCtc {  get; set; }   
        public decimal MonthlyCTC { get; set; }
        public decimal HikePercentage { get; set; }

        public decimal InhandSalary { get; set; }//should be 75% of monhtlyctc

        public string UpdateBy { get; set; }
        public string UpdatedOn {  get; set; }  
        public DateOnly EffectiveDate { get; set; }

        public decimal PrevSalary { get; set; }
        public string HasUpdated { get; set; }

    }
}
