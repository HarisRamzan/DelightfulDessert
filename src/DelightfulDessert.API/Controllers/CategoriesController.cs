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
public class CategoriesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IFileStorageService fileStorage,
        ILogger<CategoriesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _unitOfWork.Categories.Query()
            .Include(c => c.SubCategories)
            .Where(c => c.IsActive)
            .ToListAsync();

        var categoriesDto = _mapper.Map<List<CategoryDto>>(categories);
        return Ok(new { success = true, data = categoriesDto });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _unitOfWork.Categories.Query()
            .Include(c => c.SubCategories)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound(new { success = false, message = "Category not found" });
        }

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return Ok(new { success = true, data = categoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, new { success = true, data = categoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest(new { success = false, message = "ID mismatch" });
        }

        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound(new { success = false, message = "Category not found" });
        }

        _mapper.Map(dto, category);
        category.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Categories.UpdateAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return Ok(new { success = true, data = categoryDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/upload-image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound(new { success = false, message = "Category not found" });
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(new { success = false, message = "No file uploaded" });
        }

        if (!string.IsNullOrEmpty(category.ImageUrl))
        {
            await _fileStorage.DeleteFileAsync(category.ImageUrl);
        }

        using var stream = file.OpenReadStream();
        var imageUrl = await _fileStorage.UploadFileAsync(stream, file.FileName, "categories");

        category.ImageUrl = imageUrl;
        category.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return Ok(new { success = true, data = new { imageUrl } });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound(new { success = false, message = "Category not found" });
        }

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return Ok(new { success = true, message = "Category deactivated successfully" });
    }
}
