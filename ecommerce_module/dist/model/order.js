export class Order {
    constructor(orderId, userId, orderDetails, orderStatus) {
        this.orderId = orderId;
        this.userId = userId;
        this.orderDetails = orderDetails;
        this.orderStatus = orderStatus;
    }
    displayOrder() {
        console.log("Order ID:", this.orderId);
        console.log("User ID:", this.userId);
        console.log("Order Details:", this.orderDetails);
        console.log("Order Status:", this.orderStatus);
    }
}
//# sourceMappingURL=order.js.map