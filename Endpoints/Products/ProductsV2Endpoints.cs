namespace Routing_Minimal_API.Endpoints.Products
{
    public static class ProductsV2Endpoints
    {
        public static void Map(RouteGroupBuilder api)
        {
            var group = api.MapGroup("/v2/products");

            group.MapGet("/", () =>
            {
                return new { Version = "v2", Items = new[] { "Orange", "Pineapple" } };
            });

            group.MapPost("/", (string name) =>
            {
                return new { Message = "Created in v2", Product = name };
            });
        }
    }
}
