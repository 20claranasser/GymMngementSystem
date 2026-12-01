
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Members;

namespace GymMangmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(
            CreateMemberViewModel createMember,
            CancellationToken ct = default)
        {
            // Validate phone number
            if (!int.TryParse(createMember.Phone, out int phone))
                return false;

            // Check duplicate email
            if (await _memberRepository.AnyAsync(
                m => m.Email == createMember.Email))
                return false;

            // Check duplicate phone
            if (await _memberRepository.AnyAsync(
                m => m.phone == phone))
                return false;

            // Map ViewModel to Entity
            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                phone = phone,
                DateOfBirth = createMember.DateOfBirth,
                Gender = createMember.Gender,

                adress = new Adress
                {
                    BuildingNumber = createMember.BuildingNumber,
                    street = createMember.Street
                }
            };

            // Save member
            await _memberRepository.AddAsync(member, ct);

            // Successfully created
            return true;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return members.Select(m => new MemberViewModel
            {
                Id = m.ID,
                Name = m.Name,
                Email = m.Email,
                Phone = m.phone.ToString(),
                Gender = m.Gender.ToString()
            }).ToList();
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);

            if (member == null)
                return null;

            return new MemberDetailsViewModel
            {
                Id = member.ID,
                Name = member.Name,
                Phone = member.phone.ToString(),
                Email = member.Email,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.adress.BuildingNumber} - {member.adress.street} - {member.adress.city}"
            };
        }
    }
}
