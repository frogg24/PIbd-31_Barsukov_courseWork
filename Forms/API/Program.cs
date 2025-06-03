using BusinessLogic;
using Contracts.BusinesLogicContracts;
using Contracts.StorageContracts;
using Database.Implements;
using Microsoft.OpenApi.Models;
using PdfSharp.Fonts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTransient<IBuildingStorage, BuildingStorage>();
builder.Services.AddTransient<IDepartmentStorage, DepartmentStorage>();
builder.Services.AddTransient<IGroupStorage, GroupStorage>();
builder.Services.AddTransient<IHistoryStorage, HistoryStorage>();
builder.Services.AddTransient<ILessonStorage, LessonStorage>();
builder.Services.AddTransient<IRoomStorage, RoomStorage>();
builder.Services.AddTransient<ISubjectStorage, SubjectStorage>();
builder.Services.AddTransient<ITechnicStorage, TechnicStorage>();

builder.Services.AddTransient<ILessonGroupStorage, LessonGroupStorage>();
builder.Services.AddTransient<IRoomTechnicStorage, RoomTechnicStorage>();

builder.Services.AddTransient<IBuildingLogic, BuildingLogic>();
builder.Services.AddTransient<IDepartmentLogic, DepartmentLogic>();
builder.Services.AddTransient<IGroupLogic, GroupLogic>();
builder.Services.AddTransient<IHistoryLogic, HistoryLogic>();
builder.Services.AddTransient<ILessonLogic, LessonLogic>();
builder.Services.AddTransient<IRoomLogic, RoomLogic>();
builder.Services.AddTransient<ISubjectLogic, SubjectLogic>();
builder.Services.AddTransient<ITechnicLogic, TechnicLogic>();
builder.Services.AddTransient<IReportLogic, ReportLogic>();

builder.Services.AddTransient<ILessonGroupLogic, LessonGroupLogic>();
builder.Services.AddTransient<IRoomTechnicLogic, RoomTechnicLogic>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
GlobalFontSettings.UseWindowsFontsUnderWindows = true;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API",
        Version = "v1"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
