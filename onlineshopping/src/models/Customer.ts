import { User } from "./User.js";
import { Product } from "./Product.js";
import { ShoppingUtils } from "../utils/ShoppingUtils.js";
export interface Order {
    orderId: number;
    customerId: number;
    productName: string;
    quantity: number;
    total: number;
    status: string;
}

export class Customer extends User {
    private orders: Order[] = [];

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email);
    }

    public displayRole(): void {
        console.log(`${this.name} is a Customer.`);
        console.log(`Account status: ${this.accountStatus}`);
    }

    public viewProducts(products: Product[]): void {
        console.log("\nAvailable products:");
        products.forEach(product => product.displayProduct());
    }

    public placeOrder(productName: string): Order;
    public placeOrder(productName: string, quantity: number): Order;
    public placeOrder(productName: string, quantity: number, couponCode: string): Order;
    public placeOrder(productName: string, quantity: number = 1, couponCode?: string): Order {
        if (quantity <= 0) throw new Error("Quantity must be greater than zero.");

        // Demonstration price; a real app would look up the selected Product.
        const unitPrice = 1000;
        const subtotal = ShoppingUtils.calculateTotal(unitPrice, quantity);
        const discountPercent = couponCode === "SAVE10" ? 10 : 0;
        const discount = ShoppingUtils.calculateDiscount(subtotal, discountPercent);
        const total = subtotal - discount;

        const order: Order = {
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
        if (couponCode) console.log(`Coupon: ${couponCode}`);
        console.log(`Total: ₹${total}`);
        return order;
    }

    public getOrders(): Order[] { return [...this.orders]; }
}
