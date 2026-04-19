using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class transactions
    {
        public int id { get; set; }
        public int orderId { get; set; }
        [ForeignKey("orderId")]
        public Orders Orders { get; set; }
        public decimal amountOfDilivery { get; set; }

    }
}

