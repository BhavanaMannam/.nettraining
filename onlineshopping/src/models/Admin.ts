import { User } from "./User.js";
import { Product } from "./Product.js";
import type { ProductOperations } from "../interfaces/ProductOperations.js";

export class Admin extends User implements ProductOperations {
    private products: Product[] = [];

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email);
    }

    public displayRole(): void {
        console.log(`${this.name} is an Administrator.`);
        console.log(`Account status: ${this.accountStatus}`);
    }

    public addProduct(product: Product): void {
        this.products.push(product);
        console.log(`Product "${product.getProductName()}" added.`);
    }

    public updateProduct(productId: number, productName: string, price: number): void {
        const product = this.products.find(item => item.getProductId() === productId);
        if (!product) {
            console.log(`Product ${productId} was not found.`);
            return;
        }
        product.setProductName(productName);
        product.setPrice(price);
        console.log(`Product ${productId} updated.`);
    }

    public deleteProduct(productId: number): void {
        const index = this.products.findIndex(item => item.getProductId() === productId);
        if (index === -1) {
            console.log(`Product ${productId} was not found.`);
            return;
        }
        this.products.splice(index, 1);
        console.log(`Product ${productId} deleted.`);
    }

    public viewProducts(): Product[] { return [...this.products]; }
}
