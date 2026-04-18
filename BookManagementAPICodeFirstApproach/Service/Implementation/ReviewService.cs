using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Repository;
using BookManagementAPICodeFirstApproach.Service.Defination;
namespace BookManagementAPICodeFirstApproach.Service.Implementation
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _repository;

        public ReviewService(IRepository<Review> repository)
        {
            _repository = repository;
        }

        public Review Add(Review obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            if (obj.BookId <= 0) 
            {
                throw new ArgumentException("BookId must be greater than zero.");
            }
            if (string.IsNullOrWhiteSpace(obj.Comment))
            {
                throw new ArgumentException("Comment is required");
            }
            _repository.Add(obj);
            return obj;
        }
        

        public Review Update( int id,Review review)
        {
            if (review == null)
            {
                throw new ArgumentNullException(nameof(review));
            }
            var existing = _repository.GetById(review.Id);

            if (existing == null)
                throw new Exception("Review not found");

             _repository.Update(review);
            return review;
        }

        public bool Delete(int id)
        {
            var existing = _repository.GetById(id);

            if (existing == null)
                throw new Exception("Review not found");

            _repository.Delete(id);
            return true;
        }

        public List<Review> GetAll()
        {
            return _repository.GetAll();
        }

        public Review GetById(int id)
        {
            return _repository.GetById(id);
        }
    }

}

