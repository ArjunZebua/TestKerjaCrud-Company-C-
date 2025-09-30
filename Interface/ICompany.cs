using CompanyApp.Models.DB;
using CompanyApp.Models.DTO;

namespace CompanyApp.Interface
{
    public interface ICompany
    {
        IEnumerable<CompanyDto> GetAllCompanies();
        CompanyDto? GetCompanyById(int id);
        void CreateCompany(CompanyModel company); // Changed to CompanyModel
        void UpdateCompany(CompanyModel company); // Changed to CompanyModel
        void DeleteCompany(int id);
        bool CompanyExists(int id);
    }
}