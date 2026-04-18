using BookManagementAPICodeFirstApproach.Entity.Model;
namespace BookManagementAPICodeFirstApproach.Service.Defination
{
    public interface IReviewService
    {
        List<Review> GetAll();
        Review GetById(int id);
        Review Add(Review obj);
        Review Update(int id, Review review);
        bool Delete(int obj);
    }
}
