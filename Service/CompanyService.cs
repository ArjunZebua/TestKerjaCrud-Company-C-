using Microsoft.EntityFrameworkCore;
using CompanyApp.Interface;
using CompanyApp.Models.DB;
using CompanyApp.Models.DTO;
using CompanyApp.Data;

namespace CompanyApp.Services
{
    public class CompanyService : ICompany
    {
        private readonly ApplicationDbContext _context;

        public CompanyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CompanyDto> GetAllCompanies()
        {
            return _context.Companies
                .OrderBy(c => c.Name)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Address = c.Address,
                    Phone = c.Phone,
                    EstablishedDate = c.EstablishedDate,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                })
                .AsNoTracking()
                .ToList();
        }

        public CompanyDto? GetCompanyById(int id)
        {
            var company = _context.Companies
                .AsNoTracking()
                .FirstOrDefault(c => c.Id == id);

            if (company == null)
                return null;

            return new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Email = company.Email,
                Address = company.Address,
                Phone = company.Phone,
                EstablishedDate = company.EstablishedDate,
                IsActive = company.IsActive,
                CreatedAt = company.CreatedAt
            };
        }

        public void CreateCompany(CompanyModel company)
        {
            company.CreatedAt = DateTime.Now;
            _context.Companies.Add(company);
            _context.SaveChanges();
        }

        public void UpdateCompany(CompanyModel company)
        {
            var existingCompany = _context.Companies.Find(company.Id);
            if (existingCompany != null)
            {
                existingCompany.Name = company.Name;
                existingCompany.Email = company.Email;
                existingCompany.Address = company.Address;
                existingCompany.Phone = company.Phone;
                existingCompany.EstablishedDate = company.EstablishedDate;
                existingCompany.IsActive = company.IsActive;

                _context.Companies.Update(existingCompany);
                _context.SaveChanges();
            }
        }

        public void DeleteCompany(int id)
        {
            var company = _context.Companies.Find(id);
            if (company != null)
            {
                _context.Companies.Remove(company);
                _context.SaveChanges();
            }
        }

        public bool CompanyExists(int id)
        {
            return _context.Companies.Any(e => e.Id == id);
        }
    }
}