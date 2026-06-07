using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class BookRepository(AppDbContext context) : IBookRepository
{
    public async Task<IQueryable<Book>> GetAllAsync()
    {
        return context.Books.AsQueryable();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await context.Books.FindAsync(id);
    }

    public async Task AddAsync(Book book)
    {
        context.Books.Add(book);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        context.Books.Update(book);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        context.Books.Remove(book);
        await context.SaveChangesAsync();
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await context.Books.CountAsync();
    }

    public async Task<decimal> GetAveragePriceAsync()
    {
        return await context.Books.AverageAsync(b => b.Price);
    }
    
    public async Task<int> GetTotalCounttAsync()
    {
        return await context.Books.CountAsync();
    }
}