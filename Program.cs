using Microsoft.EntityFrameworkCore;
using stripeproject;
using stripeproject.Context;


//Initializes the app builder — this is where you configure services like controllers, DB, Stripe, etc.
var builder = WebApplication.CreateBuilder(args);



// added controllers
builder.Services.AddControllers();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



//CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Angular dev server
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// this line is standard which we have to write for conneting the backend to dtabase 
// this is an example of dependeny injection
builder.Services.AddDbContext<PaymentContext>(options
    => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//Loads your Stripe secret key from config
var stripeSecretKey = builder.Configuration.GetSection("Stripe:SecretKey").Value;
Stripe.StripeConfiguration.ApiKey = stripeSecretKey;




var app = builder.Build();




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// important line 
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
