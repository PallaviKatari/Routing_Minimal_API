namespace Routing_Minimal_API.Endpoints.Users
{
    public static class UsersEndpoints
    {
        public static void Map(RouteGroupBuilder api)
        {
            var group = api.MapGroup("/users");

            group.MapGet("/", () =>
            {
                return new[] { "John", "Mary" };
            });

            group.MapGet("/{id:int}", (int id) =>
            {
                return new { UserId = id, Name = "User " + id };
            });
        }
    }
}
