using ApplicationService.DTOs.PersonDto;
using ApplicationService.DTOs.ProductDto;
using Model.DomainModel;
using Model.ServiceModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationService.DTOs
{
    public class ProductApplicationService
    {
        private readonly ProductServiceModel _productServiceModel;
        public ProductApplicationService()
        {
            _productServiceModel = new ProductServiceModel();
        }

        public List<GetProductDto> GetAllProduct()
        {
            var p = _productServiceModel.SelectAll();
            var d= new List<GetProductDto>();
            foreach (var item in p)
            {
                var getproductdto = new GetProductDto()
                {
                    id = item.ID,
                    Title = item.Title,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                };
                d.Add(getproductdto);
            }
          
            return d;
         }
      public void insert(PostProductDto postProductDto)
        {
            var product = new Product()
            {
                Title = postProductDto.Title,
                UnitPrice = postProductDto.UnitPrice,
                Quantity = postProductDto.Quantity,
            };
            _productServiceModel.insert(product);
        }
        public void Update(PostProductDto postProductDto)
        {
            var product = new Product()
            {
                ID = postProductDto.id,
                Title = postProductDto.Title,
                UnitPrice = postProductDto.UnitPrice,
                Quantity = postProductDto.Quantity
            };
            _productServiceModel.Update(product);
        }
        public void Delete(int id)
        {
            _productServiceModel.Delete(id);
        }
    }
}
