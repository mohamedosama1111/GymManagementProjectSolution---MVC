using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels.Members;

namespace GymManagementProject___MVC.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _attachmentService = attachmentService;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return null;

            var currentMembership = member.MemberSubscriptions
                .Where(ms => ms.EndDate > DateTime.Now)
                .OrderBy(ms => ms.StartDate)
                .FirstOrDefault();

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("dd MMM yyyy"),
                Address = $"{member.Address.BuldingNumber} {member.Address.Street}, {member.Address.City}",
                Photo = member.Photo,
                MembershipStatus = currentMembership?.Status,
                PlanName = currentMembership?.Plan.Name,
                MembershipStartDate = currentMembership?.StartDate.ToString("dd MMM yyyy"),
                MembershipEndDate = currentMembership?.EndDate.ToString("dd MMM yyyy")
            };
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email, ct);
            if (emailExists)
                return false;

            var phoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct);
            if (phoneExists)
                return false;

            var photoName = await _attachmentService.UploadAsync(model.PhotoFile, "MembersPictures", ct);
            if (photoName is null)
                return false;

            var member = new Member
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Photo = photoName,
                Address = new Address
                {
                    BuldingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            await _memberRepository.AddAsync(member, ct);
            return await _memberRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return null;

            return new UpdateMemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuldingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return false;

            var emailExists = await _memberRepository.AnyAsync(m => m.Id != id && m.Email == model.Email, ct);
            if (emailExists)
                return false;

            var phoneExists = await _memberRepository.AnyAsync(m => m.Id != id && m.Phone == model.Phone, ct);
            if (phoneExists)
                return false;

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuldingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;
            member.UpdatedAt = DateTime.Now;

            return await _memberRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return false;

            var hasCurrentMembership = member.MemberSubscriptions
                .Any(ms => ms.EndDate > DateTime.Now);
            if (hasCurrentMembership)
                return false;

            _memberRepository.Delete(member);
            return await _memberRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<(byte[] Content, string ContentType)?> GetMemberPictureAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null || string.IsNullOrWhiteSpace(member.Photo))
                return null;

            return await _attachmentService.GetFileAsync(member.Photo, "MembersPictures", ct);
        }
    }
}