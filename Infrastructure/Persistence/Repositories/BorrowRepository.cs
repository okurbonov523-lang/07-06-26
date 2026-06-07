using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly AppDbContext _context;

    public BorrowRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IQueryable<Borrow>> GetAllAsync()
    {
        return _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.Member)
            .AsQueryable();
    }

    public async Task<Borrow?> GetByIdAsync(int id)
    {
        return await _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.Member)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task AddAsync(Borrow borrow)
    {
        await _context.Borrows.AddAsync(borrow);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Borrow borrow)
    {
        _context.Borrows.Update(borrow);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Borrow borrow)
    {
        _context.Borrows.Remove(borrow);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> BookExistsAsync(int bookId)
    {
        return await _context.Books.AnyAsync(b => b.Id == bookId);
    }

    public async Task<bool> MemberExistsAsync(int memberId)
    {
        return await _context.Members.AnyAsync(m => m.Id == memberId);
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Borrows.CountAsync();
    }

    public async Task<IQueryable<IGrouping<int, Borrow>>> GetBorrowsGroupedByBookAsync()
    {
        return _context.Borrows
            .Include(b => b.Book)
            .GroupBy(b => b.BookId)
            .AsQueryable();
    }
    public async Task<List<Borrow>> GetBorrowsAfterDateAsync(DateTime fromDate)
    {
        return await _context.Borrows
            .Where(b => b.BorrowDate >= fromDate)
            .ToListAsync();
    }
    
    public async Task<List<Borrow>> GetByBookIdAsync(int bookId)
    {
        return await _context.Borrows
            .Include(b => b.Member)
            .Where(b => b.BookId == bookId)
            .ToListAsync();
    }
    
    public async Task<int> GetActiveCountAsync()
    {
        return await _context.Borrows.CountAsync(b => b.ReturnDate == null);
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.Borrows
            .Include(b => b.Book)
            .Where(b => b.ReturnDate != null)
            .SumAsync(b => b.Book.Price);
    }
}