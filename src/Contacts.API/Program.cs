using Contacts.Application.Abstractions;
using Contacts.Application.UseCases.CreateContact;
using Contacts.Application.UseCases.DeactivateContact;
using Contacts.Application.UseCases.DeleteContact;
using Contacts.Application.UseCases.GetContactById;
using Contacts.Application.UseCases.GetContacts;
using Contacts.Application.UseCases.UpdateContact;
using Contacts.Domain.Interfaces;
using Contacts.Infrastructure.Data;
using Contacts.Infrastructure.Repositories;
using Contacts.API.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped<IContactRepository, ContactRepository>();

builder.Services.AddScoped<IUseCase<CreateContactInput, CreateContactOutput>, CreateContactUseCase>();
builder.Services.AddScoped<IUseCase<UpdateContactInput, Unit>, UpdateContactUseCase>();
builder.Services.AddScoped<IUseCase<DeleteContactInput, Unit>, DeleteContactUseCase>();
builder.Services.AddScoped<IUseCase<DeactivateContactInput, Unit>, DeactivateContactUseCase>();
builder.Services.AddScoped<IUseCase<Unit, IEnumerable<GetContactsOutput>>, GetContactsUseCase>();
builder.Services.AddScoped<IUseCase<GetContactByIdInput, GetContactByIdOutput>, GetContactByIdUseCase>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml");
    foreach (var xml in xmlFiles)
        options.IncludeXmlComments(xml);
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();