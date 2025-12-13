
namespace Catalog.Api.Products.GetProductByCategory
{
    public class GetProductByCategoryEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products/category/{category}", async (string category, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetProductByCategoryQuery(category);
                var result = await sender.Send(query, cancellationToken);
                return Results.Ok(result);
            })
                .WithName("GetProductsByCategory")
                .WithDescription("Gets products by category")
                .WithSummary("Gets products by category")
                .Produces<GetProductByCategoryResult>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError);
        }
    }
}
