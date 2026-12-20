using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities

{
    public class Menu
    {
        
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        public string Description { get; set; }
        public int EstimatedHours { get; set; }
        public int KitchenId { get; set; }
        public virtual Kitchen Kitchen { get; set; } 
        public ICollection<Specific_recipes> Specific_Recipes { get; set; }
        public int ServingsCount { get; set; }
    }
}
