using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace case_one.Data
{
    public class users
    {

        public users() { }
        
            [Key]
            public int Id { get; set; }
            public string Name { get; set; }
            public string Password { get; set; }
            public string Email { get; set; }
            public string Role { get; set; }
        
        public ICollection<tasks>? Tasks { get; set; }
    }
}
