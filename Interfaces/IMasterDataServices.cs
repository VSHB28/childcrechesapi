using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IMstMenuservice
{
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetAllAsync();

 
    Task<ApiResponseDto<MstMenuDto>> GetByIdAsync(int id);

  
    Task<ApiResponseDto<MstMenuDto>> CreateAsync(CreateMstMenuDto createDto);

    Task<ApiResponseDto<MstMenuDto>> UpdateAsync(int id, UpdateMstMenuDto updateDto);

    Task<ApiResponseDto<bool>> DeleteAsync(int id);

    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetActiveMenuHierarchyAsync();

    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByParentIdAsync(int? ParentMenuId);

    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByRoleIdAsync(int RoleId);

    /// <summary>
    /// Get menu hierarchy for a specific user based on their roles
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByUserIdAsync(int UserId);

    Task<ApiResponseDto<bool>> AssignMenusToRoleAsync(List<CreateRoleMenuDto> assignments, int RoleId, decimal UserId);

    // Role-Menu Assignment methods
    Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetRoleMenuAssignmentsAsync(int RoleId);
    Task<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>> GetRoleMenuAssignmentsPaginatedAsync(int RoleId, PaginationDto pagination);
    Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetAllRoleMenuAssignmentsAsync();
    Task<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>> GetAllRoleMenuAssignmentsPaginatedAsync(PaginationDto pagination);
}


public interface IMstRoleservice
{

    Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetAllAsync();
    Task<ApiResponseDto<MstRoleDto>> GetByIdAsync(int id);

    Task<ApiResponseDto<MstRoleDto>> CreateAsync(CreateMstRoleDto createDto);


    Task<ApiResponseDto<MstRoleDto>> UpdateAsync(int id, UpdateMstRoleDto updateDto);

    Task<ApiResponseDto<bool>> DeleteAsync(int id);


    Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetActiveRolesAsync();

    Task<bool> IsRoleNameExistsAsync(string RoleName, int? excludeRoleId = null);
}


public interface ILocationService
{
    
    Task<ApiResponseDto<IEnumerable<LocationStateDto>>> GetStatesAsync();


    Task<ApiResponseDto<PaginatedResponseDto<LocationStateDto>>> GetStatesAsync(PaginationDto pagination);

 
    Task<ApiResponseDto<LocationStateDto>> GetStateByIdAsync(int id);


    Task<ApiResponseDto<LocationStateDto>> CreateStateAsync(CreateLocationStateDto createDto);


    Task<ApiResponseDto<LocationStateDto>> UpdateStateAsync(int id, UpdateLocationStateDto updateDto);


