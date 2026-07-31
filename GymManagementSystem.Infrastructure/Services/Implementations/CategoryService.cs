using AutoMapper;
using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<CategoryViewModel>>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            var categoryViewModels = _mapper.Map<IEnumerable<CategoryViewModel>>(categories);

            return ServiceResult<IEnumerable<CategoryViewModel>>.Success(categoryViewModels);
        }

        public async Task<ServiceResult<CategoryViewModel>> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return ServiceResult<CategoryViewModel>.NotFound("Category not found.");

            var categoryViewModel = _mapper.Map<CategoryViewModel>(category);

            return ServiceResult<CategoryViewModel>.Success(categoryViewModel);
        }
    }
}