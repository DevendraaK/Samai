using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Samai.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Samai.Models
{
    [Table("SystemConfigurations")]
    public class SystemConfigurations
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ConfigurationId { get; set; }

        [Required]
        [StringLength(100)]
        public string ConfigKey { get; set; }

        [Required]
        public string ConfigValue { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Gets configuration items as SelectListItem list for dropdowns
        /// </summary>
        public static async Task<List<SelectListItem>> GetConfigItemsAsync(
            ApplicationDbContext context,
            string configKey)
        {
            var configValue = await context.SystemConfigurations
                .Where(x => x.ConfigKey == configKey && x.IsActive)
                .Select(x => x.ConfigValue)
                .FirstOrDefaultAsync();

            return configValue?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => new SelectListItem
                {
                    Text = x.Trim(),
                    Value = x.Trim()
                })
                .ToList() ?? new List<SelectListItem>();
        }

        /// <summary>
        /// Gets raw configuration value as string
        /// </summary>
        public static async Task<string?> GetConfigValueAsync(
            ApplicationDbContext context,
            string configKey)
        {
            return await context.SystemConfigurations
                .Where(x => x.ConfigKey == configKey && x.IsActive)
                .Select(x => x.ConfigValue)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets multiple configurations at once
        /// </summary>
        public static async Task<Dictionary<string, List<SelectListItem>>> GetMultipleConfigItemsAsync(
            ApplicationDbContext context,
            params string[] configKeys)
        {
            var configs = await context.SystemConfigurations
                .Where(x => configKeys.Contains(x.ConfigKey) && x.IsActive)
                .ToDictionaryAsync(x => x.ConfigKey, x => x.ConfigValue);

            var result = new Dictionary<string, List<SelectListItem>>();

            foreach (var key in configKeys)
            {
                result[key] = configs.TryGetValue(key, out var value)
                    ? value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(x => new SelectListItem { Text = x.Trim(), Value = x.Trim() })
                          .ToList()
                    : new List<SelectListItem>();
            }

            return result;
        }
    }
}