    Task<ApiResponseDto<bool>> DeleteStateAsync(int id);


    Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsAsync();

    Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsAsync(PaginationDto pagination);


    Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int StateId);


    Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int StateId, PaginationDto pagination);

 
    Task<ApiResponseDto<LocationDistrictDto>> GetDistrictByIdAsync(int id);


    Task<ApiResponseDto<LocationDistrictDto>> CreateDistrictAsync(CreateLocationDistrictDto createDto);

    Task<ApiResponseDto<LocationDistrictDto>> UpdateDistrictAsync(int id, UpdateLocationDistrictDto updateDto);


    Task<ApiResponseDto<bool>> DeleteDistrictAsync(int id);


    Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksAsync();

 
    Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksAsync(PaginationDto pagination);

 
    Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int DistrictId);


    Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int DistrictId, PaginationDto pagination);


    Task<ApiResponseDto<LocationBlockDto>> GetBlockByIdAsync(int id);

    Task<ApiResponseDto<LocationBlockDto>> CreateBlockAsync(CreateLocationBlockDto createDto);

  
    Task<ApiResponseDto<LocationBlockDto>> UpdateBlockAsync(int id, UpdateLocationBlockDto updateDto);

 
    Task<ApiResponseDto<bool>> DeleteBlockAsync(int id);

 
    Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsAsync();

 
    Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsAsync(PaginationDto pagination);

    Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsByBlockIdAsync(int BlockId);

    
    Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsByBlockIdAsync(int BlockId, PaginationDto pagination);

   
    Task<ApiResponseDto<LocationGpDto>> GetGpByIdAsync(int id);

  
    Task<ApiResponseDto<LocationGpDto>> CreateGpAsync(CreateLocationGpDto createDto);

    Task<ApiResponseDto<LocationGpDto>> UpdateGpAsync(int id, UpdateLocationGpDto updateDto);

    Task<ApiResponseDto<bool>> DeleteGpAsync(int id);

   
    Task<ApiResponseDto<IEnumerable<LocationVillageDto>>> GetVillagesAsync();

    Task<ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>> GetVillagesAsync(PaginationDto pagination);

    Task<ApiResponseDto<IEnumerable<LocationVillageDto>>> GetVillagesByGpIdAsync(int GpId);

   
    Task<ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>> GetVillagesByGpIdAsync(int GpId, PaginationDto pagination);

    
    Task<ApiResponseDto<LocationVillageDto>> GetVillageByIdAsync(int id);

    Task<ApiResponseDto<LocationVillageDto>> CreateVillageAsync(CreateLocationVillageDto createDto);

  
    Task<ApiResponseDto<LocationVillageDto>> UpdateVillageAsync(int id, UpdateLocationVillageDto updateDto);

    Task<ApiResponseDto<bool>> DeleteVillageAsync(int id);

    Task<ApiResponseDto<LocationStateMLDto>> CreateStateMLAsync(LocationStateMLDto createDto);
    Task<ApiResponseDto<LocationStateMLDto>> UpdateStateMLAsync(int id, updateLocationStateMLDto createDto);
    Task<ApiResponseDto<LocationStateMLDto>> deleteStateMLAsync(int id, deleteLocationStateMLDto createDto);
    Task<ApiResponseDto<IEnumerable<LocationStateMLDto>>> GetAllStatesMLAsync();
    Task<ApiResponseDto<LocationStateMLDto>> GetStateMLByIdAsync(int id);

    Task<ApiResponseDto<LocationDistrictMLDto>> CreateDistrictMLAsync(LocationDistrictMLDto createDto);
    Task<ApiResponseDto<LocationDistrictMLDto>> UpdateDistrictMLAsync(int id, updateLocationDistrictMLDto updateDto);
    Task<ApiResponseDto<LocationDistrictMLDto>> DeleteDistrictMLAsync(int id, deleteLocationDistrictMLDto updateDto);
    Task<ApiResponseDto<IEnumerable<LocationDistrictMLDto>>> GetAllDistrictsMLAsync();
    Task<ApiResponseDto<LocationDistrictMLDto>> GetDistrictMLByIdAsync(int id);

    Task<ApiResponseDto<LocationBlockMLDto>> CreateBlockMLAsync(LocationBlockMLDto createDto);
    Task<ApiResponseDto<LocationBlockMLDto>> UpdateBlockMLAsync(int id, updateLocationBlockMLDto updateDto);
    Task<ApiResponseDto<LocationBlockMLDto>> DeleteBlockMLAsync(int id, deleteLocationBlockMLDto updateDto);
    Task<ApiResponseDto<IEnumerable<LocationBlockMLDto>>> GetAllBlocksMLAsync();
    Task<ApiResponseDto<LocationBlockMLDto>> GetBlockMLByIdAsync(int id);

    Task<ApiResponseDto<LocationGpMLDto>> CreateGPMLAsync(LocationGpMLDto createDto);
    Task<ApiResponseDto<LocationGpMLDto>> UpdateGpMLAsync(int id, updateLocationGpMLDto updateDto);
    Task<ApiResponseDto<LocationGpMLDto>> DeleteGpMLAsync(int id, deleteLocationGpMLDto updateDto);
    Task<ApiResponseDto<IEnumerable<LocationGpMLDto>>> GetAllGpMLAsync();
    Task<ApiResponseDto<LocationGpMLDto>> GetGpMLByIdAsync(int id);

    Task<ApiResponseDto<LocationVillageMLDto>> CreateVillageMLAsync(LocationVillageMLDto createDto);
    Task<ApiResponseDto<LocationVillageMLDto>> UpdateVillageMLAsync(int id, updateLocationVillageMLDto updateDto);
    Task<ApiResponseDto<LocationVillageMLDto>> DeleteVillageMLAsync(int id, deleteLocationVillageMLDto updateDto);
    Task<ApiResponseDto<IEnumerable<LocationVillageMLDto>>> GetAllVillageMLAsync();
    Task<ApiResponseDto<LocationVillageMLDto>> GetVillageMLByIdAsync(int id);
}
