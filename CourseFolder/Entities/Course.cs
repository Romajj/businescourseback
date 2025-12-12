using businessKyrsBack.Database.Entities;
using businessKyrsBack.UserFolder.Entities;
using businessKyrsBack.UserFolder.CourseFolder.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.CourseFolder.Entities;

public class Course : BaseEntity
{
    public double Price { get; set; }
    public string TitleKey { get; set; } = Guid.NewGuid().ToString();
    public string ShortDescriptionKey { get; set; } = Guid.NewGuid().ToString();
    public string PreviewVideoNameKey { get; set; } = Guid.NewGuid().ToString();
    public string PreviewImageNameKey { get; set; } = Guid.NewGuid().ToString();
    public string[] PreviewImagesNameKeys { get; set; } = [];
    public string? CategoryId { get; set; }
    public CourseCategory? Category { get; set; }
    public List<Module> Modules { get; set; } = [];
    public List<User> Users { get; set; }
    public int TotalMinutes { get; set; } = 0;
    public int StudentsCount { get; set; } = 0;
    public bool isDeleted { get; set; } = false;
    public List<CourseAdvantage> Advantages { get; set; } = [];
    public List<CourseFormat> Formats { get; set; } = [];
    public string Certificate { get; set; } = string.Empty;
    public List<CourseReview> Reviews { get; set; } = [];
    
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public double AverageRating { get; set; }
    
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int TotalRatings { get; set; }
}
