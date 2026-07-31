using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ServiceResult<IEnumerable<CategoryViewModel>>> GetAllCategoriesAsync();

        Task<ServiceResult<CategoryViewModel>> GetCategoryByIdAsync(int id);
    }
}