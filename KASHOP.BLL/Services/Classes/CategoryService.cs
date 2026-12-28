using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.DTO;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Classes
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CategoryService> _logger; 
        public CategoryService(IUnitOfWork unitOfWork, ILogger<CategoryService> logger) {

            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        //=======================Create Category===========================
        public async Task<Result<CategoryResponse>> CreateCategoryAsync(CategoryRequest request)
        {
                var category = request.Adapt<Category>();
                await _unitOfWork.CategoryRepository.CreateAsync(category);
                await _unitOfWork.CompleteAsync();
                return new Result<CategoryResponse>
                {
                    Success = true,
                    Message = "Success",
                };
        }
        //=======================Get All Categories===========================
        public async Task<Result<List<CategoryResponse>>> GetAllCategoriesAsync()
        {

                var lang = CultureInfo.CurrentUICulture.Name;
                var categories = await _unitOfWork.CategoryRepository.GetAllAsync( null,
                    new string[] { nameof(Category.Translations), "CreatedBy" }
                    );
                return new Result<List<CategoryResponse>> {
                    Success = true,
                    Message = "Success",
                    Data = categories.Adapt<List<CategoryResponse>>()
                };
        }
        //=======================Get Category By Id===========================
        public async Task<Result<CategoryResponse>> GetCategory(Expression<Func<Category, bool>> filter)
        {
                var category = await _unitOfWork.CategoryRepository.GetOne(filter, new string[] { nameof(Category.Translations) });
                if (category == null)
                {
                    return new Result<CategoryResponse>()
                    {
                        Success = false,
                        Message = "Category not found",
                    };
                }
                return new Result<CategoryResponse>()
                {
                    Success = true,
                    Message = "Success",
                    Data = category.Adapt<CategoryResponse>()
                };
        }
        //=======================Update Category===========================
        public async Task<Result<CategoryResponse>> UpdateCategoryAsync(int id, CategoryRequest request)
        {
                var category = request.Adapt<Category>();
                category.Id = id;
                var updatedCategory = await _unitOfWork.CategoryRepository.UpdateAsync(category);
            _logger.LogInformation("Category {CategoryId} has been updated.", updatedCategory.Id);
            return new Result<CategoryResponse>()
                {
                    Success = true,
                    Message = "Success",
                    Data = updatedCategory.Adapt<CategoryResponse>()
                };
           
        }
        //=======================Delete Category===========================
        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            
                var category = await _unitOfWork.CategoryRepository.GetOne(c => c.Id == id);

                if (category == null)
                {
                    return new Result<bool>
                    {
                        Success = false,
                        Message = "Could Not Delete",
                        Data = false
                    };
                }
                 _unitOfWork.CategoryRepository.Delete(category);
                  var affectedRows = await _unitOfWork.CompleteAsync();
            _logger.LogInformation("Category {CategoryId} has been deleted.", category.Id);
            return new Result<bool>
                {
                    Success = affectedRows > 0,
                    Message = affectedRows > 0 ? "Success": "Failed to Delete Category",
                };
        }
    }
}
