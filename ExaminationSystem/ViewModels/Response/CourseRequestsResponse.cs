using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.Response
{
    public class CourseRequestsResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public DateTime RequestedAt { get; set; } 

    }
}
