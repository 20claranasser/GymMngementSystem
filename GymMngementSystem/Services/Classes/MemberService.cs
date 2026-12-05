
using AutoMapper;
using AutoMapper.Execution;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Members;

namespace GymMangmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        public MemberService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            IMapper mapper
            )
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // Validation For Email And Phone
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(M => M.phone == createMember.Phone, ct))
                return false;

            // Mapping
            var member = _mapper.Map<GymMangmentSystem.Entities.Member>(createMember);

            return await _memberRepository.AddAsync(member, ct) > 0;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync( CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            //return members.Select(m => new MemberViewModel
            //{
            //    Id = m.ID,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.phone.ToString(),
            //    Gender = m.Gender.ToString()
            //}).ToList();
            var MemberViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return MemberViewModel;
        }
        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member == null) return null;
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            return memberViewModel;
        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(
                M => M.ID == id, true, ct);

            if (member is null)
                return false;

            var flag = await _membershipRepository.AnyAsync(
                M => M.MemberId == id && M.EndDate > DateTime.Now, ct);

            if (flag)
                return false;

            return await _memberRepository.UpdateAsync(member, ct) > 0;
        }
        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.ID == id, ct: ct);
            if (member is null) return null;

            // Mapping

            var memberViewModel = new UpdateMemberViewModel()
            {

                Name = member.Name,
                Email = member.Email,
                Phone = member.phone,
                BuildingNumber = member.adress.BuildingNumber,
                Street = member.adress.street,
                City = member.adress.city,
            };

               return memberViewModel;
        }
        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.ID == id, true, ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == updateMember.Email && M.ID != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.phone == updateMember.Phone && M.ID != id, ct)) return false;


            _mapper.Map(updateMember,member);
            return await _memberRepository.UpdateAsync(member, ct) > 0;
        }
    }
}