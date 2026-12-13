import { OrderType } from "../types/OrderType.js";
export declare class Order implements OrderType {
    orderId: number;
    userId: number;
    orderDetails: string;
    orderStatus: string;
    constructor(orderId: number, userId: number, orderDetails: string, orderStatus: string);
    displayOrder(): void;
}
//# sourceMappingURL=order.d.ts.map