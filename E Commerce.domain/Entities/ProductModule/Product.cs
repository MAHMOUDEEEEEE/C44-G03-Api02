namespace E_Commerce.domain.Entities.ProductModule
{
    internal class Product : BaseEntity<int>
    {



        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public string PictureUrl { get; set; } = default!;

        public decimal Price { get; set; }

        #region RalationShips

        #region Product - ProductBrand

       

        
public int BrandId { get; set; }
        
            

            



public ProductBrand ProductBrand { get; set; } = default!;

        #endregion

        #region Product-ProductType

public int TypeId { get; set; }

public Product Type Product Type { get; set; } = default!;

        #endregion

        #endregion
    }
}
