
import { OrderType } from "../types/OrderType.js";

export class Order implements OrderType {

    orderId: number;
    userId: number;
    orderDetails: string;
    orderStatus: string;

    constructor(
        orderId: number,
        userId: number,
        orderDetails: string,
        orderStatus: string
    ) {
        this.orderId = orderId;
        this.userId = userId;
        this.orderDetails = orderDetails;
        this.orderStatus = orderStatus;
    }

    displayOrder(): void {
        console.log("Order ID:", this.orderId);
        console.log("User ID:", this.userId);
        console.log("Order Details:", this.orderDetails);
        console.log("Order Status:", this.orderStatus);
    }
}
