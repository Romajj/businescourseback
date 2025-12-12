using businessKyrsBack.Database.Entities;

namespace businessKyrsBack.CourseFolder.Entities
{
    public class CourseFormat : BaseEntity
    {
        public string TitleKey { get; set; } = Guid.NewGuid().ToString();
        public string DescriptionKey { get; set; } = Guid.NewGuid().ToString();
        public string ImageKey { get; set; } = Guid.NewGuid().ToString();
        public string CourseId { get; set; }
        public Course Course { get; set; }
    }
}
