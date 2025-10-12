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
        CreateMap<TblPendingRegistration, InitialRegistrationDto>()
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.MobileNumber.ToString()));
        CreateMap<InitialRegistrationDto, TblPendingRegistration>()
            .ForMember(dest => dest.MobileNumber, opt => opt.Ignore());

        // Registration Status mapping
        CreateMap<TblPendingRegistration, RegistrationStatusDto>()
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.MobileNumber.ToString()));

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
            .ForMember(dest => dest.FlagName, opt => opt.MapFrom(src => src.Flag.FlagName));
        CreateMap<CreateFlagValueDto, FlagValue>();
        CreateMap<UpdateFlagValueDto, FlagValue>();

        // Mstflag mappings
        CreateMap<Mstflag, FlagValueListDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.FlagValues));

        // MstFlag mappings
        CreateMap<Mstflag, MstFlagDto>();
        CreateMap<CreateMstFlagDto, Mstflag>();
        CreateMap<UpdateMstFlagDto, Mstflag>();
        CreateMap<Mstflag, MstFlagWithValuesDto>()
            .ForMember(dest => dest.FlagValues, opt => opt.MapFrom(src => src.FlagValues));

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
        CreateMap<CreateCenterStructureDto, CenterStructure>();
        CreateMap<UpdateCenterStructureDto, CenterStructure>();
        CreateMap<CenterStructure, CenterStructureListDto>()
            .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State != null ? src.State.StateName : null))
            .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.DistrictName : null))
            .ForMember(dest => dest.BlockName, opt => opt.MapFrom(src => src.Block != null ? src.Block.BlockName : null))
            .ForMember(dest => dest.VillageName, opt => opt.MapFrom(src => src.Village != null ? src.Village.VillageName : null));
    }
}
