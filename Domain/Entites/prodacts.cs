using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites
{
    public class prodacts
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int salePrice { get; set; }
        public int bayPrice { get; set; }

        public int stock { get; set; }
        // foreign key
        public int CategoryId { get; set; }
       

        // navigation property
        public categories Category { get; set; }

    }
    public class dataproducts{
        public categories Electronics = new categories
        {
            Id = 1,
            Categoryname = "Electronics",
            prodacts = new List<prodacts>
            {
                new prodacts { Id = 101, Name = "AirFrier",bayPrice=99, salePrice = 1000, stock = 100, CategoryId = 1 },
                new prodacts { Id = 102, Name = "TV", bayPrice=91,      salePrice = 5000, stock = 50,  CategoryId = 1 },
                new prodacts { Id = 103, Name = "PC",      bayPrice=20 ,salePrice = 8000, stock = 30,  CategoryId = 1 }
            }
        };
        public categories Food = new categories
        {
            Id = 2,
            Categoryname = "Food",
            prodacts = new List<prodacts>
        {
            new prodacts { Id = 201, Name = "Bread", bayPrice=9,salePrice = 5, stock = 200, CategoryId = 2 },
            new prodacts { Id = 202, Name = "Milk",  bayPrice=5,salePrice = 3, stock = 150, CategoryId = 2 },
            new prodacts { Id = 203, Name = "Eggs",  bayPrice=12,salePrice = 10, stock = 100, CategoryId = 2 }


        }
        };
    }
}
