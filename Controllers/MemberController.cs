using Microsoft.AspNetCore.Mvc;
using MVC002.Services.Interfaces;
using MVC002.ViewModels;
using System.Reflection.Metadata.Ecma335;

namespace MVC002.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServiceInterface memberService;

        public MemberController(IMemberServiceInterface memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var Members =await  memberService.GetAllMembersAsync(ct);
            return View(Members);
        }
        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var member = await memberService.GetMemberByIdAsync(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpGet]
        public  IActionResult Create( CancellationToken ct = default)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(MemberCreateVM ViewModel ,  CancellationToken ct = default)
        {
            if (!ModelState.IsValid) {return View(ViewModel);}
            var result = await memberService.AddMember(ViewModel, ct);
            if (!result)
            {
                ModelState.AddModelError(String.Empty, "Phone Or Email Already Exist");
                return View(ViewModel);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction("Index");
        }

    }
}
