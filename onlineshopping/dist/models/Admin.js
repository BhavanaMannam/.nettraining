import { User } from "./User.js";
export class Admin extends User {
    products = [];
    constructor(userId, name, email) {
        super(userId, name, email);
    }
    displayRole() {
        console.log(`${this.name} is an Administrator.`);
        console.log(`Account status: ${this.accountStatus}`);
    }
    addProduct(product) {
        this.products.push(product);
        console.log(`Product "${product.getProductName()}" added.`);
    }
    updateProduct(productId, productName, price) {
        const product = this.products.find(item => item.getProductId() === productId);
        if (!product) {
            console.log(`Product ${productId} was not found.`);
            return;
        }
        product.setProductName(productName);
        product.setPrice(price);
        console.log(`Product ${productId} updated.`);
    }
    deleteProduct(productId) {
        const index = this.products.findIndex(item => item.getProductId() === productId);
        if (index === -1) {
            console.log(`Product ${productId} was not found.`);
            return;
        }
        this.products.splice(index, 1);
        console.log(`Product ${productId} deleted.`);
    }
    viewProducts() { return [...this.products]; }
}
