using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // User mappings
        CreateMap<Tbluser, UserDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Userid))
            .ForMember(dest => dest.PartnerId, opt => opt.MapFrom(src => src.Partnerid))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Roleid))
            .ForMember(dest => dest.IsEmailVerified, opt => opt.MapFrom(src => src.Isemailverified))
            .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.Mobilenumber))
            .ForMember(dest => dest.IsMobileVerified, opt => opt.MapFrom(src => src.Ismobileverified))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive))
            .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => src.Createdat.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => src.Updatedat.HasValue ? src.Updatedat.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null));

        CreateMap<CreateUserDto, Tbluser>()
            .ForMember(dest => dest.Partnerid, opt => opt.MapFrom(src => src.PartnerId))
            .ForMember(dest => dest.Roleid, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.Mobilenumber, opt => opt.MapFrom(src => src.MobileNumber))
            .ForMember(dest => dest.Isemailverified, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Ismobileverified, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.Createdat, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.Createdby, opt => opt.MapFrom(src => 1)) // Default to admin user ID
            .ForMember(dest => dest.Isotpused, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Userid, opt => opt.Ignore())
            .ForMember(dest => dest.Passwordhash, opt => opt.Ignore())
            .ForMember(dest => dest.Salt, opt => opt.Ignore());

        CreateMap<UpdateUserDto, Tbluser>()
            .ForMember(dest => dest.Partnerid, opt => opt.MapFrom(src => src.PartnerId))
            .ForMember(dest => dest.Roleid, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.Mobilenumber, opt => opt.MapFrom(src => src.MobileNumber))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Updatedat, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.Updatedby, opt => opt.MapFrom(src => 1)) // Default to admin user ID
            .ForMember(dest => dest.Userid, opt => opt.Ignore())
            .ForMember(dest => dest.Passwordhash, opt => opt.Ignore())
            .ForMember(dest => dest.Salt, opt => opt.Ignore())
            .ForMember(dest => dest.Createdat, opt => opt.Ignore())
            .ForMember(dest => dest.Createdby, opt => opt.Ignore());

        // Role mappings
        CreateMap<Mstrole, RoleDto>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Roleid))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Rolename))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive));

        CreateMap<CreateRoleDto, Mstrole>()
            .ForMember(dest => dest.Rolename, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Roleid, opt => opt.Ignore());

        CreateMap<UpdateRoleDto, Mstrole>()
            .ForMember(dest => dest.Rolename, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Roleid, opt => opt.Ignore());

        // Menu mappings
        CreateMap<Mstmenu, MenuDto>()
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.Menuid))
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.Menuname))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.Menuurl))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.Parentmenuid))
            .ForMember(dest => dest.MenuOrder, opt => opt.MapFrom(src => src.Displayorder))
            .ForMember(dest => dest.IconClass, opt => opt.MapFrom(src => src.Menuicon))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive));

        CreateMap<CreateMenuDto, Mstmenu>()
            .ForMember(dest => dest.Menuname, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.Menuurl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.Parentmenuid, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.Displayorder, opt => opt.MapFrom(src => src.MenuOrder))
            .ForMember(dest => dest.Menuicon, opt => opt.MapFrom(src => src.IconClass))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Menuid, opt => opt.Ignore());

        CreateMap<UpdateMenuDto, Mstmenu>()
            .ForMember(dest => dest.Menuname, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.Menuurl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.Parentmenuid, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.Displayorder, opt => opt.MapFrom(src => src.MenuOrder))
            .ForMember(dest => dest.Menuicon, opt => opt.MapFrom(src => src.IconClass))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Menuid, opt => opt.Ignore());

        // RoleMenu mappings
        CreateMap<Tblrolemenu, RoleMenuDto>()
            .ForMember(dest => dest.RoleMenuId, opt => opt.MapFrom(src => src.Rolemenuid))
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.Menuid))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Roleid))
            .ForMember(dest => dest.CanView, opt => opt.MapFrom(src => src.Canview))
            .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.Cancreate))
            .ForMember(dest => dest.CanEdit, opt => opt.MapFrom(src => src.Canedit))
            .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.Candelete))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)); // Default since Tblrolemenu doesn't have IsActive

        CreateMap<CreateRoleMenuDto, Tblrolemenu>()
            .ForMember(dest => dest.Menuid, opt => opt.MapFrom(src => src.MenuId))
            .ForMember(dest => dest.Roleid, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.Canview, opt => opt.MapFrom(src => src.CanView))
            .ForMember(dest => dest.Cancreate, opt => opt.MapFrom(src => src.CanCreate))
            .ForMember(dest => dest.Canedit, opt => opt.MapFrom(src => src.CanEdit))
            .ForMember(dest => dest.Candelete, opt => opt.MapFrom(src => src.CanDelete))
            .ForMember(dest => dest.Rolemenuid, opt => opt.Ignore());

        CreateMap<UpdateRoleMenuDto, Tblrolemenu>()
            .ForMember(dest => dest.Canview, opt => opt.MapFrom(src => src.CanView))
            .ForMember(dest => dest.Cancreate, opt => opt.MapFrom(src => src.CanCreate))
            .ForMember(dest => dest.Canedit, opt => opt.MapFrom(src => src.CanEdit))
            .ForMember(dest => dest.Candelete, opt => opt.MapFrom(src => src.CanDelete))
            .ForMember(dest => dest.Rolemenuid, opt => opt.Ignore())
            .ForMember(dest => dest.Menuid, opt => opt.Ignore())
            .ForMember(dest => dest.Roleid, opt => opt.Ignore());

        // Pending Registration mappings
        CreateMap<Tblpendingregistrationid, RegistrationStatusDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Mobilenumber))
            .ForMember(dest => dest.IsEmailValidated, opt => opt.MapFrom(src => src.Otpemail == null))
            .ForMember(dest => dest.IsMobileValidated, opt => opt.MapFrom(src => src.Otpmobile == null))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.Createdat.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dest => dest.ExpiresAt, opt => opt.MapFrom(src => src.Createdat.ToDateTime(TimeOnly.MinValue).AddMinutes(10)));

        CreateMap<InitialRegistrationDto, Tblpendingregistrationid>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.Mobilenumber, opt => opt.MapFrom(src => src.PhoneNumber))
            .ForMember(dest => dest.Createdat, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.Pendingregistrationid, opt => opt.Ignore())
            .ForMember(dest => dest.Passwordhash, opt => opt.Ignore())
            .ForMember(dest => dest.Salt, opt => opt.Ignore())
            .ForMember(dest => dest.Otpemail, opt => opt.Ignore())
            .ForMember(dest => dest.Otpmobile, opt => opt.Ignore());
    }
}
