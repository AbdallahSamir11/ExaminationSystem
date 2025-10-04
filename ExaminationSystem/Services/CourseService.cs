using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Services
{
    public class CourseService
    {
        private readonly IGenericRepository<Course>  _courseRepository;
        private readonly IGenericRepository<Instructor> _instrctorrepo;

        public CourseService(IGenericRepository<Course> courseRepository , IGenericRepository<Instructor> instrctorrepo)
        {
            _courseRepository = courseRepository;
            _instrctorrepo = instrctorrepo;
        }

       

        public async Task<Course?> GetById(int InstructorId, int CourseId)
        {
            var course = await _courseRepository.GetById(CourseId);

            if (course == null || course.InstructorId != InstructorId)
                return null;

            return course;
        }


        public bool IsCourseExists(int courseID)
        {
            var res = _courseRepository.GetAll().Any(c => c.Id == courseID);
            return res;
        }

        public IEnumerable<Course> GetAll()
        {
            var Courses =  _courseRepository.GetAll();
            return Courses.ToList();
        }


    }
}
