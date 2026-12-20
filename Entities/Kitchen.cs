
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Kitchen
    {
      
        public int Id { get; set; } 
        public string Name { get; set; }
        
        public ICollection<Menu> Menus { get; set; }
        
    }
}
    