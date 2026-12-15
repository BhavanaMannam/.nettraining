export var ShoppingUtils;
(function (ShoppingUtils) {
    function calculateDiscount(amount, discountPercent) {
        if (amount < 0 || discountPercent < 0 || discountPercent > 100) {
            throw new Error("Invalid amount or discount percentage.");
        }
        return amount * discountPercent / 100;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    function calculateTotal(price, quantity) {
        if (price < 0 || quantity < 0) {
            throw new Error("Price and quantity cannot be negative.");
        }
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    let nextOrderId = 1000;
    function generateOrderId() { return ++nextOrderId; }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (ShoppingUtils = {}));
