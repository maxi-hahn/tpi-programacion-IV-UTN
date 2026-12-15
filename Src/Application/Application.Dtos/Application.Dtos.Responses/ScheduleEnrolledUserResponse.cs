namespace Application.Dtos.Responses
{
    public class ScheduleEnrolledUserResponse
    {
        public Guid InscriptionId { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Dni { get; set; }
        public DateTime ClassDate { get; set; }
        public DateTime InscriptionDate { get; set; }
    }
}
