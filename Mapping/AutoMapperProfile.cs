using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Data;
using ChildCreches.Models;

namespace ChildCreches.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Location State mappings
        CreateMap<LocationState, LocationStateDto>();
        CreateMap<CreateLocationStateDto, LocationState>()
            .ForMember(dest => dest.StateId, opt => opt.Ignore());
        CreateMap<LocationStateTranslationDto, LocationStatesMl>();
        CreateMap<LocationStatesMl, LocationStateTranslationDto>();

        // Location District mappings
        CreateMap<LocationDistrict, LocationDistrictDto>();
        CreateMap<CreateLocationDistrictDto, LocationDistrict>();
        CreateMap<LocationDistrictTranslationDto, LocationDistrictsMl>();
        CreateMap<LocationDistrictsMl, LocationDistrictTranslationDto>();

        // Location Block mappings
        CreateMap<LocationBlock, LocationBlockDto>();
        CreateMap<CreateLocationBlockDto, LocationBlock>();
        CreateMap<LocationBlockTranslationDto, LocationBlocksMl>();
        CreateMap<LocationBlocksMl, LocationBlockTranslationDto>();

        // Location GP mappings
        CreateMap<LocationGp, LocationGpDto>();
        CreateMap<CreateLocationGpDto, LocationGp>();
        CreateMap<LocationGpTranslationDto, LocationGpMl>();
        CreateMap<LocationGpMl, LocationGpTranslationDto>();

        // Partner mappings
        CreateMap<TblPatnerOrganitation, PartnerDto>();
        CreateMap<CreatePartnerDto, TblPatnerOrganitation>();
        CreateMap<UpdatePartnerDto, TblPatnerOrganitation>();

        // Location Village mappings
        CreateMap<LocationVillage, LocationVillageDto>();
        CreateMap<CreateLocationVillageDto, LocationVillage>();
        CreateMap<UpdateLocationVillageDto, LocationVillage>();
        CreateMap<LocationVillageTranslationDto, LocationVillageMl>();
        CreateMap<LocationVillageMl, LocationVillageTranslationDto>();

        // Basic User mappings
        CreateMap<TblUser, UserDto>()
            .ForMember(dest => dest.PatnerId, opt => opt.MapFrom(src => src.PatnerId ?? 0))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId ?? 0))
            .ForMember(dest => dest.IsEmailVerified, opt => opt.MapFrom(src => src.IsEmailVerified ?? false))
            .ForMember(dest => dest.IsMobileVerfied, opt => opt.MapFrom(src => src.IsMobileVerfied ?? false))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt.HasValue ? src.CreatedAt.Value.ToDateTime(TimeOnly.MinValue) : DateTime.MinValue))
            .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null));
        CreateMap<CreateUserDto, TblUser>()
            .ForMember(dest => dest.PatnerId, opt => opt.MapFrom(src => (int)src.PatnerId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => (int)src.RoleId))
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Password will be handled separately
            .ForMember(dest => dest.Salt, opt => opt.Ignore()) // Salt will be handled separately
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.IsEmailVerified, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.IsMobileVerfied, opt => opt.MapFrom(src => false));
        CreateMap<UpdateUserDto, TblUser>()
            .ForMember(dest => dest.PatnerId, opt => opt.MapFrom(src => (int)src.PatnerId))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => (int)src.RoleId))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)))
            .ForMember(dest => dest.UserId, opt => opt.Ignore()) // Don't update the ID
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Don't update password
            .ForMember(dest => dest.Salt, opt => opt.Ignore()) // Don't update salt
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Don't update creation date
            .ForMember(dest => dest.Createdby, opt => opt.Ignore()) // Don't update creator
            .ForMember(dest => dest.IsEmailVerified, opt => opt.Ignore()) // Don't update email verification
            .ForMember(dest => dest.IsMobileVerfied, opt => opt.Ignore()); // Don't update mobile verification
        CreateMap<InitialRegistrationDto, TblUser>();

        // User API Response mapping (converts bool to int 0/1)
        CreateMap<UserDto, UserApiResponseDto>()
            .ForMember(dest => dest.IsEmailVerified, opt => opt.MapFrom(src => src.IsEmailVerified ? 1 : 0))
            .ForMember(dest => dest.IsMobileVerfied, opt => opt.MapFrom(src => src.IsMobileVerfied ? 1 : 0))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ? 1 : 0));

        // Basic Role mappings
        CreateMap<MstRole, RoleDto>();
        CreateMap<RoleDto, MstRole>();

        // MstRole mappings
        CreateMap<MstRole, MstRoleDto>();
        CreateMap<CreateMstRoleDto, MstRole>();
        CreateMap<UpdateMstRoleDto, MstRole>()
            .ForMember(dest => dest.RoleId, opt => opt.Ignore());

        // Basic Menu mappings
        CreateMap<MstMenu, MenuDto>();
        CreateMap<MenuDto, MstMenu>();

        // MstMenu mappings
        CreateMap<MstMenu, MstMenuDto>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt.HasValue ? src.CreatedAt.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null));
        CreateMap<CreateMstMenuDto, MstMenu>()
            .ForMember(dest => dest.MenuId, opt => opt.Ignore()) // Auto-generated by database
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)))
            .ForMember(dest => dest.Createdby, opt => opt.MapFrom(src => (decimal?)null)) // Set to null to avoid constraint issues
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));
        CreateMap<UpdateMstMenuDto, MstMenu>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)))
            .ForMember(dest => dest.MenuId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Createdby, opt => opt.Ignore());

        // Basic Pending Registration mappings
        CreateMap<TblPendingRegistration, InitialRegistrationDto>()
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.MobileNumber.ToString()));
        CreateMap<InitialRegistrationDto, TblPendingRegistration>()
            .ForMember(dest => dest.MobileNumber, opt => opt.Ignore());

        // Registration Status mapping
        CreateMap<TblPendingRegistration, RegistrationStatusDto>()
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.MobileNumber.ToString()));

        // Tbllabel mappings
        CreateMap<Tbllabel, TbllabelDto>();
        CreateMap<CreateTbllabelDto, Tbllabel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()); // Auto-generated by database sequence
        CreateMap<UpdateTbllabelDto, Tbllabel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()); // Don't update the ID

        CreateMap<TbllabelMaster, TbllabelMasterDto>();
        CreateMap<CreateTbllabelMasterDto, TbllabelMaster>()
            .ForMember(dest => dest.LabelMasterId, opt => opt.Ignore()); // Auto-generated by database
        CreateMap<UpdateTbllabelMasterDto, TbllabelMaster>()
            .ForMember(dest => dest.LabelMasterId, opt => opt.Ignore()); // Don't update the ID

        CreateMap<Tblusermastercache, UserMasterCacheDto>();

        // Household Registration mappings
        CreateMap<TblHouseholdRegistration, HouseholdRegistrationDto>();
        CreateMap<CreateHouseholdRegistrationDto, TblHouseholdRegistration>();
        CreateMap<UpdateHouseholdRegistrationDto, TblHouseholdRegistration>();

        // FlagValue mappings
        CreateMap<FlagValue, FlagValueDto>()
            .ForMember(dest => dest.FlagName, opt => opt.MapFrom(src => src.Flag.FlagName));
        CreateMap<CreateFlagValueDto, FlagValue>();
        CreateMap<UpdateFlagValueDto, FlagValue>();

        // Mstflag mappings
        CreateMap<Mstflag, FlagValueListDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.FlagValues));

        // MstFlag mappings
        CreateMap<Mstflag, MstFlagDto>()
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy.HasValue ? src.CreatedBy.Value.ToString() : null))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy.HasValue ? src.UpdatedBy.Value.ToString() : null));
        CreateMap<CreateMstFlagDto, Mstflag>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Auto-generated by database
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => (int?)null)) // Set to null to avoid constraint issues
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());
        CreateMap<UpdateMstFlagDto, Mstflag>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't update the ID
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (int?)null));
        CreateMap<Mstflag, MstFlagWithValuesDto>()
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy.HasValue ? src.CreatedBy.Value.ToString() : null))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy.HasValue ? src.UpdatedBy.Value.ToString() : null))
            .ForMember(dest => dest.FlagValues, opt => opt.MapFrom(src => src.FlagValues));

        // Add mapping from MstFlagDto to MstFlagWithValuesDto
        CreateMap<MstFlagDto, MstFlagWithValuesDto>()
            .ForMember(dest => dest.FlagValues, opt => opt.Ignore()); // FlagValues will be populated separately

        // Combined Flag mappings
        CreateMap<Mstflag, CombinedFlagDto>()
            .ForMember(dest => dest.FlagValues, opt => opt.MapFrom(src => src.FlagValues));
        CreateMap<CreateCombinedFlagDto, Mstflag>();
        CreateMap<UpdateCombinedFlagDto, Mstflag>();

        // CenterStructure mappings
        CreateMap<CenterStructure, CenterStructureDto>()
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State != null ? src.State.StateName : null))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.DistrictName : null))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Block != null ? src.Block.BlockName : null))
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.Gp != null ? src.Gp.GpName : null))
            .ForMember(dest => dest.VillageName, opt => opt.MapFrom(src => src.Village != null ? src.Village.VillageName : null))
            .ForMember(dest => dest.PartnerName, opt => opt.MapFrom(src => src.Partner != null ? src.Partner.PatnerName : null));
        CreateMap<CreateCenterStructureDto, CenterStructure>()
            .ForMember(dest => dest.CentreId, opt => opt.Ignore()) // Auto-generated by database
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)))
            .ForMember(dest => dest.LastUpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());
        CreateMap<UpdateCenterStructureDto, CenterStructure>()
            .ForMember(dest => dest.CentreId, opt => opt.Ignore()) // Don't update the ID
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't update creation date
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't update creator
            .ForMember(dest => dest.LastUpdatedDate, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)));
        CreateMap<CenterStructure, CenterStructureListDto>()
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State != null ? src.State.StateName : null))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.DistrictName : null))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Block != null ? src.Block.BlockName : null))
            .ForMember(dest => dest.VillageName, opt => opt.MapFrom(src => src.Village != null ? src.Village.VillageName : null));

        // TblUsersGeography mappings
        CreateMap<TblUsersGeography, TblUsersGeographyDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : null))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State != null ? src.State.StateName : null))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.DistrictName : null))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Block != null ? src.Block.BlockName : null))
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.Gp != null ? src.Gp.GpName : null))
            .ForMember(dest => dest.VillageName, opt => opt.MapFrom(src => src.Village != null ? src.Village.VillageName : null))
            .ForMember(dest => dest.CenterName, opt => opt.MapFrom(src => src.Center != null ? src.Center.CentreName : null))
            .ForMember(dest => dest.CenterCode, opt => opt.MapFrom(src => src.Center != null ? src.Center.CentreCode : null));
        CreateMap<CreateTblUsersGeographyDto, TblUsersGeography>()
            .ForMember(dest => dest.MappingId, opt => opt.Ignore()) // Auto-generated by database
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Set in service
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());
        CreateMap<UpdateTblUsersGeographyDto, TblUsersGeography>()
            .ForMember(dest => dest.MappingId, opt => opt.Ignore()) // Don't update the ID
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Don't update creation date
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't update creator
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)));
        CreateMap<TblUsersGeography, TblUsersGeographyListDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : null))
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State != null ? src.State.StateName : null))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.DistrictName : null))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Block != null ? src.Block.BlockName : null))
            .ForMember(dest => dest.GpName, opt => opt.MapFrom(src => src.Gp != null ? src.Gp.GpName : null))
            .ForMember(dest => dest.VillageName, opt => opt.MapFrom(src => src.Village != null ? src.Village.VillageName : null))
            .ForMember(dest => dest.CenterName, opt => opt.MapFrom(src => src.Center != null ? src.Center.CentreName : null))
            .ForMember(dest => dest.CenterCode, opt => opt.MapFrom(src => src.Center != null ? src.Center.CentreCode : null));
    }
}
