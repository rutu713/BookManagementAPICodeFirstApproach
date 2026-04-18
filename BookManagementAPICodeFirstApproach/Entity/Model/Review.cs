namespace BookManagementAPICodeFirstApproach.Entity.Model
{
    public class Review : BaseEntity
    {
        public string Comment { get; set; }

        public string Rating { get; set; }

        public int BookId { get; set; }
    }
}
