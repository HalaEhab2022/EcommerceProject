namespace ECommerce.ViewModels
{
    public record FilterProductVM(string name, decimal? minPrice, int? halaId, int? brandId, bool isHot);
    
    
}
