using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
    public interface ITemplateService
    {
        Task<IEnumerable<TemplateDto>> GetTemplates();
        Task<TemplateDto> GetTemplateById(int id);
        Task<dynamic> AddTemplate(TemplateDto template);
        Task<dynamic> UpdateTemplate(TemplateDto template);
        Task<dynamic> DeleteTemplate(int id);
    }

    public class TemplateService : ITemplateService
    {
        private readonly ITemplateRepository _repo;
        private readonly ILogger<TemplateService> _logger;

        public TemplateService(ITemplateRepository repo, ILogger<TemplateService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<IEnumerable<TemplateDto>> GetTemplates()
            => await _repo.GetTemplates();

        public async Task<TemplateDto> GetTemplateById(int id)
            => await _repo.GetTemplateById(id);

        public async Task<dynamic> AddTemplate(TemplateDto template)
        {
            try
            {
                template.CreatedAt = DateTime.Now;
                template.IsActive = true;

                var result = await _repo.AddTemplate(new[] { template });
                return result.Any()
                    ? new { Status = true, Message = "Template added successfully" }
                    : new { Status = false, Message = "Failed to add template" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding template");
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> UpdateTemplate(TemplateDto template)
        {
            try
            {
                template.UpdatedAt = DateTime.Now;

                var result = await _repo.UpdateTemplate(new[] { template });
                return result.Any()
                    ? new { Status = true, Message = "Template updated successfully" }
                    : new { Status = false, Message = "Failed to update template" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template");
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> DeleteTemplate(int id)
        {
            try
            {
                var template = await _repo.GetTemplateById(id);
                if (template == null) return new { Status = false, Message = "Template not found" };

                template.IsActive = false;
                template.UpdatedAt = DateTime.Now;
                var result = await _repo.UpdateTemplate(new[] { template });

                return result.Any()
                    ? new { Status = true, Message = "Template deleted successfully" }
                    : new { Status = false, Message = "Failed to delete template" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template");
                return new { Status = false, Message = ex.Message };
            }
        }
    }
}
