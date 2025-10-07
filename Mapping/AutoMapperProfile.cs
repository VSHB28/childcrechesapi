using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Models;

namespace ChildCreches.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Location State mappings
        CreateMap<LocationState, LocationStateDto>();
        CreateMap<CreateLocationStateDto, LocationState>();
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

        // Basic User mappings
        CreateMap<TblUser, UserDto>();
        CreateMap<InitialRegistrationDto, TblUser>();

        // Basic Role mappings
        CreateMap<MstRole, RoleDto>();
        CreateMap<RoleDto, MstRole>();

        // Basic Menu mappings
        CreateMap<MstMenu, MenuDto>();
        CreateMap<MenuDto, MstMenu>();

        // Basic Pending Registration mappings
        CreateMap<TblPendingRegistration, InitialRegistrationDto>();
        CreateMap<InitialRegistrationDto, TblPendingRegistration>();

        // Tbllabel mappings
        CreateMap<Tbllabel, TbllabelDto>();
        CreateMap<CreateTbllabelDto, Tbllabel>();
        CreateMap<UpdateTbllabelDto, Tbllabel>();

        CreateMap<TbllabelMaster, TbllabelMasterDto>();
        CreateMap<CreateTbllabelMasterDto, TbllabelMaster>();
        CreateMap<UpdateTbllabelMasterDto, TbllabelMaster>();

        CreateMap<Tblusermastercache, UserMasterCacheDto>();

        // FlagValue mappings
        CreateMap<FlagValue, FlagValueDto>()
            .ForMember(dest => dest.FlagName, opt => opt.MapFrom(src => src.FlagCodeNavigation.FlagName))
            .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.FlagValueMls));
        CreateMap<CreateFlagValueDto, FlagValue>();
        CreateMap<UpdateFlagValueDto, FlagValue>();

        // FlagValueMl mappings
        CreateMap<FlagValueMl, FlagValueMlDto>();
        CreateMap<CreateFlagValueMlDto, FlagValueMl>();
        CreateMap<UpdateFlagValueMlDto, FlagValueMl>();

        // Mstflag mappings
        CreateMap<Mstflag, FlagValueListDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.FlagValues));
    }
}
