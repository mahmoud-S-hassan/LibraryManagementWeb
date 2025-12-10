﻿using LibraryManagementWeb.Models;
using LibraryManagementWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementWeb.Services
{
    public interface ILoanService
    {
        Task<List<LoanRecord>> GetAllLoansAsync();
        Task<List<LoanRecord>> GetActiveLoansByMemberAsync(int memberId);
        Task<List<LoanRecord>> GetLoanHistoryByMemberAsync(int memberId);
        Task<List<LoanRecord>> GetActiveLoansByBookAsync(int bookId);
        Task<LoanRecord> GetLoanByIdAsync(int id);
        Task<LoanRecord> BorrowBookAsync(int memberId, int bookId);
        Task<LoanRecord> ReturnBookAsync(int loanId);
        Task<List<LoanRecord>> GetOverdueLoansAsync();
    }

    public class LoanService : ILoanService
    {
        private readonly LibraryDbContext _context;

        public LoanService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<LoanRecord>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<LoanRecord>> GetActiveLoansByMemberAsync(int memberId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .Where(l => l.MemberId == memberId && l.ReturnDate == null)
                .ToListAsync();
        }

        public async Task<List<LoanRecord>> GetLoanHistoryByMemberAsync(int memberId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .Where(l => l.MemberId == memberId)
                .OrderByDescending(l => l.BorrowDate)
                .ToListAsync();
        }

        public async Task<List<LoanRecord>> GetActiveLoansByBookAsync(int bookId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .Where(l => l.BookId == bookId && l.ReturnDate == null)
                .ToListAsync();
        }

        public async Task<LoanRecord> GetLoanByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.LoanId == id);
        }

        public async Task<LoanRecord> BorrowBookAsync(int memberId, int bookId)
        {
            var member = await _context.Members.FindAsync(memberId);
            var book = await _context.Books.FindAsync(bookId);

            if (member == null)
                throw new InvalidOperationException("Member not found");
            if (book == null)
                throw new InvalidOperationException("Book not found");
            if (!member.IsMembershipValid())
                throw new InvalidOperationException("Member's membership has expired");
            if (!book.IsAvailable())
                throw new InvalidOperationException("Book is not available");

            book.AvailableCopies--;

            var loan = new LoanRecord
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now
            };

            _context.Loans.Add(loan);
            _context.Books.Update(book);
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<LoanRecord> ReturnBookAsync(int loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);

            if (loan == null)
                throw new InvalidOperationException("Loan record not found");
            if (loan.IsReturned())
                throw new InvalidOperationException("Book has already been returned");

            loan.ReturnDate = DateTime.Now;
            loan.Book.AvailableCopies++;

            _context.Loans.Update(loan);
            _context.Books.Update(loan.Book);
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<List<LoanRecord>> GetOverdueLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .Where(l => l.ReturnDate == null && l.BorrowDate.AddDays(14) < DateTime.Now)
                .OrderBy(l => l.BorrowDate)
                .ToListAsync();
        }
    }
}

