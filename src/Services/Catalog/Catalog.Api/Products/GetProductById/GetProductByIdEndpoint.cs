
namespace Catalog.Api.Products.GetProductById
{
    public record GetProductByIdResponse(Product Product);
    public class GetProductByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products/{id:guid}",
                async (Guid id, ISender sender) =>
                {
                    var query = new GetProductByIdQuery(id);

                    var result = await sender.Send(query);

                    var resposne = result.Adapt<GetProductByIdResponse>();

                    return Results.Ok(resposne);
                })
                .WithName("GetProductById")
                .Produces<GetProductByIdResult>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status404NotFound)
                .WithSummary("Gets a product by its ID")
                .WithDescription("Gets a product by its ID.");
        }
    }
}
