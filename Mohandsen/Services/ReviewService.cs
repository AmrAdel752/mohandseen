using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.Reviews;

namespace Mohandsen.Services
{
    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _context;

        public ReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ReviewViewModel>> GetForProductAsync(int productId)
        {
            return await _context.Reviews
                .Where(review => review.ProductId == productId)
                .OrderByDescending(review => review.CreatedAt)
                .Select(review => ToViewModel(review, review.Product!.Name))
                .ToListAsync();
        }

        public async Task<(double Average, int Count)> GetRatingSummaryAsync(int productId)
        {
            var ratings = await _context.Reviews
                .Where(review => review.ProductId == productId)
                .Select(review => review.Rating)
                .ToListAsync();

            return ratings.Count == 0 ? (0, 0) : (ratings.Average(), ratings.Count);
        }

        public async Task<IReadOnlyDictionary<int, (double Average, int Count)>> GetRatingSummariesAsync(IEnumerable<int> productIds)
        {
            var ids = productIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<int, (double Average, int Count)>();
            }

            var grouped = await _context.Reviews
                .Where(review => ids.Contains(review.ProductId))
                .GroupBy(review => review.ProductId)
                .Select(group => new { ProductId = group.Key, Average = group.Average(r => r.Rating), Count = group.Count() })
                .ToListAsync();

            return grouped.ToDictionary(g => g.ProductId, g => (g.Average, g.Count));
        }

        public async Task<bool> HasUserReviewedAsync(int productId, string userId)
        {
            return await _context.Reviews.AnyAsync(review => review.ProductId == productId && review.UserId == userId);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(ReviewInput input, string userId, string displayName)
        {
            var productExists = await _context.Products.AnyAsync(p => p.Id == input.ProductId);
            if (!productExists)
            {
                return (false, "المنتج غير موجود.");
            }

            if (await HasUserReviewedAsync(input.ProductId, userId))
            {
                return (false, "لقد قمت بتقييم هذا المنتج من قبل.");
            }

            var review = new Review
            {
                ProductId = input.ProductId,
                UserId = userId,
                DisplayName = displayName,
                Rating = input.Rating,
                Comment = string.IsNullOrWhiteSpace(input.Comment) ? null : input.Comment.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<IReadOnlyList<ReviewViewModel>> GetAllForAdminAsync()
        {
            return await _context.Reviews
                .Include(review => review.Product)
                .OrderByDescending(review => review.CreatedAt)
                .Select(review => ToViewModel(review, review.Product != null ? review.Product.Name : "(منتج محذوف)"))
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return false;
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ReviewViewModel ToViewModel(Review review, string productName)
        {
            return new ReviewViewModel
            {
                Id = review.Id,
                ProductId = review.ProductId,
                ProductName = productName,
                DisplayName = review.DisplayName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
