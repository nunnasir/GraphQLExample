using GraphQLExample.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLExample;

public class Query
{
    public string SayHello(string name = "World")
        => $"Hello, {name}";

    public Book GetBook()
        => new Book("C# in Advanced", new Author("Mark J Prcie"));

    public IQueryable<Product> GetProducts([Service] AppDbContext dbContext)
    {
        return dbContext.Products.Include(x => x.Category);
    }
}


public record Book (string Title, Author Author);
public record Author (string Name);
