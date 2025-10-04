using AutoMapper;
using ExaminationSystem.Dtos.StudentDtos;
using ExaminationSystem.Dtos.UserDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Helper;
using ExaminationSystem.Repository.Interfaces;
using ExaminationSystem.Services;
using ExaminationSystem.ViewModels.Response;
using ExaminationSystem.ViewModels.UserViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AccountService _accountService;
        private readonly IMapper _mapper;

        public AccountController(AccountService accountService , IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }


        [HttpPost("RegisterInstructor")]
        public async Task<ResponseViewModel<RegistrationResponseViewModel>> RegisterInstructor(RegistrationViewModel InsViewModel)
        {
            var registratioDto = _mapper.Map<RegistrationDto>(InsViewModel);

            var rregistrationResponseDto = await  _accountService.RegisterInstructor(registratioDto);

            var registratioViewModel = _mapper.Map<RegistrationResponseViewModel>(rregistrationResponseDto.Data);

            return new SuccessResponseViewModel<RegistrationResponseViewModel>
             (
                        registratioViewModel,
                        "Instructor has been registered successfully"
             );


        }

        [HttpPost("RegisterStudent")]
        public async Task<ResponseViewModel<RegistrationResponseViewModel>> RegisterStudent(RegistrationViewModel studentViewModel)
        {
            var registratioDto = _mapper.Map<RegistrationDto>(studentViewModel);

            var rregistrationResponseDto = await _accountService.RegisterStudent(registratioDto);

            var registratioViewModel = _mapper.Map<RegistrationResponseViewModel>(rregistrationResponseDto.Data);

            return new SuccessResponseViewModel<RegistrationResponseViewModel>
             (
                        registratioViewModel,
                        "Student has been registered successfully"
             );

        }

        [HttpPost("Login")]
        public async Task<ResponseViewModel<LoginResponseViewModel>> Login(LoginViewModel loginVm)
        {
            var loginDto = _mapper.Map<LoginDto>(loginVm);

            var loginResponseDto = await _accountService.Login(loginDto);

            if (!loginResponseDto.IsSuccess)
                return new FailureResponseViewModel<LoginResponseViewModel>(
                    loginResponseDto.Errorcode,
                    loginResponseDto.Message
                );

            var loginResponseViewModel = _mapper.Map<LoginResponseViewModel>(loginResponseDto.Data);

            return new SuccessResponseViewModel<LoginResponseViewModel>(loginResponseViewModel, "Login successful");

        }
    }
}
