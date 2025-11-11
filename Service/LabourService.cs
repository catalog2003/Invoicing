using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
    public interface ILabourService
    {
        Task<IEnumerable<LabourDto>> GetLabours();
        Task<IEnumerable<LabourDto>> GetLaboursByUser(int userId);
        Task<LabourDto> GetLabourById(int id);
        Task<dynamic> AddLabour(LabourDto labour);
        Task<dynamic> UpdateLabour(LabourDto labour);
        Task<dynamic> DeleteLabour(int id);
    }

    public class LabourService : ILabourService
    {
        private readonly ILabourRepository _labourRepository;
        private readonly ILogger<LabourService> _logger;

        public LabourService(ILabourRepository labourRepository, ILogger<LabourService> logger)
        {
            _labourRepository = labourRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<LabourDto>> GetLabours()
        {
            try
            {
                var labours = await _labourRepository.GetLabours();
                return labours;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting labours");
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<LabourDto>> GetLaboursByUser(int userId)
        {
            try
            {
                var labours = await _labourRepository.GetLaboursByUser(userId);
                return labours;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting labours by user: {UserId}", userId);
                throw new Exception(ex.Message);
            }
        }

        public async Task<LabourDto> GetLabourById(int id)
        {
            try
            {
                var labour = await _labourRepository.GetLabourById(id);
                return labour;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting labour by ID: {Id}", id);
                throw new Exception(ex.Message);
            }
        }

        public async Task<dynamic> AddLabour(LabourDto labour)
        {
            try
            {
                labour.CreatedAt = DateTime.Now;
                labour.IsActive = true;

                List<LabourDto> list = new List<LabourDto> { labour };
                var result = await _labourRepository.AddLabour(list);

                if (result != null && result.Any())
                {
                    return new { Status = true, Message = "Labour added successfully" };
                }
                return new { Status = false, Message = "Failed to add labour" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding labour");
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> UpdateLabour(LabourDto labour)
        {
            try
            {
                labour.UpdatedAt = DateTime.Now;

                List<LabourDto> list = new List<LabourDto> { labour };
                var result = await _labourRepository.UpdateLabour(list);

                if (result != null && result.Any())
                {
                    return new { Status = true, Message = "Labour updated successfully" };
                }
                return new { Status = false, Message = "Failed to update labour" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating labour: {Id}", labour.Id);
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> DeleteLabour(int id)
        {
            try
            {
                var labour = await _labourRepository.GetLabourById(id);
                if (labour != null)
                {
                    labour.IsActive = false;
                    labour.UpdatedAt = DateTime.Now;

                    List<LabourDto> list = new List<LabourDto> { labour };
                    var result = await _labourRepository.UpdateLabour(list);

                    if (result != null && result.Any())
                    {
                        return new { Status = true, Message = "Labour deleted successfully" };
                    }
                }
                return new { Status = false, Message = "Labour not found" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting labour: {Id}", id);
                return new { Status = false, Message = ex.Message };
            }
        }
    }
}