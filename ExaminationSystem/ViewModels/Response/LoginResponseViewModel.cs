namespace ExaminationSystem.ViewModels.Response
{
    public class LoginResponseViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Role { get; set; }

        public string Token { get; set; } = null!;
    }
}
