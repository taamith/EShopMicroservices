
namespace Catalog.Api.Products.GetProducts
{
    public record GetProductsRequest();
    public class GetProductsEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products",
                async (ISender sender) =>
                {
                    var query = new GetProductsQuery();
                    var result = await sender.Send(query);
                    return Results.Ok(result);
                })
                .WithName("GetProducts")
                .Produces<GetProductsResult>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .WithSummary("Gets the list of products")
                .WithDescription("Gets the list of products.");
        }
    }
}
