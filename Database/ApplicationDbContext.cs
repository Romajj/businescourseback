using businessKyrsBack.CourseFolder.Entities;
using businessKyrsBack.FeedbackFolder.Entities;
using businessKyrsBack.FileFolder.Entities;
using businessKyrsBack.Translation.Entity;
using businessKyrsBack.UserFolder.CourseFolder.Entities;
using businessKyrsBack.UserFolder.Entities;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.Database
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<QuestionFree> QuestionFrees { get; set; }
        public DbSet<QuestionTest> QuestionTests { get; set; }
        public DbSet<AnswerTest> AnswerTests { get; set; }
        public DbSet<CourseCategory> CourseCategories { get; set; }
        public DbSet<Translations> Translations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Questionary> Questionaries { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<UserCourse> UserCourses { get; set; }
        public DbSet<UserModule> UserModules { get; set; }
        public DbSet<Files> Files { get; set; }
        public DbSet<UserQuestionTest> UserQuestionTests { get; set; }
        public DbSet<UserQuestionTestAnswer> UserQuestionTestAnswers { get; set; }
        public DbSet<UserQuestionFree> UserQuestionFrees { get; set; }
        public DbSet<PlanStep> PlanSteps { get; set; }
        public DbSet<CourseAdvantage> CourseAdvantages { get; set; }
        public DbSet<CourseFormat> CourseFormats { get; set; }
        public DbSet<CourseReview> CourseReviews { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Seed();

            modelBuilder
                .Entity<CourseCategory>()
                .HasMany(c => c.Courses)
                .WithOne(c => c.Category)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder
                .Entity<UserModule>()
                .OwnsOne(p => p.WorkBook);
            modelBuilder
                .Entity<Course>()
                .HasMany(c => c.Reviews)
                .WithOne(r => r.Course)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder
                .Entity<User>()
                .HasMany<CourseReview>()
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
