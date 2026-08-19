using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.QuoteRequests;

namespace Mohandsen.Services
{
    public class QuoteRequestService : IQuoteRequestService
    {
        private readonly AppDbContext _context;

        public QuoteRequestService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<QuoteRequestSummaryViewModel>> GetAllAsync()
        {
            var requests = await _context.PurchaesRequests
                .Include(request => request.Items)
                .OrderByDescending(request => request.RequestDate)
                .ToListAsync();

            return requests.Select(ToSummary).ToList();
        }

        public async Task<IReadOnlyList<QuoteRequestSummaryViewModel>> GetByUserAsync(string customerUserId)
        {
            var requests = await _context.PurchaesRequests
                .Include(request => request.Items)
                .Where(request => request.CustomerUserId == customerUserId)
                .OrderByDescending(request => request.RequestDate)
                .ToListAsync();

            return requests.Select(ToSummary).ToList();
        }

        private static QuoteRequestSummaryViewModel ToSummary(PurchaesRequest request)
        {
            return new QuoteRequestSummaryViewModel
            {
                Id = request.ID_PR,
                RequestNumber = GetDisplayNumber(request),
                CustomerName = request.CutomerName ?? string.Empty,
                Email = request.Email ?? string.Empty,
                ContactPhone = request.ContactPhone ?? request.Mobile?.ToString(),
                Address = request.Address,
                RequestDate = request.RequestDate,
                Status = request.Status,
                MaterialSummary = GetMaterialSummary(request)
            };
        }

        public async Task<QuoteRequestDetailsViewModel?> GetDetailsAsync(int id)
        {
            var request = await _context.PurchaesRequests
                .Include(item => item.Items)
                .FirstOrDefaultAsync(request => request.ID_PR == id);

            if (request == null)
            {
                return null;
            }

            return new QuoteRequestDetailsViewModel
            {
                Id = request.ID_PR,
                RequestNumber = GetDisplayNumber(request),
                CustomerName = request.CutomerName ?? string.Empty,
                Address = request.Address,
                ContactPhone = request.ContactPhone ?? request.Mobile?.ToString(),
                Email = request.Email,
                RequestDate = request.RequestDate,
                Status = request.Status,
                PayTerms = request.PayTerms,
                Notes = request.Notes,
                Items = GetItems(request)
            };
        }

        public async Task<EditQuoteRequestInput?> GetEditInputAsync(int id)
        {
            var request = await _context.PurchaesRequests.FindAsync(id);
            if (request == null)
            {
                return null;
            }

            return new EditQuoteRequestInput
            {
                Id = request.ID_PR,
                RequestNumber = GetDisplayNumber(request),
                Status = request.Status,
                PayTerms = request.PayTerms,
                Notes = request.Notes
            };
        }

        public async Task<int> CreateAsync(CreateQuoteRequestInput input, string? customerUserId)
        {
            var request = new PurchaesRequest
            {
                CutomerName = input.CustomerName.Trim(),
                Address = input.Address.Trim(),
                ContactPhone = input.ContactPhone.Trim(),
                Email = input.Email.Trim(),
                Qty = ConvertQuantityForLegacyColumn(input.Quantity),
                Unit = input.Unit.Trim(),
                RequestDate = DateTime.UtcNow,
                Status = RequestStatus.Pending,
                PayTerms = input.PayTerms?.Trim(),
                Notes = input.Notes?.Trim(),
                CustomerUserId = customerUserId,
                Items =
                {
                    new QuoteRequestItem
                    {
                        ProductName = input.ProductName.Trim(),
                        Quantity = input.Quantity,
                        Unit = input.Unit.Trim(),
                        Notes = input.Notes?.Trim()
                    }
                }
            };

            _context.PurchaesRequests.Add(request);
            await _context.SaveChangesAsync();

            request.RequestNumber = GenerateRequestNumber(request);
            await _context.SaveChangesAsync();

            return request.ID_PR;
        }

        public async Task<bool> UpdateAsync(EditQuoteRequestInput input)
        {
            var request = await _context.PurchaesRequests.FindAsync(input.Id);
            if (request == null)
            {
                return false;
            }

            request.Status = input.Status;
            request.PayTerms = input.PayTerms?.Trim();
            request.Notes = input.Notes?.Trim();

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _context.PurchaesRequests.FindAsync(id);
            if (request == null)
            {
                return false;
            }

            _context.PurchaesRequests.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }

        private static int? ConvertQuantityForLegacyColumn(decimal quantity)
        {
            if (quantity > int.MaxValue)
            {
                return null;
            }

            return (int)Math.Round(quantity, MidpointRounding.AwayFromZero);
        }

        private static string GenerateRequestNumber(PurchaesRequest request)
        {
            var date = request.RequestDate == default ? DateTime.UtcNow : request.RequestDate;
            return $"QR-{date:yyyyMMdd}-{request.ID_PR:D5}";
        }

        private static string GetDisplayNumber(PurchaesRequest request)
        {
            return string.IsNullOrWhiteSpace(request.RequestNumber)
                ? $"LEGACY-{request.ID_PR:D5}"
                : request.RequestNumber;
        }

        private static string GetMaterialSummary(PurchaesRequest request)
        {
            var firstItem = request.Items.FirstOrDefault();
            if (firstItem != null)
            {
                return $"{firstItem.ProductName} - {firstItem.Quantity:g} {firstItem.Unit}";
            }

            if (request.Qty.HasValue || !string.IsNullOrWhiteSpace(request.Unit))
            {
                return $"{request.Qty?.ToString() ?? "-"} {request.Unit}".Trim();
            }

            return "Legacy request";
        }

        private static IReadOnlyList<QuoteRequestItemViewModel> GetItems(PurchaesRequest request)
        {
            if (request.Items.Any())
            {
                return request.Items.Select(item => new QuoteRequestItemViewModel
                {
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Unit = item.Unit,
                    Notes = item.Notes
                }).ToList();
            }

            if (request.Qty.HasValue || !string.IsNullOrWhiteSpace(request.Unit))
            {
                return new List<QuoteRequestItemViewModel>
                {
                    new()
                    {
                        ProductName = "Legacy material",
                        Quantity = request.Qty ?? 0,
                        Unit = request.Unit ?? string.Empty,
                        Notes = request.Notes
                    }
                };
            }

            return Array.Empty<QuoteRequestItemViewModel>();
        }
    }
}
