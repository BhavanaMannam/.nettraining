import { Admin } from "./models/Admin.js";
import { Customer } from "./models/Customer.js";
import type { Order } from "./models/Customer.js";
import { Product } from "./models/Product.js";
import { Storage } from "./generics/Storage.js";
import { ShoppingUtils } from "./utils/ShoppingUtils.js";

console.log("===== ONLINE SHOPPING MANAGEMENT SYSTEM =====");

const admin = new Admin(1, "Bhavana", "admin@shop.com");
admin.login();
admin.displayRole();

const laptop = new Product(101, "Laptop", 52000);
const mouse = new Product(102, "Wireless Mouse", 1200);

admin.addProduct(laptop);
admin.addProduct(mouse);
admin.updateProduct(102, "Bluetooth Mouse", 1500);
admin.deleteProduct(102);

const customer = new Customer(2, "Sai", "sai@gmail.com");
customer.login();
customer.displayRole();
customer.viewProducts(admin.viewProducts());

// All three overloaded order formats
const order1 = customer.placeOrder("Laptop");
const order2 = customer.placeOrder("Laptop", 2);
const order3 = customer.placeOrder("Laptop", 1, "SAVE10");

// Generic storage for three different data types
const productStorage = new Storage<Product>();
productStorage.addItem(laptop);

const customerStorage = new Storage<Customer>();
customerStorage.addItem(customer);

const orderStorage = new Storage<Order>();
orderStorage.addItem(order1);
orderStorage.addItem(order2);
orderStorage.addItem(order3);

console.log("\nProducts stored:", productStorage.getAllItems().length);
console.log("Customers stored:", customerStorage.getAllItems().length);
console.log("Orders stored:", orderStorage.getAllItems().length);

// Namespace utility functions
console.log("\n===== SHOPPING UTILITIES =====");
console.log("10% discount on ₹5000:", ShoppingUtils.calculateDiscount(5000, 10));
console.log("Total for 2 items at ₹5000:", ShoppingUtils.calculateTotal(5000, 2));
console.log("Generated Order ID:", ShoppingUtils.generateOrderId());

// Encapsulation: negative price is rejected
try {
    laptop.setPrice(-500);
} catch (error) {
    console.log("Price validation:", (error as Error).message);
}
