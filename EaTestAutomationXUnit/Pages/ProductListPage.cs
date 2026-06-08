using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace EaTestAutomationXUnit.Pages
{
    public class ProductListPage
    {
        private readonly IPage _page;

        public ProductListPage(IPage page)
        {  
            _page = page; 
        }

        private ILocator _linkToProductList => _page.GetByRole(AriaRole.Link, new PageGetByRoleOptions() { Name = "Product" });
        private ILocator _linkToCreateProduct => _page.GetByRole(AriaRole.Link, new PageGetByRoleOptions() { Name = "Create" });

        public async Task CreateProductAsync()
        {
            await _linkToCreateProduct.ClickAsync();
        }
    }

}
