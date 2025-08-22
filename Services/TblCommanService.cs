using AutoMapper;
using ChildApp_BRD.Data;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Services
{
    /// <summary>
    /// Service implementation for TblComman operations
    /// </summary>
    public class TblCommanService : ITblCommanService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public TblCommanService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all TblComman records
        /// </summary>
        public async Task<List<TblCommanDto>> GetAllAsync()
        {
            var entities = await _context.TblCommen
                .OrderBy(x => x.Name)
                .ToListAsync();

            return _mapper.Map<List<TblCommanDto>>(entities);
        }

        /// <summary>
        /// Get TblComman by ID
        /// </summary>
        public async Task<TblCommanDto?> GetByIdAsync(int id)
        {
            var entity = await _context.TblCommen
                .FirstOrDefaultAsync(x => x.Id == id);

            return entity == null ? null : _mapper.Map<TblCommanDto>(entity);
        }

        /// <summary>
        /// Create new TblComman
        /// </summary>
        public async Task<TblCommanDto> CreateAsync(CreateTblCommanDto createDto, string createdBy)
        {
            var entity = _mapper.Map<TblComman>(createDto);

            // Set audit fields
            //entity.CreatedBy = createdBy;
            //entity.CreatedOn = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            //entity.UpdatedBy = createdBy;
            //entity.UpdatedOn = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

            //entity.CreatedBy = createdBy;
            ///entity.CreatedOn = DateTime.UtcNow;
            // entity.UpdatedBy = createdBy;
            //entity.UpdatedOn = DateTime.UtcNow;

            _context.TblCommen.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<TblCommanDto>(entity);
        }

        /// <summary>
        /// Update existing TblComman
        /// </summary>
        public async Task<TblCommanDto?> UpdateAsync(UpdateTblCommanDto updateDto, string updatedBy)
        {
            var entity = await _context.TblCommen
                .FirstOrDefaultAsync(x => x.Id == updateDto.Id);

            if (entity == null)
                return null;

            // Map the update data
            _mapper.Map(updateDto, entity);

            // Update audit fields
            entity.UpdatedBy = updatedBy;
            entity.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return _mapper.Map<TblCommanDto>(entity);
        }

        /// <summary>
        /// Delete TblComman (soft delete)
        /// </summary>
        public async Task<bool> DeleteAsync(int id, string deletedBy)
        {
            var entity = await _context.TblCommen
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return false;

            // Soft delete
            entity.IsActive = false;
            entity.UpdatedBy = deletedBy;
            entity.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Check if TblComman exists
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.TblCommen
                .AnyAsync(x => x.Id == id);
        }

        /// <summary>
        /// Get active TblComman records only
        /// </summary>
        public async Task<List<TblCommanDto>> GetActiveAsync()
        {
            var entities = await _context.TblCommen
                .Where(x => x.IsActive == true)
                .OrderBy(x => x.Name)
                .ToListAsync();

            return _mapper.Map<List<TblCommanDto>>(entities);
        }
    }
}
