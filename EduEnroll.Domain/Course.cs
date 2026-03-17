namespace EduEnroll.Domain
{
    public class Course
    {
        public int Id { get; set; }
        public int EnrolledCount { get; set; }

        public string Title { get; set; }

        public int MaxCapacity { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }

    }
}