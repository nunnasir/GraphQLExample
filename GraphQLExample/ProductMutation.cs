using GraphQLExample.Models;

namespace GraphQLExample;

public class ProductMutation
{
    // Add New Product
    public async Task<Product> AddProductAsync(
        AddProdctInput input,
        [Service] AppDbContext dbContext)
    {
        var product = new Product
        {
            Name = input.Name,
            Description = input.Description,
            Price = input.Price,
            CategoryId = input.CategoryId
        };
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
        return product;
    }

    // Update New Product
    public async Task<Product> UpdateProductAsync(
        UpdateProdctInput input,
        [Service] AppDbContext dbContext)
    {
        var product = await dbContext.Products.FindAsync(input.Id);
        if(product == null)
        {
            throw new GraphQLException();
        }

        product.Name = input.Name ?? product.Name;
        product.Description = input.Description ?? product.Description;
        product.Price = input.Price ?? product.Price;
        product.CategoryId = input.CategoryId ?? product.CategoryId;

        await dbContext.SaveChangesAsync();
        return product;
    } 

    // Delete 
    public async Task<bool> DeleteProductAsync(
        int id,
        [Service] AppDbContext dbContext)
    {
        var product = await dbContext.Products.FindAsync(id);
        if (product == null)
        {
            throw new GraphQLException();
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync();

        return true;
    }
}

public record AddProdctInput(string Name, string Description, decimal Price, int CategoryId);

public record UpdateProdctInput(
    int Id, 
    string? Name, 
    string? Description, 
    decimal? Price, 
    int? CategoryId
);

