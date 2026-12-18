using Ex15.Modules.Products.Services;
using Ex15.Modules.Products.Views;
using Prism.Ioc;
using Prism.Modularity;

namespace Ex15.Modules.Products;

/// <summary>
/// The module's entry point. The shell adds it to the ModuleCatalog; Prism then calls:
///   RegisterTypes  - register the module's services and navigable views in the container
///   OnInitialized  - run start-up code after everything is registered
/// </summary>
public class ProductsModule : IModule
{
    public void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<IProductService, InMemoryProductService>();

        // The view's type name becomes its navigation name: "ProductListView", "ProductDetailView".
        containerRegistry.RegisterForNavigation<ProductListView>();
        containerRegistry.RegisterForNavigation<ProductDetailView>();
    }

    public void OnInitialized(IContainerProvider containerProvider)
    {
    }
}
