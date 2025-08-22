using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces
{
    /// <summary>
    /// Service interface for TblComman operations
    /// </summary>
    public interface ITblCommanService
    {
        /// <summary>
        /// Get all TblComman records
        /// </summary>
        /// <returns>List of TblCommanDto</returns>
        Task<List<TblCommanDto>> GetAllAsync();

        /// <summary>
        /// Get TblComman by ID
        /// </summary>
        /// <param name="id">TblComman ID</param>
        /// <returns>TblCommanDto or null if not found</returns>
        Task<TblCommanDto?> GetByIdAsync(int id);

        /// <summary>
        /// Create new TblComman
        /// </summary>
        /// <param name="createDto">Create DTO</param>
        /// <param name="createdBy">User creating the record</param>
        /// <returns>Created TblCommanDto</returns>
        Task<TblCommanDto> CreateAsync(CreateTblCommanDto createDto, string createdBy);

        /// <summary>
        /// Update existing TblComman
        /// </summary>
        /// <param name="updateDto">Update DTO</param>
        /// <param name="updatedBy">User updating the record</param>
        /// <returns>Updated TblCommanDto or null if not found</returns>
        Task<TblCommanDto?> UpdateAsync(UpdateTblCommanDto updateDto, string updatedBy);

        /// <summary>
        /// Delete TblComman (soft delete by setting IsActive = false)
        /// </summary>
        /// <param name="id">TblComman ID</param>
        /// <param name="deletedBy">User deleting the record</param>
        /// <returns>True if deleted successfully, false if not found</returns>
        Task<bool> DeleteAsync(int id, string deletedBy);

        /// <summary>
        /// Check if TblComman exists
        /// </summary>
        /// <param name="id">TblComman ID</param>
        /// <returns>True if exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id);

        /// <summary>
        /// Get active TblComman records only
        /// </summary>
        /// <returns>List of active TblCommanDto</returns>
        Task<List<TblCommanDto>> GetActiveAsync();
    }
}
