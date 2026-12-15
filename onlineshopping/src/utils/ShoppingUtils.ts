export namespace ShoppingUtils {
    export function calculateDiscount(amount: number, discountPercent: number): number {
        if (amount < 0 || discountPercent < 0 || discountPercent > 100) {
            throw new Error("Invalid amount or discount percentage.");
        }
        return amount * discountPercent / 100;
    }

    export function calculateTotal(price: number, quantity: number): number {
        if (price < 0 || quantity < 0) {
            throw new Error("Price and quantity cannot be negative.");
        }
        return price * quantity;
    }

    let nextOrderId = 1000;
    export function generateOrderId(): number { return ++nextOrderId; }
}
