using businessKyrsBack.Database.Entities;
using businessKyrsBack.Translation.Entity;

namespace businessKyrsBack.FileFolder.Entities
{
    public class Files : BaseEntity
    {
        public string FileName { get; set; }
        public LanguageEnum Language { get; set; }
    }
}
