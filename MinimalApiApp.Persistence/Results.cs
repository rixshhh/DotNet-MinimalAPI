using System.ComponentModel.DataAnnotations;

namespace MinimalApiApp.Persistence
{
    public sealed class Results
    {
        [Key] public int ResultID { get; set; }

        public required int StudentID { get; set; }

        public required int ExamID { get; set; }

        public required decimal MarksObtained { get; set; }

        public string? Grade { get; set; } // Nullable (optional)
    }
}