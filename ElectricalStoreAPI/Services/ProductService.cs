using AutoMapper;
using ElectricalStoreAPI.Data.Models;
using ElectricalStoreAPI.DTOs;
using ElectricalStoreAPI.Repostiers.Base;
using ElectricalStoreAPI.Services.Base;

namespace ElectricalStoreAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IMainRepoistory<Product> _productRepoistory;
        private readonly IMainRepoistory<Category> _categoryRepoistory;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ProductService(
            IMainRepoistory<Product> productRepoistory,
            IMainRepoistory<Category> categoryRepoistory,
            IUnitOfWork unitOfWork,
            IMapper mapper
        )
        {
            _productRepoistory = productRepoistory;
            _categoryRepoistory = categoryRepoistory;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }



        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepoistory.GetAllAsync();
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>( products );
            return productDtos;
        }



        public async Task<ProductDto> GetProductByIdAsync( int id )
        {
            var product = await _productRepoistory.GetByIdAsync( id );
            if (product == null)
            {
                throw new KeyNotFoundException( $"Product with id {id} not found." );
            }
            var productDto = _mapper.Map<ProductDto>( product );
            return productDto;
        }



        public async Task<ProductDto> AddProductAsync( ProductCreateDto productCreateDto )
        {
            var category = await _categoryRepoistory.GetByIdAsync( productCreateDto.CategoryId );
            if (category == null)
            {
                throw new KeyNotFoundException( $"Category with id {productCreateDto.CategoryId} not found." );
            }

            var product = _mapper.Map<Product>( productCreateDto );
            await _productRepoistory.AddAsync( product );
            await _unitOfWork.SaveChangesAsync();

            var productDto = _mapper.Map<ProductDto>( product );
            return productDto;
        }



        public async Task<ProductDto> UpdateProductAsync( int id, ProductUpdateDto productUpdateDto )
        {
            var existingProduct = await _productRepoistory.GetByIdAsync( id );
            if (existingProduct == null)
            {
                throw new KeyNotFoundException( $"Product with id {id} not found." );
            }
            if (productUpdateDto.CategoryId.HasValue)
            {
                var category = await _categoryRepoistory.GetByIdAsync( productUpdateDto.CategoryId.Value );
                if (category == null)
                {
                    throw new KeyNotFoundException( $"Category with {id} {productUpdateDto.CategoryId.Value} not found." );
                }
            }

            _mapper.Map( productUpdateDto, existingProduct );
            var updatedProduct = await _productRepoistory.UpdateAsync( id, existingProduct );
            await _unitOfWork.SaveChangesAsync();
            var productDto = _mapper.Map<ProductDto>( updatedProduct );
            return productDto;
        }


        public async Task<bool> DeleteProductAsync( int id )
        {
            var existingProduct = await _productRepoistory.GetByIdAsync( id );
            if (existingProduct == null)
            {
                throw new KeyNotFoundException( $"Product with id {id} not found." );
            }
            var result = await _productRepoistory.DeleteAsync( id );
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

    }
}
