using AutoMapper;
using Gym01.Repositories.Interfaces;
using Gym01.Services.Interfaces;
using Gym01.ViewModels.Members;

namespace Gym01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMembershipRepository _membershipRepo;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;
        private const string PhotosFolder = "MembersPictures";

        public MemberService(IMemberRepository memberRepo,
                             IMembershipRepository membershipRepo,
                             IAttachmentService attachmentService,
                             IMapper mapper)
        {
            _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough =  model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            var isPhoneExists= await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists= await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);
            if (string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.Photo = photo;

            var result = await _memberRepo.AddAsync(member, ct);
            if (result == 0)
                _attachmentService.Delete(photo, PhotosFolder);

            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);

            if (member is null)
                return false;

            var hasCurrentMembership = await _membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate >= DateTime.Now, ct);
            if(hasCurrentMembership)
                return false;

            var result = await _memberRepo.DeleteAsync(member, ct) > 0;
            if (result)
                _attachmentService.Delete(member.Photo,PhotosFolder);

            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<Member>,IEnumerable<MemberViewModel>>(members);
            //return members.Select(M => new MemberViewModel
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Email = M.Email,
            //    Phone = M.Phone,
            //    Gender = M.Gender.ToString()
            //});
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member); //automapper will understand the mapping between Member and MemberDetailsViewModel based on the configuration in MappingProfile
            //return _mapper.Map<Member, MemberDetailsViewModel>(member);
            //return new MemberDetailsViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString(),
            //    Address = $"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.City}",
            //    PlanName = member.Memberships.FirstOrDefault()?.Plan.Name,
            //    MembershipStatus = member.Memberships.FirstOrDefault()?.Status,
            //    MembershipStartDate = member.Memberships.FirstOrDefault()?.StartDate.ToString(),
            //    MembershipEndDate = member.Memberships.FirstOrDefault()?.EndDate.ToString()
            //};
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id,false, ct);

            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            
            if(member is null)
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone && M.Id !=id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            var result = await _memberRepo.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(id, ct);
        }
    }
}
