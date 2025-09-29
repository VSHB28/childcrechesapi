using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // User mappings
        CreateMap<TblUser, UserDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.PatnerId, opt => opt.MapFrom(src => src.PatnerId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.IsEmailVerified, opt => opt.MapFrom(src => src.IsEmailVerified))
            .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber))
            .ForMember(dest => dest.IsMobileVerfied, opt => opt.MapFrom(src => src.IsMobileVerfied))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => src.CreatedAt.HasValue ? src.CreatedAt.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null))
            .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null));

        CreateMap<CreateUserDto, TblUser>()
            .ForMember(dest => dest.PatnerId, opt => opt.MapFrom(src => src.PatnerId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber))
            .ForMember(dest => dest.IsEmailVerified, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.IsMobileVerfied, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => 1)) // Default to admin user ID
            .ForMember(dest => dest.IsOtpUsed, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Salt, opt => opt.Ignore());

        CreateMap<UpdateUserDto, TblUser>()
            .ForMember(dest => dest.PatnerId, opt => opt.MapFrom(src => src.PatnerId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => 1)) // Default to admin user ID
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Salt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore());

        // Role mappings
        CreateMap<MstRole, RoleDto>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<CreateRoleDto, MstRole>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.RoleId, opt => opt.Ignore());

        CreateMap<UpdateRoleDto, MstRole>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.RoleId, opt => opt.Ignore());

        // Menu mappings
        CreateMap<MstMenu, MenuDto>()
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.MenuId))
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.MenuOrder, opt => opt.MapFrom(src => src.DisplayOrder))
            .ForMember(dest => dest.IconClass, opt => opt.MapFrom(src => src.MenuIcon))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<CreateMenuDto, MstMenu>()
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.MenuOrder))
            .ForMember(dest => dest.MenuIcon, opt => opt.MapFrom(src => src.IconClass))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.MenuId, opt => opt.Ignore());

        CreateMap<UpdateMenuDto, MstMenu>()
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.MenuOrder))
            .ForMember(dest => dest.MenuIcon, opt => opt.MapFrom(src => src.IconClass))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.MenuId, opt => opt.Ignore());

        // RoleMenu mappings
        CreateMap<TblRoleMenu, RoleMenuDto>()
            .ForMember(dest => dest.RoleMenuId, opt => opt.MapFrom(src => src.RoleMenuId))
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.MenuId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.CanView, opt => opt.MapFrom(src => src.CanView))
            .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
            .ForMember(dest => dest.CanEdit, opt => opt.MapFrom(src => src.CanEdit))
            .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)); // Default since TblRoleMenu doesn't have IsActive

        CreateMap<CreateRoleMenuDto, TblRoleMenu>()
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.MenuId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.CanView, opt => opt.MapFrom(src => src.CanView))
            .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
            .ForMember(dest => dest.CanEdit, opt => opt.MapFrom(src => src.CanEdit))
            .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete))
            .ForMember(dest => dest.RoleMenuId, opt => opt.Ignore());

        CreateMap<UpdateRoleMenuDto, TblRoleMenu>()
            .ForMember(dest => dest.CanView, opt => opt.MapFrom(src => src.CanView))
            .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
            .ForMember(dest => dest.CanEdit, opt => opt.MapFrom(src => src.CanEdit))
            .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete))
            .ForMember(dest => dest.RoleMenuId, opt => opt.Ignore())
            .ForMember(dest => dest.MenuId, opt => opt.Ignore())
            .ForMember(dest => dest.RoleId, opt => opt.Ignore());

        // Flag Value mappings
        CreateMap<Flagvalue, FlagValueDto>()
            .ForMember(dest => dest.ValueId, opt => opt.MapFrom(src => src.Valueid))
            .ForMember(dest => dest.FlagCode, opt => opt.MapFrom(src => src.Flagcode))
            .ForMember(dest => dest.FlagName, opt => opt.MapFrom(src => src.FlagcodeNavigation.Flagname))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Isdeleted))
            .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Flagvaluesmls));

        CreateMap<Flagvaluesml, FlagValueTranslationDto>()
            .ForMember(dest => dest.FlagValueId, opt => opt.MapFrom(src => src.Flagvalueid))
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.TranslatedValue, opt => opt.MapFrom(src => src.Translatedvalue));

        CreateMap<CreateFlagValueDto, Flagvalue>()
            .ForMember(dest => dest.Valueid, opt => opt.MapFrom(src => src.ValueId))
            .ForMember(dest => dest.Flagcode, opt => opt.MapFrom(src => src.FlagCode))
            .ForMember(dest => dest.Isdeleted, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.FlagcodeNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvaluesmls, opt => opt.Ignore());

        CreateMap<CreateFlagValueTranslationDto, Flagvaluesml>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Translatedvalue, opt => opt.MapFrom(src => src.TranslatedValue))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalueid, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalue, opt => opt.Ignore());

        // Pending Registration mappings
        CreateMap<TblPendingRegistrationId, RegistrationStatusDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.MobileNumber))
            .ForMember(dest => dest.IsEmailValidated, opt => opt.MapFrom(src => src.OtpEmail == null))
            .ForMember(dest => dest.IsMobileValidated, opt => opt.MapFrom(src => src.OtpMobile == null))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt.HasValue ? src.CreatedAt.Value.ToDateTime(TimeOnly.MinValue) : DateTime.UtcNow))
            .ForMember(dest => dest.ExpiresAt, opt => opt.MapFrom(src => (src.CreatedAt.HasValue ? src.CreatedAt.Value.ToDateTime(TimeOnly.MinValue) : DateTime.UtcNow).AddMinutes(10)));

        CreateMap<InitialRegistrationDto, TblPendingRegistrationId>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.PhoneNumber))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.PendingRegistrationId, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Salt, opt => opt.Ignore())
            .ForMember(dest => dest.OtpEmail, opt => opt.Ignore())
            .ForMember(dest => dest.OtpMobile, opt => opt.Ignore());

        // Master Menu mappings
        CreateMap<MstMenu, MstMenuDto>()
            .ForMember(dest => dest.MenuId, opt => opt.MapFrom(src => src.MenuId))
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.MenuIcon, opt => opt.MapFrom(src => src.MenuIcon))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt.HasValue ? src.CreatedAt.Value.ToDateTime(TimeOnly.MinValue) : DateTime.UtcNow))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => (int)src.CreatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy.HasValue ? (int)src.UpdatedBy.Value : (int?)null));

        CreateMap<CreateMstMenuDto, MstMenu>()
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.MenuIcon, opt => opt.MapFrom(src => src.MenuIcon))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.MenuId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => 1)) // Default to system user
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        CreateMap<UpdateMstMenuDto, MstMenu>()
            .ForMember(dest => dest.MenuName, opt => opt.MapFrom(src => src.MenuName))
            .ForMember(dest => dest.MenuUrl, opt => opt.MapFrom(src => src.MenuUrl))
            .ForMember(dest => dest.MenuIcon, opt => opt.MapFrom(src => src.MenuIcon))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder))
            .ForMember(dest => dest.ParentMenuId, opt => opt.MapFrom(src => src.ParentMenuId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.MenuId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => 1)); // Default to system user

        // Master Role mappings
        CreateMap<MstRole, MstRoleDto>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<CreateMstRoleDto, MstRole>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.RoleId, opt => opt.Ignore());

        // Location mappings (full CRUD operations)
        CreateMap<LocationState, LocationStateDto>()
            .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.StateId))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StateName)) // Using StateName as name
            .ForMember(dest => dest.StateCode, opt => opt.MapFrom(src => src.StateCode))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));
        
        CreateMap<CreateLocationStateDto, LocationState>()
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StateName))
            .ForMember(dest => dest.StateCode, opt => opt.MapFrom(src => src.StateCode))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.StateId, opt => opt.Ignore());
        
        CreateMap<UpdateLocationStateDto, LocationState>()
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StateName))
            .ForMember(dest => dest.StateCode, opt => opt.MapFrom(src => src.StateCode))
            .ForMember(dest => dest.StateId, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());

        CreateMap<LocationDistrict, LocationDistrictDto>()
            .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.DistrictCode, opt => opt.MapFrom(src => src.DistrictCode))
            .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.StateId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));
        
        CreateMap<CreateLocationDistrictDto, LocationDistrict>()
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.DistrictCode, opt => opt.MapFrom(src => src.DistrictCode))
            .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.StateId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.DistrictId, opt => opt.Ignore());
        
        CreateMap<UpdateLocationDistrictDto, LocationDistrict>()
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.DistrictCode, opt => opt.MapFrom(src => src.DistrictCode))
            .ForMember(dest => dest.StateId, opt => opt.MapFrom(src => src.StateId))
            .ForMember(dest => dest.DistrictId, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());

        CreateMap<LocationBlock, LocationBlockDto>()
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.BlockCode, opt => opt.MapFrom(src => src.BlockCode))
            .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));
        
        CreateMap<CreateLocationBlockDto, LocationBlock>()
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.BlockCode, opt => opt.MapFrom(src => src.BlockCode))
            .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.BlockId, opt => opt.Ignore());
        
        CreateMap<UpdateLocationBlockDto, LocationBlock>()
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.BlockCode, opt => opt.MapFrom(src => src.BlockCode))
            .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
            .ForMember(dest => dest.BlockId, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());

        CreateMap<LocationGp, LocationGpDto>()
            .ForMember(dest => dest.VillageId, opt => opt.MapFrom(src => src.VillageId)) // Using VillageId as VillageId
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.GpName)) // Using GpName as GpName
            .ForMember(dest => dest.GpCode, opt => opt.MapFrom(src => src.GpCode)) // Using GpCode as GpCode
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)); // Default to active since no IsActive field
        
        CreateMap<CreateLocationGpDto, LocationGp>()
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.GpName))
            .ForMember(dest => dest.GpCode, opt => opt.MapFrom(src => src.GpCode))
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.VillageId, opt => opt.Ignore());
        
        CreateMap<UpdateLocationGpDto, LocationGp>()
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.GpName))
            .ForMember(dest => dest.GpCode, opt => opt.MapFrom(src => src.GpCode))
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.VillageId, opt => opt.Ignore());

        // ML Table mappings for translations
        CreateMap<LocationStateTranslationDto, LocationStatesMl>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StateName))
            .ForMember(dest => dest.Statetranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.StateId, opt => opt.Ignore())
            .ForMember(dest => dest.State, opt => opt.Ignore());

        CreateMap<LocationStatesMl, LocationStateTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StateName));

        CreateMap<LocationDistrictTranslationDto, LocationDistrictsMl>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.DistrictName))
            .ForMember(dest => dest.Districttranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.DistrictId, opt => opt.Ignore())
            .ForMember(dest => dest.StateId, opt => opt.Ignore())
            .ForMember(dest => dest.District, opt => opt.Ignore());

        CreateMap<LocationDistrictsMl, LocationDistrictTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.DistrictName));

        CreateMap<LocationBlockTranslationDto, LocationBlocksMl>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.BlockName))
            .ForMember(dest => dest.Blocktranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.BlockId, opt => opt.Ignore())
            .ForMember(dest => dest.DistrictId, opt => opt.Ignore())
            .ForMember(dest => dest.Block, opt => opt.Ignore());

        CreateMap<LocationBlocksMl, LocationBlockTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.BlockName));

        CreateMap<LocationGpTranslationDto, LocationGpMl>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.GpName))
            .ForMember(dest => dest.Gptranslationid, opt => opt.Ignore())
            .ForMember(dest => dest.VillageId, opt => opt.Ignore())
            .ForMember(dest => dest.BlockId, opt => opt.Ignore())
            .ForMember(dest => dest.Block, opt => opt.Ignore())
            .ForMember(dest => dest.Gp, opt => opt.Ignore());

        CreateMap<LocationGpMl, LocationGpTranslationDto>()
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.GpName));

        // Flag Value ML mappings
        CreateMap<Flagvaluesml, FlagValueMlDto>()
            .ForMember(dest => dest.FlagValueId, opt => opt.MapFrom(src => src.Flagvalueid))
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.TranslatedValue, opt => opt.MapFrom(src => src.Translatedvalue))
            .ForMember(dest => dest.FlagValueOriginal, opt => opt.MapFrom(src => src.Flagvalue != null ? src.Flagvalue.Value : string.Empty))
            .ForMember(dest => dest.FlagCode, opt => opt.MapFrom(src => src.Flagvalue != null ? (int?)src.Flagvalue.Flagcode : null))
            .ForMember(dest => dest.ValueId, opt => opt.MapFrom(src => src.Flagvalue != null ? (int?)src.Flagvalue.Valueid : null));

        CreateMap<CreateFlagValueMlDto, Flagvaluesml>()
            .ForMember(dest => dest.Flagvalueid, opt => opt.MapFrom(src => src.FlagValueId))
            .ForMember(dest => dest.LanguageCode, opt => opt.MapFrom(src => src.LanguageCode))
            .ForMember(dest => dest.Translatedvalue, opt => opt.MapFrom(src => src.TranslatedValue))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalue, opt => opt.Ignore());

        CreateMap<UpdateFlagValueMlDto, Flagvaluesml>()
            .ForMember(dest => dest.Translatedvalue, opt => opt.MapFrom(src => src.TranslatedValue))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalueid, opt => opt.Ignore())
            .ForMember(dest => dest.LanguageCode, opt => opt.Ignore())
            .ForMember(dest => dest.Flagvalue, opt => opt.Ignore());
    }
}
