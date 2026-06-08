using Routing_Minimal_API.Endpoints.Products;
using Routing_Minimal_API.Endpoints.Users;

//Here is a clean, modern NET 9 Minimal API project that demonstrates:

//✅ Route groups
//✅ Nested route groups (v1, v2, admin, etc.)
//✅ Organizing endpoints into separate folders
//✅ Keeping endpoints modular (each folder has its own route file)
//✅ No controllers / no MVC — pure Minimal API

var builder = WebApplication.CreateBuilder(args);

// Add Swagger/OpenAPI services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger middleware
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    // Set Swagger UI at /swagger
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
    options.RoutePrefix = "swagger"; // ensures /swagger is the UI path
});

// BASE GROUP
var api = app.MapGroup("/api");

// ---------------------- PRODUCTS ----------------------
ProductsV1Endpoints.Map(api);
ProductsV2Endpoints.Map(api);

// ---------------------- USERS --------------------------
UsersEndpoints.Map(api);

app.Run();

//🚀 RESULTING ROUTES

//GET	/api/v1/products	V1 products
//GET	/api/v1/products/5	V1 details
//GET	/api/v2/products	V2 product list
//POST	/api/v2/products	Create product
//GET	/api/users	User list
//GET	/api/users/3	User details

//🎉 You now have:

//Clean project structure

//Fully modular route group organization

//Versioned endpoints

//Folder-based separation

//Pure Minimal API (no MVC, no controllers)
