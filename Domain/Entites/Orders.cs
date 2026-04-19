using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class Orders
    {
        public int Id { get; set; }
        public string Nameofuser { get; set; }
        public DateTime orderOfDate { get; set; }
        public int totalPrice { get; set; } = 0;
        public int price { get; set; }
        public string orderStatus { get; set; } 
        public int? userId { get; set; }
        [ForeignKey ("userId")]
        public useres? useres { get; set; } 
        }
    public class dataorders
    {
        public Orders order1 = new Orders { Id = 1, Nameofuser = "muataz", orderOfDate = DateTime.Now, totalPrice = 1000, price = 1000, userId = 1 };
        public Orders order2 = new Orders { Id = 2, Nameofuser = "ahmed", orderOfDate = DateTime.Now, totalPrice = 5000, price = 5000, userId = 200 };
    }
}
