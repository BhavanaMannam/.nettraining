import  { ProductType } from "../types/ProductType.js";


export class Product{
    ProductDetails: ProductType;
    protected constructor(productDetails: ProductType){
        this.ProductDetails = productDetails;
    }
    getProducts(): ProductType{
        return this.ProductDetails;
    }
}
