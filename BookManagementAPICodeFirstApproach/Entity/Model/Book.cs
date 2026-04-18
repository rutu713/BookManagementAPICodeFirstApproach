namespace BookManagementAPICodeFirstApproach.Entity.Model
{
    public class Book: BaseEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string PublicationDate { get; set; }

        public decimal Price { get; set; }


    }
}
