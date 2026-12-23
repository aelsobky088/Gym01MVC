using Gym01.Services.Classes;
using Gym01.Services.Interfaces;
using Gym01.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym01.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService,
                                IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }

        //GET BaseUrl/Member/Details/1
        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var result = await _memberService.GetMemberDetailsAsync(id,ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = $"Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.CreateMemberAsync(model, ct);

            if(!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone exists or Member is not Old Enough");
                return View(model);
            }

            TempData["SuccessMessage"] = $"Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var member= await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = $"Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone exist");
                return View(model);
            }

            TempData["SuccessMessage"] = $"Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var member= await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = $"Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member); //member is for the same name of the action in the view
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = $"Member Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = $"Can't Delete this Member";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Picture(int id , CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null)
                return NotFound();

            return File(file.Value.FileStream, file.Value.ContentType);     
        }
    }
}
