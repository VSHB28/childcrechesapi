using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Services;

public class PartnerService : BaseService<TblPatnerOrganitation, PartnerDto, CreatePartnerDto, UpdatePartnerDto>, IPartnerService
{
    public PartnerService(IGenericRepository<TblPatnerOrganitation> repository, IMapper mapper, ILogger<PartnerService> logger)
        : base(repository, mapper, logger)
    {
    }

    public async Task<ApiResponseDto<IEnumerable<PartnerDto>>> GetAllAsync()
        => await base.GetAllAsync();

    public async Task<ApiResponseDto<PartnerDto>> GetByIdAsync(int id)
        => await base.GetByIdAsync(id);

    public async Task<ApiResponseDto<IEnumerable<PartnerDto>>> GetCentreStatusOneAsync()
    {
        return await FindAsync(p => p.CentreStatus == 1);
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<PartnerDto>>> GetAllAsync(
        PaginationDto pagination,
        int? patnerType,
        string? isActive,
        string? search,
        DateTime? createdFrom,
        DateTime? createdTo)
    {
        string? isActiveLower = string.IsNullOrWhiteSpace(isActive) ? null : isActive.ToLower();
        string? term = string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLower();
        DateOnly? from = createdFrom.HasValue ? DateOnly.FromDateTime(createdFrom.Value.Date) : null;
        DateOnly? to = createdTo.HasValue ? DateOnly.FromDateTime(createdTo.Value.Date) : null;

        return await GetAllPaginatedAsync(
            pagination,
            p =>
                (!patnerType.HasValue || p.PatnerType == patnerType.Value) &&
                (isActiveLower == null || (p.IsActive != null && p.IsActive.ToLower() == isActiveLower)) &&
                (term == null ||
                    (p.PatnerName != null && EF.Functions.ILike(p.PatnerName, $"%{term}%")) ||
                    (p.PatnerCode != null && EF.Functions.ILike(p.PatnerCode, $"%{term}%")) ||
                    (p.Email != null && EF.Functions.ILike(p.Email, $"%{term}%")) ||
                    (p.MobileNumber != null && EF.Functions.ILike(p.MobileNumber, $"%{term}%"))
                ) &&
                (!from.HasValue || (p.CreatedDate != null && p.CreatedDate >= from.Value)) &&
                (!to.HasValue || (p.CreatedDate != null && p.CreatedDate <= to.Value))
        );
    }
}

