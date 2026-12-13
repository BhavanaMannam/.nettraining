/*import { Product } from "./model/products.js";
import { callUsers } from "./model/users.js";
import { Order } from "./model/order.js";
import { Subject } from "./model/subject.js";
// USER
let user = callUsers({
    name: "sai",
    phoneNo: 9874561230,
    age: 25,
    email: "sai@gmail.com",
    address: "hyderabad"
});

console.log(user);

// PRODUCT
class Display extends Product {
    static callProductProperties() {
        let p1 = new Product({
            name: "laptop",
            brand: "Hp",
            price: 5200
        });

        console.log(p1.getProducts());

        p1.ProductDetails.name = "Mobile";
        p1.ProductDetails.brand = "One Plus";

        console.log("Updated Product Name:", p1.getProducts());
    }
}

Display.callProductProperties();

// ORDER
const order1 = new Order(
    101,
    1,
    "Laptop and Mouse",
    "Delivered"
);

order1.displayOrder();


import { College } from "./decorator/Subject.js";

// Create object
const college  = new College();*/
import { Employee } from "./decorator/AuthUser.js";
let emp1 = new Employee();
emp1.login("admin@gmail.com", "admin@123");
emp1.login("user@gmail.com", "user@123");
//# sourceMappingURL=main.js.map