using AutoMapper;
using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.DTOs.Category;
using DelightfulDessert.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DelightfulDessert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubCategoriesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<SubCategoriesController> _logger;

    public SubCategoriesController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<SubCategoriesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId = null)
    {
        var query = _unitOfWork.SubCategories.Query()
            .Include(sc => sc.Category)
            .Where(sc => sc.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(sc => sc.CategoryId == categoryId.Value);
        }

        var subCategories = await query.ToListAsync();
        var subCategoriesDto = _mapper.Map<List<SubCategoryDto>>(subCategories);

        return Ok(new { success = true, data = subCategoriesDto });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var subCategory = await _unitOfWork.SubCategories.Query()
            .Include(sc => sc.Category)
            .FirstOrDefaultAsync(sc => sc.Id == id);

        if (subCategory == null)
        {
            return NotFound(new { success = false, message = "SubCategory not found" });
        }

        var subCategoryDto = _mapper.Map<SubCategoryDto>(subCategory);
        return Ok(new { success = true, data = subCategoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubCategoryDto dto)
    {
        var categoryExists = await _unitOfWork.Categories.ExistsAsync(dto.CategoryId);
        if (!categoryExists)
        {
            return BadRequest(new { success = false, message = "Category not found" });
        }

        var subCategory = _mapper.Map<SubCategory>(dto);
        await _unitOfWork.SubCategories.AddAsync(subCategory);
        await _unitOfWork.SaveChangesAsync();

        var subCategoryDto = _mapper.Map<SubCategoryDto>(subCategory);
        return CreatedAtAction(nameof(GetById), new { id = subCategory.Id }, new { success = true, data = subCategoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSubCategoryDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest(new { success = false, message = "ID mismatch" });
        }

        var subCategory = await _unitOfWork.SubCategories.GetByIdAsync(id);
        if (subCategory == null)
        {
            return NotFound(new { success = false, message = "SubCategory not found" });
        }

        var categoryExists = await _unitOfWork.Categories.ExistsAsync(dto.CategoryId);
        if (!categoryExists)
        {
            return BadRequest(new { success = false, message = "Category not found" });
        }

        _mapper.Map(dto, subCategory);
        subCategory.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        var subCategoryDto = _mapper.Map<SubCategoryDto>(subCategory);
        return Ok(new { success = true, data = subCategoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var subCategory = await _unitOfWork.SubCategories.GetByIdAsync(id);
        if (subCategory == null)
        {
            return NotFound(new { success = false, message = "SubCategory not found" });
        }

        subCategory.IsActive = false;
        subCategory.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return Ok(new { success = true, message = "SubCategory deactivated successfully" });
    }
}
