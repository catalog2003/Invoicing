using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
   
        public interface ICompanyService
        {
        Task<IEnumerable<CompanyDto>> GetCompanies();
        Task<IEnumerable<CompanyDto>> GetCompaniesByUser(int userId);
        Task<CompanyDto> GetCompanyById(int id);
        Task<dynamic> AddCompany(CompanyDto company);
        Task<dynamic> UpdateCompany(CompanyDto company);
        Task<dynamic> DeleteCompany(int id);
        
    }
        public class CompanyService: ICompanyService
        {
        private readonly ICompanyRepository _companyRepository;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(ICompanyRepository CompanyRepository, ILogger<CompanyService> logger)
        {
            _companyRepository = CompanyRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<CompanyDto>> GetCompanies()
        {
            try
            {
                var companies = await _companyRepository.GetCompanies();
                return companies;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting companies");
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<CompanyDto>> GetCompaniesByUser(int userId)
        {
            try
            {
                var companies = await _companyRepository.GetCompaniesByUser(userId);
                return companies;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting companies by user: {UserId}", userId);
                throw new Exception(ex.Message);
            }
        }

        public async Task<CompanyDto> GetCompanyById(int id)
        {
            try
            {
                var company = await _companyRepository.GetCompanyById(id);
                return company;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting company by ID: {Id}", id);
                throw new Exception(ex.Message);
            }
        }
        public async Task<dynamic> AddCompany(CompanyDto company)
        {
            try
            {
                company.CreatedAt = DateTime.Now;
                company.IsActive = true;

                List<CompanyDto> list = new List<CompanyDto> { company };
                var result = await _companyRepository.AddCompany(list);

                if (result != null && result.Any())
                {
                    return new { Status = true, Message = "Company added successfully" };
                }
                return new { Status = false, Message = "Failed to add Company" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding company");
                return new { Status = false, Message = ex.Message };
            }
        }
        public async Task<dynamic> UpdateCompany(CompanyDto company)
        {
            try
            {
                company.UpdatedAt = DateTime.Now;

                List<CompanyDto> list = new List<CompanyDto> { company };
                var result = await _companyRepository.UpdateCompany(list);

                if (result != null && result.Any())
                {
                    return new { Status = true, Message = "Company updated successfully" };
                }
                return new { Status = false, Message = "Failed to update Company" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating company: {Id}", company.Id);
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> DeleteCompany(int id)
        {
            try
            {
                var company = await _companyRepository.GetCompanyById(id);
                if (company != null)
                {
                   company.IsActive = false;
                    company.UpdatedAt = DateTime.Now;

                    List<CompanyDto> list = new List<CompanyDto> { company };
                    var result = await _companyRepository.UpdateCompany(list);

                    if (result != null && result.Any())
                    {
                        return new { Status = true, Message = "Company deleted successfully" };
                    }
                }
                return new { Status = false, Message = "Company not found" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting Company: {Id}", id);
                return new { Status = false, Message = ex.Message };
            }
        }

    }



   
            

            

           

            


          

          
        }
  

