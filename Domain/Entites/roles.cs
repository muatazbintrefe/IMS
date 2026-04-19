using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entites
{
    public class roles
    {
        public int id {  get; set; }
        public string name { get; set; }
        public string posishons { get; set; }
    }
    public class roleTypes
    {
        public roles Admin = new roles { id = 1, name = "Admin", posishons = "Full Access" };
        public roles User = new roles { id = 2, name = "User", posishons = "Limited Access" };
    }
}
