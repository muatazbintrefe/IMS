using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class orderDetails
    {
        public int id { get; set; }
        public int orderId { get; set; }
        public Orders order { get; set; }

       


    }

}
