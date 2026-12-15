import { User } from "./User.js";
import { ShoppingUtils } from "../utils/ShoppingUtils.js";
export class Customer extends User {
    orders = [];
    constructor(userId, name, email) {
        super(userId, name, email);
    }
    displayRole() {
        console.log(`${this.name} is a Customer.`);
        console.log(`Account status: ${this.accountStatus}`);
    }
    viewProducts(products) {
        console.log("\nAvailable products:");
        products.forEach(product => product.displayProduct());
    }
    placeOrder(productName, quantity = 1, couponCode) {
        if (quantity <= 0)
            throw new Error("Quantity must be greater than zero.");
        // Demonstration price; a real app would look up the selected Product.
        const unitPrice = 1000;
        const subtotal = ShoppingUtils.calculateTotal(unitPrice, quantity);
        const discountPercent = couponCode === "SAVE10" ? 10 : 0;
        const discount = ShoppingUtils.calculateDiscount(subtotal, discountPercent);
        const total = subtotal - discount;
        const order = {
            orderId: ShoppingUtils.generateOrderId(),
            customerId: this.userId,
            productName,
            quantity,
            total,
            status: "Placed"
        };
        this.orders.push(order);
        console.log("\nOrder placed successfully!");
        console.log(`Order ID: ${order.orderId}`);
        console.log(`Product: ${productName}`);
        console.log(`Quantity: ${quantity}`);
        if (couponCode)
            console.log(`Coupon: ${couponCode}`);
        console.log(`Total: ₹${total}`);
        return order;
    }
    getOrders() { return [...this.orders]; }
}
