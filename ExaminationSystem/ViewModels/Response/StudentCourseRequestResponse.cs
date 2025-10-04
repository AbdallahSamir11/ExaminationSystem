using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Entities;

namespace ExaminationSystem.ViewModels.Response
{
    public class StudentCourseRequestResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }
    }
}
