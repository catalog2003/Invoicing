using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;
using Microsoft.EntityFrameworkCore;

namespace Invoicing.Repository
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<InvoiceDto>> AddInvoice(IEnumerable<InvoiceDto> invoices);
        Task<IEnumerable<InvoiceDto>> UpdateInvoice(IEnumerable<InvoiceDto> invoices);
        Task<InvoiceDto> GetInvoiceById(int id);
        Task<IEnumerable<InvoiceDto>> GetInvoices();
    }

    public class InvoiceRepository : EfRepository<TblInvoice, InvoiceDto>, IInvoiceRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;

        public InvoiceRepository(InvoicingDbContext dbContext, IMapper mapper)
            : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceDto>> AddInvoice(IEnumerable<InvoiceDto> invoices)
        {
            return await AddEntities(invoices);
        }

        public async Task<IEnumerable<InvoiceDto>> UpdateInvoice(IEnumerable<InvoiceDto> invoices)
        {
            return await UpdateEntities(invoices);
        }

        public async Task<InvoiceDto> GetInvoiceById(int id)
        {
            var entity = await _dbContext.TblInvoices
                .Include(i => i.Company)
                .Include(i => i.Labour)
                .Include(i => i.Template)
                .Include(i => i.TblItems)  // Correct navigation property for items
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive == true);

            return _mapper.Map<InvoiceDto>(entity);
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoices()
        {
            var entities = await _dbContext.TblInvoices
                .Include(i => i.Company)
                .Include(i => i.Labour)
                .Include(i => i.Template)
                .Include(i => i.TblItems)  // Correct navigation property for items
                .Where(x => x.IsActive == true)
                .ToListAsync();

            return _mapper.Map<IEnumerable<InvoiceDto>>(entities);
        }
    }
}