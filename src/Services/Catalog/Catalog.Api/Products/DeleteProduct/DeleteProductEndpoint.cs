
namespace Catalog.Api.Products.DeleteProduct
{
    public class DeleteProductEndpoint : ICarterModule
    {
        public record DeleteProductResponse(bool Success);
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/products/{id:guid}",
                async (Guid id, ISender sender, CancellationToken cancellationToken) =>
                {
                    var command = new DeleteProductCommand(id);
                    var result = await sender.Send(command, cancellationToken);
                    var response = result.Adapt<DeleteProductResponse>();
                    return Results.Ok(response);
                })
                .WithName("DeleteProduct")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status404NotFound)
                .WithSummary("Deletes an existing product")
                .WithDescription("Deletes an existing product by its ID.");
        }
    }
}
