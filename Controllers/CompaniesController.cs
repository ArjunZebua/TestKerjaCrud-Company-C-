using Microsoft.AspNetCore.Mvc;
using CompanyApp.Interface;
using CompanyApp.Models.DB;

namespace CompanyApp.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly ICompany _companyService;

        public CompaniesController(ICompany companyService)
        {
            _companyService = companyService;
        }

        public IActionResult Index()
        {
            var companies = _companyService.GetAllCompanies();
            return View(companies);
        }

        public IActionResult Details(int id)
        {
            var company = _companyService.GetCompanyById(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CompanyModel company)
        {
            if (ModelState.IsValid)
            {
                _companyService.CreateCompany(company);
                TempData["SuccessMessage"] = "Company created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(company);
        }

        public IActionResult Edit(int id)
        {
            var company = _companyService.GetCompanyById(id);
            if (company == null)
            {
                return NotFound();
            }

            var companyModel = new CompanyModel
            {
                Id = company.Id,
                Name = company.Name,
                Email = company.Email,
                Address = company.Address,
                Phone = company.Phone,
                EstablishedDate = company.EstablishedDate,
                IsActive = company.IsActive
            };

            return View(companyModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CompanyModel company)
        {
            if (id != company.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _companyService.UpdateCompany(company);
                TempData["SuccessMessage"] = "Company updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(company);
        }

        public IActionResult Delete(int id)
        {
            var company = _companyService.GetCompanyById(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _companyService.DeleteCompany(id);
            TempData["SuccessMessage"] = "Company deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}