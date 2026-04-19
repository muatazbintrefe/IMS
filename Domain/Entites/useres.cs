using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using System.Text;

namespace Domain.Entites
{
    public class useres
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public int roleId { get; set; }
        [ForeignKey("roleId")]
        public roles role { get; set; }
    }
    public class datusers
    {
        public useres Admin = new useres { id = 1, name = "muataz", email = "", password = "admin123", role = new roles { id = 1, name = "Admin", posishons = "Full Access" } };
        public useres User = new useres {id =200, name = "ahmed", email = "", password = "user123", role = new roles { id = 2, name = "User", posishons = "Limited Access" } };
    }
}
