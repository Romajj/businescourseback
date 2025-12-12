using businessKyrsBack.Database.Entities;

namespace businessKyrsBack.FeedbackFolder.Entities
{
    public class Feedback : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
    }
}
