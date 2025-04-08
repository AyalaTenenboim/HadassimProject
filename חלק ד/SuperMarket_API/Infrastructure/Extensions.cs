using BLL;
using DAL;
using DTO;
using IBLL;
using IDAL;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class Extensions
    {
        public static void AddAllDependencies(this IServiceCollection service)
        {
            service.AddScoped<ISupplierDetailsBLL, SupplierDetailsBLL>();
            service.AddScoped<ISupplierDetailsDAL, SupplierDetailsDAL>();

            service.AddScoped<IProductDetailsBLL, ProductDetailsBLL>();
            service.AddScoped<IProductDetailsDAL, ProductDetailsDAL>();

            service.AddScoped<IOrderBLL, OrderBLL>();
            service.AddScoped<IOrderDAL, OrderDAL>();

            service.AddScoped<IOwnerSuperMarketBLL, OwnerSuperMarketBLL>();
            service.AddScoped<IOwnerSuperMarketDAL, OwnerSuperMarketDAL>();

            service.AddScoped<IProductInOrderBLL, ProductInOrderBLL>();
            service.AddScoped<IProductInOrderDAL, ProductInOrderDAL>();

            service.AddScoped<ISuppliersProductsBLL, SuppliersProductsBLL>();
            service.AddScoped<ISuppliersProductsDAL, SuppliersProductsDAL>();
            
            service.AddScoped<IProductInSuperMarketBLL, ProductInSuperMarketBLL>();
            service.AddScoped<IProductInSuperMarketDAL, ProductInSuperMarketDAL>();
        }
    }

}
