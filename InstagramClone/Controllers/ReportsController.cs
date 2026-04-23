using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IUnitOfWork unit;
        private readonly IMapper mapper;

        public ReportsController(IUnitOfWork _unit, IMapper _mapper)
        {
            unit = _unit;
            mapper = _mapper;
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Create(PostReportViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReportError"] = "Please select a reason.";
                return RedirectToAction("Index", "Home");
            }
            var report = mapper.Map<PostReport>(model);
            report.ReporterId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var result = await unit.PostReports.FirstOrDefaultAsync(p => p.PostId == report.PostId && p.ReporterId == report.ReporterId);
            if(result != null)
            {
                TempData["ReportError"] = "You have already reported this post.";
                return RedirectToAction("Index", "Home");
            }
            await unit.PostReports.AddAsync(report);
            await unit.CompleteAsync();
            TempData["ReportSuccess"] = "Report submitted successfully.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var report = await unit.PostReports.GetByIdAsync(id);
            if(report == null)
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            unit.PostReports.Remove(report);
            await unit.CompleteAsync();
            TempData["Success"] = "Report deleted successfully";
            return RedirectToAction("Dashboard", "Admin");
        }
    }
}
