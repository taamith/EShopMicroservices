
namespace Catalog.Api.Products.UdpateProduct
{
    public class UpdateProductEndpoint : ICarterModule
    {
        public record UpdateProductRequest(
            Guid Id,
            string Name,
            List<string> Category,
            string Description,
            decimal Price,
            string ImageFile
            );
        public record UpdateProductResponse(bool IsSuccess);

        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/products",
                async (UpdateProductRequest request, ISender sender, CancellationToken cancellationToken) =>
                    {
                    var command = request.Adapt<UpdateProductCommand>();

                    var result = await sender.Send(command, cancellationToken);

                    var response = result.Adapt<UpdateProductResponse>();

                    return Results.Ok(response);
                })
                .WithName("UpdateProduct")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status404NotFound)
                .WithSummary("Updates an existing product")
                .WithDescription("Updates an existing product by its ID.");
        }
    }
}
