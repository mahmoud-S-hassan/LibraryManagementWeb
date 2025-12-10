﻿using LibraryManagementWeb.Models;
using LibraryManagementWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementWeb.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        Task<List<Book>> SearchBooksAsync(string keyword);
        Task<Book> AddBookAsync(Book book);
        Task<Book> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<List<Book>> GetAvailableBooksAsync();
    }

    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books.AsNoTracking().ToListAsync();
        }

        public async Task<Book> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.LoanRecords)
                .ThenInclude(l => l.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<List<Book>> SearchBooksAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return await GetAllBooksAsync();

            return await _context.Books
                .AsNoTracking()
                .Where(b =>
                    (!string.IsNullOrEmpty(b.Title) && b.Title.Contains(keyword)) ||
                    (!string.IsNullOrEmpty(b.Author) && b.Author.Contains(keyword)))
                .ToListAsync();
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book> UpdateBookAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return false;

            // Check for active loans
            var hasActiveLoans = await _context.Loans
                .Where(l => l.BookId == id && l.ReturnDate == null)
                .AnyAsync();

            if (hasActiveLoans)
                return false; // Cannot delete book with active loans

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Book>> GetAvailableBooksAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .Where(b => b.AvailableCopies > 0)
                .ToListAsync();
        }
    }
}

