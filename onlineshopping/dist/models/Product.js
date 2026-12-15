export class Product {
    productId;
    productName;
    price = 0;
    constructor(productId, productName, price) {
        this.productId = productId;
        this.productName = productName;
        this.setPrice(price);
    }
    getProductId() { return this.productId; }
    getProductName() { return this.productName; }
    setProductName(productName) {
        if (productName.trim() === "")
            throw new Error("Product name cannot be empty.");
        this.productName = productName;
    }
    getPrice() { return this.price; }
    setPrice(price) {
        if (price < 0)
            throw new Error("Product price cannot be negative.");
        this.price = price;
    }
    displayProduct() {
        console.log(`Product ID: ${this.productId}, Name: ${this.productName}, Price: ₹${this.price}`);
    }
}
