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

        // Flag Value mappings
        CreateMap<Flagvalue, FlagValueDto>()
            .ForMember(dest => dest.ValueId, opt => opt.MapFrom(src => src.Valueid))
            .ForMember(dest => dest.FlagCode, opt => opt.MapFrom(src => src.Flagcode))
            .ForMember(dest => dest.FlagName, opt => opt.MapFrom(src => src.FlagcodeNavigation.Flagname))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Isdeleted))
            .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Flagvaluesmls));

        CreateMap<Flagvaluesml, FlagValueTranslationDto>()
            .ForMember(dest => dest.FlagValueId, opt => opt.MapFrom(src => src.Flagvalueid))
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.Languagecode))
            .ForMember(dest => dest.TranslatedValue, opt => opt.MapFrom(src => src.Translatedvalue));

        CreateMap<CreateFlagValueDto, Flagvalue>()
            .ForMember(dest => dest.Valueid, opt => opt.MapFrom(src => src.ValueId))
            .ForMember(dest => dest.Flagcode, opt => opt.MapFrom(src => src.FlagCode))
            .ForMember(dest => dest.Isdeleted, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.FlagcodeNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvaluesmls, opt => opt.Ignore());

        CreateMap<CreateFlagValueTranslationDto, Flagvaluesml>()
            .ForMember(dest => dest.Languagecode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Translatedvalue, opt => opt.MapFrom(src => src.TranslatedValue))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalueid, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalue, opt => opt.Ignore());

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

        // Master Menu mappings
        CreateMap<Mstmenu, MstMenuDto>()
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.Menuid))
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.Menuname))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.Menuurl))
            .ForMember(dest => dest.MenuIcon, opt => opt.MapFrom(src => src.Menuicon))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.Displayorder))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.Parentmenuid))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.Createdat.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => (int)src.Createdby))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.Updatedat.HasValue ? src.Updatedat.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updatedby.HasValue ? (int)src.Updatedby.Value : (int?)null));

        CreateMap<CreateMstMenuDto, Mstmenu>()
            .ForMember(dest => dest.Menuname, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.Menuurl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.Menuicon, opt => opt.MapFrom(src => src.MenuIcon))
            .ForMember(dest => dest.Displayorder, opt => opt.MapFrom(src => src.DisplayOrder))
            .ForMember(dest => dest.Parentmenuid, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Menuid, opt => opt.Ignore())
            .ForMember(dest => dest.Createdat, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.Createdby, opt => opt.MapFrom(src => 1)) // Default to system user
            .ForMember(dest => dest.Updatedat, opt => opt.Ignore())
            .ForMember(dest => dest.Updatedby, opt => opt.Ignore());

        CreateMap<UpdateMstMenuDto, Mstmenu>()
            .ForMember(dest => dest.Menuname, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.Menuurl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.Menuicon, opt => opt.MapFrom(src => src.MenuIcon))
            .ForMember(dest => dest.Displayorder, opt => opt.MapFrom(src => src.DisplayOrder))
            .ForMember(dest => dest.Parentmenuid, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Menuid, opt => opt.Ignore())
            .ForMember(dest => dest.Createdat, opt => opt.Ignore())
            .ForMember(dest => dest.Createdby, opt => opt.Ignore())
            .ForMember(dest => dest.Updatedat, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.Updatedby, opt => opt.MapFrom(src => 1)); // Default to system user

        // Master Role mappings
        CreateMap<Mstrole, MstRoleDto>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Roleid))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Rolename))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive));

        CreateMap<CreateMstRoleDto, Mstrole>()
            .ForMember(dest => dest.Rolename, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Roleid, opt => opt.Ignore());

        // Location mappings (full CRUD operations)
        CreateMap<Locationstate, LocationStateDto>()
            .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.Stateid))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.Statenode)) // Using Statenode as name
            .ForMember(dest => dest.StateCode, opt => opt.MapFrom(src => src.Statecode))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive));
        
        CreateMap<CreateLocationStateDto, Locationstate>()
            .ForMember(dest => dest.Statenode, opt => opt.MapFrom(src => src.StateName))
            .ForMember(dest => dest.Statecode, opt => opt.MapFrom(src => src.StateCode))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Stateid, opt => opt.Ignore());
        
        CreateMap<UpdateLocationStateDto, Locationstate>()
            .ForMember(dest => dest.Statenode, opt => opt.MapFrom(src => src.StateName))
            .ForMember(dest => dest.Statecode, opt => opt.MapFrom(src => src.StateCode))
            .ForMember(dest => dest.Stateid, opt => opt.Ignore())
            .ForMember(dest => dest.Isactive, opt => opt.Ignore());

        CreateMap<Locationdistrict, LocationDistrictDto>()
            .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.Districtid))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.Districtname))
            .ForMember(dest => dest.DistrictCode, opt => opt.MapFrom(src => src.Districtcode))
            .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.Stateid))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive));
        
        CreateMap<CreateLocationDistrictDto, Locationdistrict>()
            .ForMember(dest => dest.Districtname, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.Districtcode, opt => opt.MapFrom(src => src.DistrictCode))
            .ForMember(dest => dest.Stateid, opt => opt.MapFrom(src => src.StateId))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Districtid, opt => opt.Ignore());
        
        CreateMap<UpdateLocationDistrictDto, Locationdistrict>()
            .ForMember(dest => dest.Districtname, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.Districtcode, opt => opt.MapFrom(src => src.DistrictCode))
            .ForMember(dest => dest.Stateid, opt => opt.MapFrom(src => src.StateId))
            .ForMember(dest => dest.Districtid, opt => opt.Ignore())
            .ForMember(dest => dest.Isactive, opt => opt.Ignore());

        CreateMap<Locationblock, LocationBlockDto>()
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.Blockid))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Blockname))
            .ForMember(dest => dest.BlockCode, opt => opt.MapFrom(src => src.Blockcode))
            .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.Districtid))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Isactive));
        
        CreateMap<CreateLocationBlockDto, Locationblock>()
            .ForMember(dest => dest.Blockname, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.Blockcode, opt => opt.MapFrom(src => src.BlockCode))
            .ForMember(dest => dest.Districtid, opt => opt.MapFrom(src => src.DistrictId))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Blockid, opt => opt.Ignore());
        
        CreateMap<UpdateLocationBlockDto, Locationblock>()
            .ForMember(dest => dest.Blockname, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.Blockcode, opt => opt.MapFrom(src => src.BlockCode))
            .ForMember(dest => dest.Districtid, opt => opt.MapFrom(src => src.DistrictId))
            .ForMember(dest => dest.Blockid, opt => opt.Ignore())
            .ForMember(dest => dest.Isactive, opt => opt.Ignore());

        CreateMap<Locationgp, LocationGpDto>()
            .ForMember(dest => dest.GpId, opt => opt.MapFrom(src => src.Villageid)) // Using Villageid as GpId
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.Villagename)) // Using Villagename as GpName
            .ForMember(dest => dest.GpCode, opt => opt.MapFrom(src => src.Villagecode)) // Using Villagecode as GpCode
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.Blockid))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)); // Default to active since no IsActive field
        
        CreateMap<CreateLocationGpDto, Locationgp>()
            .ForMember(dest => dest.Villagename, opt => opt.MapFrom(src => src.GpName))
            .ForMember(dest => dest.Villagecode, opt => opt.MapFrom(src => src.GpCode))
            .ForMember(dest => dest.Blockid, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.Isactive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Villageid, opt => opt.Ignore());
        
        CreateMap<UpdateLocationGpDto, Locationgp>()
            .ForMember(dest => dest.Villagename, opt => opt.MapFrom(src => src.GpName))
            .ForMember(dest => dest.Villagecode, opt => opt.MapFrom(src => src.GpCode))
            .ForMember(dest => dest.Blockid, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.Villageid, opt => opt.Ignore());

        // ML Table mappings for translations
        CreateMap<LocationStateTranslationDto, Locationstatesml>()
            .ForMember(dest => dest.Languagecode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Statename, opt => opt.MapFrom(src => src.StateName))
            .ForMember(dest => dest.Statetranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.Stateid, opt => opt.Ignore())
            .ForMember(dest => dest.State, opt => opt.Ignore());

        CreateMap<Locationstatesml, LocationStateTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.Languagecode))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.Statename));

        CreateMap<LocationDistrictTranslationDto, Locationdistrictsml>()
            .ForMember(dest => dest.Languagecode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Districtname, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.Districttranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.Districtid, opt => opt.Ignore())
            .ForMember(dest => dest.Stateid, opt => opt.Ignore())
            .ForMember(dest => dest.District, opt => opt.Ignore());

        CreateMap<Locationdistrictsml, LocationDistrictTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.Languagecode))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.Districtname));

        CreateMap<LocationBlockTranslationDto, Locationblocksml>()
            .ForMember(dest => dest.Languagecode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Blockname, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.Blocktranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.Blockid, opt => opt.Ignore())
            .ForMember(dest => dest.Districtid, opt => opt.Ignore())
            .ForMember(dest => dest.Stateid, opt => opt.Ignore())
            .ForMember(dest => dest.Block, opt => opt.Ignore());

        CreateMap<Locationblocksml, LocationBlockTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.Languagecode))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Blockname));

        CreateMap<LocationGpTranslationDto, Locationgpml>()
            .ForMember(dest => dest.Languagecode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Villagename, opt => opt.MapFrom(src => src.GpName))
            .ForMember(dest => dest.Villagetranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.Villageid, opt => opt.Ignore())
            .ForMember(dest => dest.Blockid, opt => opt.Ignore())
            .ForMember(dest => dest.Districtid, opt => opt.Ignore())
            .ForMember(dest => dest.Stateid, opt => opt.Ignore())
            .ForMember(dest => dest.Village, opt => opt.Ignore());

        CreateMap<Locationgpml, LocationGpTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.Languagecode))
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.Villagename));

        // Flag Value ML mappings
        CreateMap<Flagvaluesml, FlagValueMlDto>()
            .ForMember(dest => dest.FlagValueId, opt => opt.MapFrom(src => src.Flagvalueid))
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.Languagecode))
            .ForMember(dest => dest.TranslatedValue, opt => opt.MapFrom(src => src.Translatedvalue))
            .ForMember(dest => dest.FlagValueOriginal, opt => opt.MapFrom(src => src.Flagvalue != null ? src.Flagvalue.Value : string.Empty))
            .ForMember(dest => dest.FlagCode, opt => opt.MapFrom(src => src.Flagvalue != null ? (int?)src.Flagvalue.Flagcode : null))
            .ForMember(dest => dest.ValueId, opt => opt.MapFrom(src => src.Flagvalue != null ? (int?)src.Flagvalue.Valueid : null));

        CreateMap<CreateFlagValueMlDto, Flagvaluesml>()
            .ForMember(dest => dest.Flagvalueid, opt => opt.MapFrom(src => src.FlagValueId))
            .ForMember(dest => dest.Languagecode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Translatedvalue, opt => opt.MapFrom(src => src.TranslatedValue))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalue, opt => opt.Ignore());

        CreateMap<UpdateFlagValueMlDto, Flagvaluesml>()
            .ForMember(dest => dest.Translatedvalue, opt => opt.MapFrom(src => src.TranslatedValue))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalueid, opt => opt.Ignore())
            .ForMember(dest => dest.Languagecode, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalue, opt => opt.Ignore());
    }
}
