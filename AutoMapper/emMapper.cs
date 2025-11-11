using AutoMapper;
using Invoicing.Entity;
using Invoicing.Models;
using System.Runtime.InteropServices;

namespace Invoicing.AutoMapper
{
    public class emMapper : Profile
    {
        public emMapper()
        {
            CreateMap<TblMenu, MenuDto>().ReverseMap();
            CreateMap<TblPermission, PermissionDto>().ReverseMap();
            CreateMap<TblRole, RoleDto>().ReverseMap();
            CreateMap<TblUser, UserDto>().ReverseMap();
            CreateMap<TblLabour, LabourDto>().ReverseMap();
            CreateMap<TblCompany, CompanyDto>().ReverseMap();
            CreateMap<TblInvoice, InvoiceDto>().ReverseMap();
            CreateMap<TblTemplate, TemplateDto>().ReverseMap();
            CreateMap<TblItem, ItemDto>().ReverseMap();
        }
    }
}
