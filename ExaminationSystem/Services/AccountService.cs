using AutoMapper;
using ExaminationSystem.Dtos.UserDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Helper;
using ExaminationSystem.Repository.Interfaces;
using ExaminationSystem.ViewModels.Response;
using ExaminationSystem.ViewModels.UserViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Services
{
    public class AccountService
    {
        private readonly IGenericRepository<Instructor> _instructorrepo;
        private readonly IGenericRepository<Student> _studentrepo;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly GenerateToken _generateToken;

        public AccountService(
            IUserRepository userRepository,
            IGenericRepository<Instructor> instructorrepo,
            IGenericRepository<Student> studentrepo,
            IMapper mapper,
            GenerateToken generateToken)
        {
            _instructorrepo = instructorrepo;
            _studentrepo = studentrepo;
            _mapper = mapper;
            _userRepository = userRepository;
            _generateToken = generateToken;
        }


        public async Task<ResponseViewModel<RegistrationResponseDto>> RegisterInstructor(RegistrationDto dto)
        {
            var passwordHasher = new PasswordHasher<Instructor>();

            var Instructor = new Instructor
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.UserName,
                Role = Role.Instructor,
            };

            Instructor.Password = passwordHasher.HashPassword(Instructor, dto.Password);

            await _instructorrepo.Add(Instructor);

            var registratioResponseDto = _mapper.Map<RegistrationResponseDto>(Instructor);

            return new SuccessResponseViewModel<RegistrationResponseDto>
             (
                        registratioResponseDto,
                        "Instructor has been registered successfully"
             );

        }

        public async Task<ResponseViewModel<RegistrationResponseDto>> RegisterStudent(RegistrationDto dto)
        {
            var passwordHasher = new PasswordHasher<Student>();

            var student = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.UserName,
                Role = Role.Student,
            };

            student.Password = passwordHasher.HashPassword(student, dto.Password);

            await _studentrepo.Add(student);

            var registratioResponseDto = _mapper.Map<RegistrationResponseDto>(student);

            return new SuccessResponseViewModel<RegistrationResponseDto>
             (
                        registratioResponseDto,
                        "Student has been registered successfully"
             );

        }


        public async Task<ResponseViewModel<LoginResponseDto>> Login(LoginDto logindto)
        {
            var user = await _userRepository.GetUserByEmail(logindto.Email);

            if (user == null)
            {
                return new FailureResponseViewModel<LoginResponseDto>(
                     ErrorCode.InvalidCredentials,
                     "Invalid email or password"
                      );
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(user, user.Password, logindto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return new FailureResponseViewModel<LoginResponseDto>(
                    ErrorCode.InvalidCredentials,
                    "Invalid email or password"
                );
            }

            var token = _generateToken.Generate(user.Id.ToString(), user.FullName, user.Role.ToString());

            var response = new LoginResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString(),
                Token = token
            };

            return new SuccessResponseViewModel<LoginResponseDto>(response, "Login successful");

        }


    }
}
