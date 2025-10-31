namespace GraphQLExample.Models;

public class Category
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

