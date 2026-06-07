using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBorrowRepository
{
    Task<IQueryable<Borrow>> GetAllAsync();

    Task<Borrow> GetByIdAsync(int id);

    Task AddAsync(Borrow borrow);

    Task UpdateAsync(Borrow borrow);

    Task DeleteAsync(Borrow borrow);

    Task<bool> BookExistsAsync(int bookId);

    Task<bool> MemberExistsAsync(int memberId);

    Task<int> GetTotalCountAsync();

    Task<IQueryable<IGrouping<int, Borrow>>> GetBorrowsGroupedByBookAsync();

    Task<List<Borrow>> GetBorrowsAfterDateAsync(DateTime fromDate);
    
    Task<List<Borrow>> GetByBookIdAsync(int bookId);
    
    Task<int> GetActiveCountAsync();
    
    Task<decimal> GetTotalRevenueAsync();
}