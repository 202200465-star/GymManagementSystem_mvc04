using AutoMapper;
using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public MemberService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<MemberViewModel>>> GetAllMembersAsync()
        {
            var members = await _context.Members
                .AsNoTracking()
                .ToListAsync();

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return ServiceResult<IEnumerable<MemberViewModel>>.Success(memberViewModels);
        }

        public async Task<ServiceResult<MemberViewModel>> GetMemberByIdAsync(int id)
        {
            var member = await _context.Members
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
                return ServiceResult<MemberViewModel>.NotFound("Member not found.");

            var memberViewModel = _mapper.Map<MemberViewModel>(member);

            return ServiceResult<MemberViewModel>.Success(memberViewModel);
        }

        public async Task<ServiceResult<MemberViewModel>> GetMemberDetailsAsync(int id)
        {
            var member = await _context.Members
                .Include(m => m.HealthRecord)
                .Include(m => m.Memberships)
                .Include(m => m.Bookings)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
                return ServiceResult<MemberViewModel>.NotFound("Member not found.");

            var memberViewModel = _mapper.Map<MemberViewModel>(member);

            return ServiceResult<MemberViewModel>.Success(memberViewModel);
        }

        public async Task<ServiceResult> CreateMemberAsync(MemberViewModel memberViewModel)
        {
            if (!await IsEmailUniqueAsync(memberViewModel.Email))
                return ServiceResult.Validation("Email already exists.");

            if (!await IsPhoneUniqueAsync(memberViewModel.Phone))
                return ServiceResult.Validation("Phone already exists.");

            if (memberViewModel.HealthRecord == null)
                return ServiceResult.Validation("Health record is required.");

            var member = _mapper.Map<Member>(memberViewModel);

            member.JoinDate = DateTime.Now;

            if (member.HealthRecord != null)
                member.HealthRecord.LastUpdate = DateTime.Now;

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Member created successfully.");
        }

        public async Task<ServiceResult> UpdateMemberAsync(MemberViewModel memberViewModel)
        {
            if (!await IsEmailUniqueAsync(memberViewModel.Email, memberViewModel.Id))
                return ServiceResult.Validation("Email already exists.");

            if (!await IsPhoneUniqueAsync(memberViewModel.Phone, memberViewModel.Id))
                return ServiceResult.Validation("Phone already exists.");

            if (memberViewModel.HealthRecord == null)
                return ServiceResult.Validation("Health record is required.");

            var existingMember = await _context.Members
                .Include(m => m.HealthRecord)
                .FirstOrDefaultAsync(m => m.Id == memberViewModel.Id);

            if (existingMember == null)
                return ServiceResult.NotFound("Member not found.");

            _mapper.Map(memberViewModel, existingMember);

            if (existingMember.HealthRecord == null)
            {
                existingMember.HealthRecord = _mapper.Map<HealthRecord>(memberViewModel.HealthRecord);
                existingMember.HealthRecord.MemberId = existingMember.Id;
                existingMember.HealthRecord.LastUpdate = DateTime.Now;
            }
            else
            {
                _mapper.Map(memberViewModel.HealthRecord, existingMember.HealthRecord);
                existingMember.HealthRecord.MemberId = existingMember.Id;
                existingMember.HealthRecord.LastUpdate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return ServiceResult.Success("Member updated successfully.");
        }

        public async Task<ServiceResult> DeleteMemberAsync(int id)
        {
            var member = await _context.Members
                .Include(m => m.Bookings)
                .ThenInclude(b => b.Session)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
                return ServiceResult.NotFound("Member not found.");

            var hasActiveBookings = member.Bookings
                .Any(b => b.Session != null && b.Session.StartDate > DateTime.Now);

            if (hasActiveBookings)
                return ServiceResult.Failure("Cannot delete member because member has active bookings.");

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Member deleted successfully.");
        }

        private async Task<bool> IsEmailUniqueAsync(string email, int? memberId = null)
        {
            var member = await _context.Members
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Email == email);

            if (member == null)
                return true;

            return memberId.HasValue && member.Id == memberId.Value;
        }

        private async Task<bool> IsPhoneUniqueAsync(string phone, int? memberId = null)
        {
            var member = await _context.Members
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Phone == phone);

            if (member == null)
                return true;

            return memberId.HasValue && member.Id == memberId.Value;
        }
    }
}