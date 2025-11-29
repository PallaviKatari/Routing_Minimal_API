namespace Routing_Minimal_API.Endpoints.Products
{
    public static class ProductsV1Endpoints
    {
        public static void Map(RouteGroupBuilder api)
        {
            var group = api.MapGroup("/v1/products");

            group.MapGet("/", () =>
            {
                return new { Version = "v1", Items = new[] { "Apple", "Banana" } };
            });

            group.MapGet("/{id:int}", (int id) =>
            {
                return new { Version = "v1", ProductId = id };
            });
        }
    }
}
