using BillingSystem2_0.Application.QueryBuilders;
using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Invoices;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.Application.Services
{
    public class InvoiceService : BaseEntityService<Invoice>, IInvoiceService
    {
        private readonly IBaseRepository<Invoice> _invoiceRepository;
        private readonly IBaseRepository<Employee> _employeeRepository;
        private readonly IDepartmentService _departmentService;
        private readonly IProjectService _projectService;
        private readonly IWorkdayService _workdayService;

        public InvoiceService(IBaseRepository<Invoice> invoiceRepository,
                              IDepartmentService departmentService,
                              IProjectService projectService,
                              IWorkdayService workdayService,
                              IBaseRepository<Employee> employeeRepository) : base(invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
            _departmentService = departmentService;
            _projectService = projectService;
            _workdayService = workdayService;
            _employeeRepository = employeeRepository;
        }

        public async Task<Invoice> CreateAsync(CreateInvoiceDto invoiceDto)
        {
            var invoice = new Invoice(invoiceDto.EmployeeId);
            var createdInvoice = await _invoiceRepository.AddAsync(invoice);
            var generateInvoiceDto = await GetGenerateInvoiceDto(createdInvoice, (invoiceDto.DateFrom, invoiceDto.DateTo));
            return createdInvoice;
        }

        public async Task<IEnumerable<Invoice>> GetAllFilteredAsync(InvoiceFilter filter)
        {
            var query = _invoiceRepository
                .AsNoTracking()
                .Include(e => e.Employee)
                .AsQueryable();
            var queryBuilder = new InvoiceQueryBuilder((query), filter);
            query = queryBuilder.Apply();
            var result = await query.ToListAsync();
            return result;
        }

        public async Task<ItemsCountDto> GetAllFilteredCountAsync(InvoiceFilter filter)
        {
            var query = _invoiceRepository
                .AsNoTracking()
                .AsQueryable();
            var queryBuilder = new InvoiceQueryBuilder(query, filter);
            query = queryBuilder.ApplyWithoutPagination();
            var result = await query.CountAsync();
            return new ItemsCountDto { Count = (ulong)result };
        }

        public async Task<Invoice> UpdateAsync(UpdateInvoiceDto invoiceDto)
        {
            var entity = await _invoiceRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == invoiceDto.Id);
            if (entity == null)
            {
                throw new ArgumentException(nameof(invoiceDto), $"The object is not existing in the database!");
            }

            entity.ChangeDocumentUrl(invoiceDto.DocumentUrl);
            var result = await _invoiceRepository.UpdateAsync(entity);
            return result;
        }

        public async Task<GenerateInvoiceDto> GetGenerateInvoiceDto(Invoice invoice, (DateTime DateFrom, DateTime DateTo) dateRange)
        {
            dateRange.DateFrom = dateRange.DateFrom.ToUniversalTime();
            dateRange.DateTo= dateRange.DateTo.ToUniversalTime();

            var existingEmployee = await _employeeRepository.AsNoTracking()
                .Include(e => e.Workdays
                .Where(w => dateRange.DateFrom <= w.Date && w.Date <= dateRange.DateTo))
                .FirstOrDefaultAsync(e => e.Id == invoice.EmployeeId);

            if (existingEmployee == null)
                throw new ArgumentException(nameof(invoice), "The employee to whom the invoice was assigned does not exists!");
            if (dateRange.DateFrom > dateRange.DateTo)
                throw new ArgumentException("Date from cannot be after Date to.");

            existingEmployee.Department = await _departmentService.GetByIdAsync(existingEmployee.DepartmentId);
            existingEmployee.Project = await _projectService.GetByIdAsync(existingEmployee.ProjectId);

            var generateInvoiceDto = new GenerateInvoiceDto();
            generateInvoiceDto.InvoiceId = invoice.Id;
            generateInvoiceDto.EmployeeFullName = $"{existingEmployee.FirstName} {existingEmployee.LastName}";
            generateInvoiceDto.CreatedDate = invoice.CreatedAt;
            generateInvoiceDto.DateFrom = dateRange.DateFrom;
            generateInvoiceDto.DateTo = dateRange.DateTo;
            generateInvoiceDto.DepartmentName = existingEmployee.Department.Name;
            generateInvoiceDto.ProjectName = existingEmployee.Project.Name;
            generateInvoiceDto.EmployeeWorkdaysHours = existingEmployee.Workdays.Sum(workday => workday.Hours);
            generateInvoiceDto.Total = existingEmployee.GetTotalAmountByDateRange(dateRange.DateFrom, dateRange.DateTo);

            return generateInvoiceDto;
        }
    }
}
