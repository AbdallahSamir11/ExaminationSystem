using ExaminationSystem.data;
using ExaminationSystem.Dtos.ChoiceDtos;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Dtos.ExamDtos;
using ExaminationSystem.Dtos.InstructorDtos;
using ExaminationSystem.Dtos.QuestionDtos;
using ExaminationSystem.Dtos.StudentDtos;
using ExaminationSystem.Helper;
using ExaminationSystem.Repository.Implementations;
using ExaminationSystem.Repository.Interfaces;
using ExaminationSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"))
) ;

builder.Services.AddAuthentication(opt => opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

//builder.Services.AddAuthorization(options =>
//options.AddPolicy("All",policy => policy.RequireRole("Student","Instructor"))
//) ;

builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository <>)) ;
builder.Services.AddScoped<IExamRepository, ExamRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentCourseRepository, StudentCourseRepository>();
builder.Services.AddScoped<IStudentCourseRequestRepository, StudentCourseRequestRepository>();
builder.Services.AddScoped<IExamQuestionRepository, ExamQuestionRepository>();
builder.Services.AddScoped<IChoiceRepository, ChoiceRepository>();
builder.Services.AddScoped<IStudentExamRepository, StudentExamRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();






builder.Services.AddScoped<InstructorService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<GlobalErrorHandlerMiddleware>();
builder.Services.AddScoped<GenerateToken>();



builder.Services.AddAutoMapper(typeof(CourseProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ChoiceProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ExamProfile).Assembly);
builder.Services.AddAutoMapper(typeof(QuestionProfile).Assembly);
builder.Services.AddAutoMapper(typeof(InstructorProfile).Assembly);
builder.Services.AddAutoMapper(typeof(StudentProfile).Assembly);


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseMiddleware<GlobalErrorHandlerMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
