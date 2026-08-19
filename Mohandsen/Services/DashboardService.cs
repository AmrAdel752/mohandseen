using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.Admin;
using Mohandsen.ViewModels.QuoteRequests;

namespace Mohandsen.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetSummaryAsync()
        {
            var requests = await _context.PurchaesRequests
                .Include(request => request.Items)
                .OrderByDescending(request => request.RequestDate)
                .ToListAsync();

            var recent = requests.Take(5).Select(request => new QuoteRequestSummaryViewModel
            {
                Id = request.ID_PR,
                RequestNumber = string.IsNullOrWhiteSpace(request.RequestNumber) ? $"LEGACY-{request.ID_PR:D5}" : request.RequestNumber,
                CustomerName = request.CutomerName ?? string.Empty,
                Email = request.Email ?? string.Empty,
                ContactPhone = request.ContactPhone ?? request.Mobile?.ToString(),
                Address = request.Address,
                RequestDate = request.RequestDate,
                Status = request.Status,
                MaterialSummary = request.Items.FirstOrDefault()?.ProductName ?? "-"
            }).ToList();

            return new DashboardViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalRequests = requests.Count,
                PendingRequests = requests.Count(r => r.Status == RequestStatus.Pending),
                UnderReviewRequests = requests.Count(r => r.Status == RequestStatus.UnderReview),
                QuotedRequests = requests.Count(r => r.Status == RequestStatus.Quoted),
                CompletedRequests = requests.Count(r => r.Status == RequestStatus.Completed),
                TotalReviews = await _context.Reviews.CountAsync(),
                UnreadContactMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead),
                RecentRequests = recent
            };
        }
    }
}
