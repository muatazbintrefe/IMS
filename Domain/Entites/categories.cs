namespace Domain.Entites
{
    public class categories
    {
        public int Id { get; set; }
        public string Categoryname { get; set; }
        public string Categorydescription { get; set; }
        public int sort { get; set; }
        // one category has MANY products

        public List<prodacts> prodacts { get; set; } = new List<prodacts>();

    }

    public abstract class datacategories
    {
        public categories Electronics = new categories { Id = 1, Categoryname = "Electronics" };
        public categories Food = new categories { Id = 2, Categoryname = "Food" };
    }

}
