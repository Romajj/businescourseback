using businessKyrsBack.Database.Entities;

namespace businessKyrsBack.CourseFolder.Entities
{
    public class CourseAdvantage : BaseEntity
    {
        public string TitleKey { get; set; } = Guid.NewGuid().ToString();
        public string TextKey { get; set; } = Guid.NewGuid().ToString();
        public string CourseId { get; set; }
        public Course Course { get; set; }
    }
}
