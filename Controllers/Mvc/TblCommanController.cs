using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChildApp_BRD.Controllers.Mvc
{
    /// <summary>
    /// Complete CRUD Controller for TblComman with Excel Import/Export and Advanced Features
    /// Master Template Implementation following Clean Architecture
    /// </summary>
    [Authorize]
    public class TblCommanController : BaseController
    {
        private readonly ITblCommanService _tblCommanService;
        private new readonly ILogger<TblCommanController> _logger;

        public TblCommanController(ITblCommanService tblCommanService, ILogger<TblCommanController> logger, IMenuService menuService) 
            : base(logger, menuService)
        {
            _tblCommanService = tblCommanService;
            _logger = logger;
        }

        #region MVC Actions - Web Interface

        /// <summary>
        /// Display paginated list of all TblComman records with search and sorting
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, int page = 1, int pageSize = 25, string sortBy = "Name", string sortDirection = "asc")
        {
            try
            {
                LogInfo("Loading TblComman index page - Search: {Search}, Page: {Page}", search ?? "none", page);

                var records = await _tblCommanService.GetAllAsync();
                
                // Apply search filter
                if (!string.IsNullOrEmpty(search))
                {
                    records = records.Where(r => 
                        r.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        (r.Description != null && r.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }

                // Apply sorting
                records = sortDirection.ToLower() == "desc" 
                    ? ApplySorting(records, sortBy, true)
                    : ApplySorting(records, sortBy, false);

                // Calculate pagination
                var totalCount = records.Count;
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
                var pagedRecords = records.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                // Pass data to view
                ViewBag.Search = search;
                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;
                ViewBag.TotalPages = totalPages;
                ViewBag.SortBy = sortBy;
                ViewBag.SortDirection = sortDirection;
                ViewBag.HasPrevious = page > 1;
                ViewBag.HasNext = page < totalPages;

                return View(pagedRecords);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading TblComman index page");
                SetErrorMessage("Error loading data. Please try again.");
                return View(new List<TblCommanDto>());
            }
        }

        /// <summary>
        /// Display details of a specific TblComman record
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                LogInfo("Loading TblComman details for ID: {Id}", id);

                var record = await _tblCommanService.GetByIdAsync(id);
                if (record == null)
                {
                    SetErrorMessage("Record not found.");
                    return RedirectToAction(nameof(Index));
                }

                return View(record);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading TblComman details for ID: {Id}", id);
                SetErrorMessage("Error loading record details. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Display create form
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Manager")]
        public IActionResult Create()
        {
            LogInfo("Loading TblComman create form");
            return View(new CreateTblCommanDto());
        }

        /// <summary>
        /// Handle create form submission with comprehensive validation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> Create(CreateTblCommanDto createDto)
        {
            if (!ModelState.IsValid)
            {
                LogWarning("TblComman create form validation failed");
                return View(createDto);
            }

            try
            {
                LogInfo("Creating new TblComman record: {Name}", createDto.Name);

                var currentUser = GetCurrentUsername();
                var result = await _tblCommanService.CreateAsync(createDto, currentUser);

                SetSuccessMessage($"Record '{result.Name}' created successfully!");
                LogInfo("TblComman record created successfully - ID: {Id}, Name: {Name}", result.Id, result.Name);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex, "Error creating TblComman record: {Name}", createDto.Name);
                ModelState.AddModelError("", "Error creating record. Please try again.");
                return View(createDto);
            }
        }

        /// <summary>
        /// Display edit form
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                LogInfo("Loading TblComman edit form for ID: {Id}", id);

                var record = await _tblCommanService.GetByIdAsync(id);
                if (record == null)
                {
                    SetErrorMessage("Record not found.");
                    return RedirectToAction(nameof(Index));
                }

                var updateDto = new UpdateTblCommanDto
                {
                    Id = record.Id,
                    Name = record.Name,
                    Description = record.Description,
                    Flag = record.Flag,
                    IsActive = record.IsActive ?? false
                };

                return View(updateDto);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading TblComman edit form for ID: {Id}", id);
                SetErrorMessage("Error loading record for editing. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle edit form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> Edit(UpdateTblCommanDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                LogWarning("TblComman edit form validation failed for ID: {Id}", updateDto.Id);
                return View(updateDto);
            }

            try
            {
                LogInfo("Updating TblComman record - ID: {Id}, Name: {Name}", updateDto.Id, updateDto.Name);

                var currentUser = GetCurrentUsername();
                var result = await _tblCommanService.UpdateAsync(updateDto, currentUser);

                if (result == null)
                {
                    SetErrorMessage("Record not found or could not be updated.");
                    return RedirectToAction(nameof(Index));
                }

                SetSuccessMessage($"Record '{result.Name}' updated successfully!");
                LogInfo("TblComman record updated successfully - ID: {Id}", result.Id);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex, "Error updating TblComman record - ID: {Id}", updateDto.Id);
                ModelState.AddModelError("", "Error updating record. Please try again.");
                return View(updateDto);
            }
        }

        /// <summary>
        /// Display delete confirmation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                LogInfo("Loading TblComman delete confirmation for ID: {Id}", id);

                var record = await _tblCommanService.GetByIdAsync(id);
                if (record == null)
                {
                    SetErrorMessage("Record not found.");
                    return RedirectToAction(nameof(Index));
                }

                return View(record);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading TblComman delete confirmation for ID: {Id}", id);
                SetErrorMessage("Error loading record for deletion. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle delete confirmation
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                LogInfo("Deleting TblComman record - ID: {Id}", id);

                var currentUser = GetCurrentUsername();
                var result = await _tblCommanService.DeleteAsync(id, currentUser);

                if (!result)
                {
                    SetErrorMessage("Record not found or could not be deleted.");
                }
                else
                {
                    SetSuccessMessage("Record deleted successfully!");
                    LogInfo("TblComman record deleted successfully - ID: {Id}", id);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex, "Error deleting TblComman record - ID: {Id}", id);
                SetErrorMessage("Error deleting record. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        #region Excel Import/Export

        /// <summary>
        /// Export all TblComman records to Excel
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Manager,User")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                LogInfo("Exporting TblComman records to Excel");

                var records = await _tblCommanService.GetAllAsync();
                
                // Create export data with formatted fields
                var exportData = records.Select(r => new
                {
                    ID = r.Id,
                    Name = r.Name,
                    Description = r.Description ?? "N/A",
                    Flag = r.Flag?.ToString() ?? "N/A",
                    Status = r.IsActive == true ? "Active" : "Inactive",
                    CreatedBy = r.CreatedBy ?? "System",
                    CreatedOn = r.CreatedOn,
                    UpdatedBy = r.UpdatedBy ?? "N/A",
                    UpdatedOn = r.UpdatedOn
                }).ToList();

                LogInfo("Exporting {Count} TblComman records to Excel", exportData.Count);

                return ExportToExcel(exportData, "TblComman", "TblComman Records");
            }
            catch (Exception ex)
            {
                LogError(ex, "Error exporting TblComman records to Excel");
                SetErrorMessage("Error exporting data to Excel. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Display import form
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Manager")]
        public IActionResult Import()
        {
            LogInfo("Loading TblComman import form");
            return View();
        }

        /// <summary>
        /// Handle Excel import with validation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Please select a valid Excel file.");
                return View();
            }

            if (!file.FileName.EndsWith(".xlsx") && !file.FileName.EndsWith(".xls"))
            {
                ModelState.AddModelError("", "Please select a valid Excel file (.xlsx or .xls).");
                return View();
            }

            try
            {
                LogInfo("Processing TblComman Excel import - File: {FileName}", file.FileName);

                var importResults = await ProcessExcelImport(file);
                
                SetSuccessMessage($"Import completed successfully! {importResults.SuccessCount} records imported, {importResults.ErrorCount} errors.");
                
                if (importResults.Errors.Any())
                {
                    ViewBag.ImportErrors = importResults.Errors;
                }

                LogInfo("TblComman Excel import completed - Success: {Success}, Errors: {Errors}", 
                    importResults.SuccessCount, importResults.ErrorCount);

                return View();
            }
            catch (Exception ex)
            {
                LogError(ex, "Error processing TblComman Excel import");
                ModelState.AddModelError("", "Error processing import file. Please check the file format and try again.");
                return View();
            }
        }

        #endregion

        #region API Endpoints

        /// <summary>
        /// API: Get all active TblComman records
        /// </summary>
        [HttpGet]
        [Route("api/tblcomman/active")]
        public async Task<IActionResult> GetActiveRecords()
        {
            try
            {
                LogInfo("API: Getting active TblComman records");
                var records = await _tblCommanService.GetActiveAsync();
                return SuccessResponse(records, "Active records retrieved successfully");
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error retrieving active TblComman records");
                return ErrorResponse("Error loading active records");
            }
        }

        /// <summary>
        /// API: Check if record exists
        /// </summary>
        [HttpGet]
        [Route("api/tblcomman/exists/{id}")]
        public async Task<IActionResult> CheckExists(int id)
        {
            try
            {
                LogInfo("API: Checking if TblComman record exists - ID: {Id}", id);
                var exists = await _tblCommanService.ExistsAsync(id);
                return SuccessResponse(new { exists = exists }, "Existence check completed");
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error checking TblComman record existence - ID: {Id}", id);
                return ErrorResponse("Error checking record existence");
            }
        }

        /// <summary>
        /// API: Search records
        /// </summary>
        [HttpGet]
        [Route("api/tblcomman/search")]
        public async Task<IActionResult> SearchRecords(string query, int page = 1, int pageSize = 10)
        {
            try
            {
                LogInfo("API: Searching TblComman records - Query: {Query}", query);
                
                var allRecords = await _tblCommanService.GetAllAsync();
                var filteredRecords = allRecords.Where(r => 
                    r.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (r.Description != null && r.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                var totalCount = filteredRecords.Count;
                var pagedRecords = filteredRecords.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                return PaginatedResponse(pagedRecords, totalCount, page, pageSize, "Search completed successfully");
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error searching TblComman records");
                return ErrorResponse("Error performing search");
            }
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Apply sorting to records based on property name
        /// </summary>
        private List<TblCommanDto> ApplySorting(IEnumerable<TblCommanDto> records, string sortBy, bool descending = false)
        {
            return sortBy.ToLower() switch
            {
                "name" => descending ? records.OrderByDescending(r => r.Name).ToList() : records.OrderBy(r => r.Name).ToList(),
                "description" => descending ? records.OrderByDescending(r => r.Description).ToList() : records.OrderBy(r => r.Description).ToList(),
                "flag" => descending ? records.OrderByDescending(r => r.Flag).ToList() : records.OrderBy(r => r.Flag).ToList(),
                "isactive" => descending ? records.OrderByDescending(r => r.IsActive).ToList() : records.OrderBy(r => r.IsActive).ToList(),
                "createdon" => descending ? records.OrderByDescending(r => r.CreatedOn).ToList() : records.OrderBy(r => r.CreatedOn).ToList(),
                _ => records.OrderBy(r => r.Name).ToList()
            };
        }

        /// <summary>
        /// Process Excel file import
        /// </summary>
        private async Task<ImportResult> ProcessExcelImport(IFormFile file)
        {
            var result = new ImportResult();
            var currentUser = GetCurrentUsername();

            using var stream = file.OpenReadStream();
            using var workbook = new ClosedXML.Excel.XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            var rows = worksheet.RowsUsed().Skip(1); // Skip header row

            foreach (var row in rows)
            {
                try
                {
                    var createDto = new CreateTblCommanDto
                    {
                        Name = row.Cell(1).GetString(),
                        Description = row.Cell(2).GetString(),
                        Flag = int.TryParse(row.Cell(3).GetString(), out var flag) ? flag : null,
                        IsActive = bool.TryParse(row.Cell(4).GetString(), out var isActive) ? isActive : true
                    };

                    // Validate required fields
                    if (string.IsNullOrWhiteSpace(createDto.Name))
                    {
                        result.Errors.Add($"Row {row.RowNumber()}: Name is required");
                        result.ErrorCount++;
                        continue;
                    }

                    // Create record
                    await _tblCommanService.CreateAsync(createDto, currentUser);
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Row {row.RowNumber()}: {ex.Message}");
                    result.ErrorCount++;
                }
            }

            return result;
        }

        #endregion

        #region Helper Classes

        /// <summary>
        /// Import result tracking
        /// </summary>
        private class ImportResult
        {
            public int SuccessCount { get; set; } = 0;
            public int ErrorCount { get; set; } = 0;
            public List<string> Errors { get; set; } = new();
        }

        #endregion
    }
}
