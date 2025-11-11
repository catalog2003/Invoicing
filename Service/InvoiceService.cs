using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceDto>> GetInvoices();
        Task<InvoiceDto> GetInvoiceById(int id);
        Task<dynamic> AddInvoice(InvoiceDto invoice);
        Task<dynamic> UpdateInvoice(InvoiceDto invoice);
        Task<dynamic> DeleteInvoice(int id);
    }

    public class InvoiceService : IInvoiceService
    {

        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(IInvoiceRepository invoiceRepository, ILogger<InvoiceService> logger)
        {
            _invoiceRepository = invoiceRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoices()
        {
            return await _invoiceRepository.GetInvoices();
        }

        public async Task<InvoiceDto> GetInvoiceById(int id)
        {
            return await _invoiceRepository.GetInvoiceById(id);
        }

        public async Task<dynamic> AddInvoice(InvoiceDto invoice)
        {
            invoice.CreatedAt = DateTime.Now;
            invoice.IsActive = true;

            await _invoiceRepository.AddInvoice(new List<InvoiceDto> { invoice });
            return new { Status = true, Message = "Invoice added successfully" };
        }

        public async Task<dynamic> UpdateInvoice(InvoiceDto invoice)
        {
            invoice.UpdatedAt = DateTime.Now;

            await _invoiceRepository.UpdateInvoice(new List<InvoiceDto> { invoice });
            return new { Status = true, Message = "Invoice updated successfully" };
        }

        public async Task<dynamic> DeleteInvoice(int id)
        {
            var invoice = await _invoiceRepository.GetInvoiceById(id);
            if (invoice == null)
                return new { Status = false, Message = "Invoice not found" };

            invoice.IsActive = false;
            invoice.UpdatedAt = DateTime.Now;
            await _invoiceRepository.UpdateInvoice(new List<InvoiceDto> { invoice });

            return new { Status = true, Message = "Invoice deleted successfully" };
        }
    }
}
