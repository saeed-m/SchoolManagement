namespace SchoolManagement.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }


        private Course() { }

        public Course(Guid id,string title,string description)
        {
            Id = id == Guid.Empty ?Guid.NewGuid() :id;
            title=title ?? throw new ArgumentNullException(nameof(title));
            Description = description ?? throw new ArgumentNullException(nameof(description));
        }
    }

}
