using AutoMapper;
using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.Common.Models;
using DelightfulDessert.Application.DTOs.Product;
using DelightfulDessert.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DelightfulDessert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IFileStorageService fileStorage,
        ILogger<ProductsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilterDto filter)
    {
        var query = _unitOfWork.Products.Query()
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Include(p => p.ProductImages)
            .AsQueryable();

        if (filter.IsActive.HasValue)
        {
            query = query.Where(p => p.IsActive == filter.IsActive.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
        }

        if (filter.SubCategoryId.HasValue)
        {
            query = query.Where(p => p.SubCategoryId == filter.SubCategoryId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            query = query.Where(p => p.Name.Contains(filter.SearchTerm) || p.Description.Contains(filter.SearchTerm));
        }

        query = filter.SortBy?.ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Name),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            "popular" => query.OrderByDescending(p => p.ViewCount),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var paginatedProducts = PaginatedList<Product>.Create(query, filter.PageNumber, filter.PageSize);
        var productsDto = _mapper.Map<List<ProductDto>>(paginatedProducts.Items);

        return Ok(new
        {
            success = true,
            data = productsDto,
            pageNumber = paginatedProducts.PageNumber,
            totalPages = paginatedProducts.TotalPages,
            totalCount = paginatedProducts.TotalCount,
            hasPreviousPage = paginatedProducts.HasPreviousPage,
            hasNextPage = paginatedProducts.HasNextPage
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _unitOfWork.Products.Query()
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound(new { success = false, message = "Product not found" });
        }

        product.ViewCount++;
        await _unitOfWork.SaveChangesAsync();

        var productDto = _mapper.Map<ProductDto>(product);
        return Ok(new { success = true, data = productDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        var productDto = _mapper.Map<ProductDto>(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, new { success = true, data = productDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest(new { success = false, message = "ID mismatch" });
        }

        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound(new { success = false, message = "Product not found" });
        }

        _mapper.Map(dto, product);
        product.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        var productDto = _mapper.Map<ProductDto>(product);
        return Ok(new { success = true, data = productDto });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/upload-images")]
    public async Task<IActionResult> UploadImages(int id, List<IFormFile> files)
    {
        var product = await _unitOfWork.Products.Query()
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound(new { success = false, message = "Product not found" });
        }

        if (files == null || files.Count == 0)
        {
            return BadRequest(new { success = false, message = "No files uploaded" });
        }

        var uploadedImages = new List<string>();
        var displayOrder = product.ProductImages.Count > 0 ? product.ProductImages.Max(pi => pi.DisplayOrder) + 1 : 1;

        foreach (var file in files)
        {
            using var stream = file.OpenReadStream();
            var imageUrl = await _fileStorage.UploadFileAsync(stream, file.FileName, "products");

            var productImage = new ProductImage
            {
                ProductId = product.Id,
                ImageUrl = imageUrl,
                IsPrimary = product.ProductImages.Count == 0 && uploadedImages.Count == 0,
                DisplayOrder = displayOrder++
            };

            await _unitOfWork.ProductImages.AddAsync(productImage);
            uploadedImages.Add(imageUrl);
        }

        await _unitOfWork.SaveChangesAsync();

        return Ok(new { success = true, data = new { images = uploadedImages } });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound(new { success = false, message = "Product not found" });
        }

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return Ok(new { success = true, message = "Product deactivated successfully" });
    }
}
