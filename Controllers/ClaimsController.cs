using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CMCS_MVC_Prototype.Models; // Match this to your model's namespace
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace CMCS_MVC_Prototype.Controllers
{
    [Route("[controller]")]
    public class ClaimsController : Controller
    {
        private static List<Claim> claims = new List<Claim>();

        public static List<Claim> Claims => claims;

        public IActionResult Index()
        {
            return View(claims);
        }

        [HttpGet]
        public IActionResult Submit()
        {
            return View(new Claim());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Claim claim, IFormFile document)
        {
            System.Diagnostics.Debug.WriteLine("Create POST hit");
            System.Diagnostics.Debug.WriteLine($"ModelState.Valid: {ModelState.IsValid}");
            System.Diagnostics.Debug.WriteLine($"Claim: {claim.HoursWorked}, {claim.HourlyRate}, {claim.Notes}");
            System.Diagnostics.Debug.WriteLine($"Document: {document?.FileName}");

            if (ModelState.IsValid)
            {
                if (document != null && document.Length > 0)
                {
                    var ext = Path.GetExtension(document.FileName).ToLower();
                    if (ext != ".pdf" && ext != ".docx" && ext != ".xlsx")
                    {
                        TempData["Error"] = "Invalid file type. Use .pdf, .docx, or .xlsx.";
                        return View("Submit", claim);
                    }
                    if (document.Length > 5 * 1024 * 1024)
                    {
                        TempData["Error"] = "File too large (max 5MB).";
                        return View("Submit", claim);
                    }

                    var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(document.FileName);
                    var path = Path.Combine(uploadsDir, fileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        document.CopyTo(stream);
                    }
                    claim.DocumentPath = "/Uploads/" + fileName;
                }

                claim.Id = claims.Any() ? claims.Max(c => c.Id) + 1 : 1;
                claim.LecturerId = "Lecturer1";
                claims.Add(claim);

                TempData["Success"] = "Claim submitted successfully!";
                System.Diagnostics.Debug.WriteLine("Claim added with status: " + claim.Status);
                return RedirectToAction("Index");
            }
            return View("Submit", claim);
        }

        public IActionResult ManagerDashboard()
        {
            var pendingClaims = claims.Where(c => c.Status == "Pending").ToList();
            System.Diagnostics.Debug.WriteLine($"Pending Claims Count: {pendingClaims.Count}");
            return View(pendingClaims);
        }

        public IActionResult Approve(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Approved";
                TempData["Success"] = "Claim approved!";
            }
            else
            {
                TempData["Error"] = "Claim not found.";
            }
            return RedirectToAction("Index");
        }

        public IActionResult Reject(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Rejected";
                TempData["Success"] = "Claim rejected!";
            }
            else
            {
                TempData["Error"] = "Claim not found.";
            }
            return RedirectToAction("Index");
        }
    }
}