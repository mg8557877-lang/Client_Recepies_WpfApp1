using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities

{
    public class Specific_recipes
    {

        public int Id { get; set; }
        public int MenuId { get; set; }
        public virtual Menu ParentMenu { get; set; }
        public string Name { get; set; }
    }
}
