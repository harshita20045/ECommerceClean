🔁 Lifecycle Overview
APP STARTS
   ↓
Dependency Injection builds object graph
   ↓
User sends HTTP request
   ↓
API Controller receives it
   ↓
Application executes use case
   ↓
Domain enforces rules
   ↓
Infrastructure persists/fetches data
   ↓
Response travels back
🧱 2. PROJECT STRUCTURE (REALISTIC)
Solution
│
├── API
├── Application
├── Domain
├── Infrastructure
🚀 3. STEP 0 — APPLICATION STARTUP (VERY IMPORTANT)

This is where everything gets wired.

📍 Program.cs (API Layer)
var builder = WebApplication.CreateBuilder(args);

// Register Application
builder.Services.AddScoped<IProductService, ProductService>();

// Register Infrastructure
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();
app.MapControllers();
app.Run();
🔑 What happens here?

✔ Dependency Injection container is built
✔ Interface → Implementation mapping is stored
✔ No objects created yet (lazy creation)

🔄 4. REAL REQUEST FLOW (DETAILED)

Let’s simulate:

👉 User sends:

POST /products
🟦 STEP 1: API LAYER (ENTRY POINT)
[HttpPost]
public async Task<IActionResult> Create(ProductDto dto)
{
    await _service.Create(dto);
    return Ok();
}
🔍 Internals:
ASP.NET receives HTTP request
Model binding converts JSON → ProductDto
Controller method is called
⚙️ STEP 2: DI CREATES OBJECT GRAPH

When controller is created:

Controller needs → IProductService

DI does:

IProductService → ProductService

Then:

ProductService needs → IProductRepository

DI does:

IProductRepository → ProductRepository

👉 Final object graph:

ProductController
   → ProductService
       → ProductRepository
🟩 STEP 3: APPLICATION LAYER (USE CASE EXECUTION)
public async Task Create(ProductDto dto)
{
    var product = new Product(dto.Name, dto.Price);

    await _repo.Add(product);
}
🔍 What’s happening:

✔ Converts DTO → Domain Entity
✔ Calls Domain logic
✔ Delegates persistence

🟨 STEP 4: DOMAIN LAYER (BUSINESS RULES FIRE)
public Product(string name, decimal price)
{
    if (price <= 0)
        throw new Exception("Invalid price");
}
🔍 What’s happening:

✔ Business validation runs
✔ Invalid data is rejected HERE (not API, not DB)

🟥 STEP 5: INFRASTRUCTURE LAYER (DB OPERATION)
public async Task Add(Product product)
{
    await _context.Products.AddAsync(product);
    await _context.SaveChangesAsync();
}
🔍 What’s happening:

✔ Entity Framework tracks entity
✔ SQL INSERT executed
✔ Data saved

🟪 STEP 6: DATABASE
INSERT INTO Products (Name, Price)
VALUES ('Laptop', 50000)
🔁 5. RESPONSE FLOW (BACK UP)

Now everything returns upward:

Database → Infrastructure → Application → API → Client

Controller returns:

200 OK
