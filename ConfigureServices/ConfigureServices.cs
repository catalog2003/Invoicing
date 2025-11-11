using AutoMapper;
using log4net.Config;
using Microsoft.EntityFrameworkCore;
using Invoicing.AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Repository;
using Invoicing.Service;


public static class ConfigureServices
{
    public static void AddCustomServices(this IServiceCollection services)
    {

        // Configure log4net

        XmlConfigurator.Configure(new FileInfo("log4net.config"));



        // Add session services
        services.AddSession(options =>
        {
            // Set a short timeout for easy testing.
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        // Add DbContext
        services.AddDbContext<InvoicingDbContext>(options =>
        {
            options.UseSqlServer("Name=ConnectionStrings:DBConnection");
        });

        // Add AutoMapper
        var mapperConfig = new MapperConfiguration(mc =>
        {
            mc.AddProfile(new emMapper());
        });

        IMapper mapper = mapperConfig.CreateMapper();
        services.AddSingleton(mapper);


        // Register services
        services.AddTransient<IRoleService, RoleService>();
        services.AddTransient<IRoleRepository, RoleRepository>();

        services.AddTransient<IUserService, UserService>();
        services.AddTransient<IUserRepository, UserRepository>();

        services.AddTransient<FileUpload>();

        services.AddTransient<IMenuRepository, MenuRepository>();

        services.AddTransient<IPermissionService, PermissionService>();
        services.AddTransient<IPermissionRepository, PermissionRepository>();
        services.AddTransient<ILabourService, LabourService>();
        services.AddTransient<ILabourRepository, LabourRepository>();
        services.AddTransient<ICompanyService, CompanyService>();
        services.AddTransient<ICompanyRepository, CompanyRepository>();
        services.AddTransient<IInvoiceService, InvoiceService>();
        services.AddTransient<IInvoiceRepository, InvoiceRepository>();
        services.AddTransient<ITemplateService, TemplateService>();
        services.AddTransient<ITemplateRepository, TemplateRepository>();
        services.AddTransient<IItemService, ItemService>();
        services.AddTransient<IItemRepository, ItemRepository>();


    }
}
