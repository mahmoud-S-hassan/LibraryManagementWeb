using LibraryManagementWeb.Models;
using LibraryManagementWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementWeb.Services
{
    public interface IMemberService
    {
        Task<List<Member>> GetAllMembersAsync();
        Task<Member> GetMemberByIdAsync(int id);
        Task<Member> AddMemberAsync(Member member);
        Task<Member> UpdateMemberAsync(Member member);
        Task<bool> DeleteMemberAsync(int id);
        Task<List<Member>> GetMembersWithValidMembershipAsync();
    }

    public class MemberService : IMemberService
    {
        private readonly LibraryDbContext _context;

        public MemberService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _context.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member> GetMemberByIdAsync(int id)
        {
            return await _context.Members
                .Include(m => m.LoanRecords)
                .ThenInclude(l => l.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MemberId == id);
        }

        public async Task<Member> AddMemberAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member> UpdateMemberAsync(Member member)
        {
            _context.Members.Update(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
                return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Member>> GetMembersWithValidMembershipAsync()
        {
            return await _context.Members
                .AsNoTracking()
                .Where(m => m.MembershipExpiry >= DateTime.Now)
                .ToListAsync();
        }
    }
}

