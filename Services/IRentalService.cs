using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public interface IRentalService
{
    Task<List<SelectListItem>> GetCustomerOptionsAsync();
    Task<RentalResult> RentAsync(int movieId, int customerId);
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);   // I.6
    Task<RentalDetailsVm?> GetRentalDetailsAsync(int rentalId, int customerId); // Q11 (ownership check)
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);           // 9
    Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top);              // 10
    Task<List<Movie>> GetNeverRentedMoviesAsync();                           // 11
    Task<double> GetAverageRentalsPerCustomerAsync();                        // 12
}