"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Required = Required;
function Required(target, propertyKey) {
    const privateKey = Symbol(propertyKey);
    Object.defineProperty(target, propertyKey, {
        get: function () {
            return this[privateKey];
        },
        set: function (value) {
            if (value === undefined || value === null || value === "") {
                console.log(`${propertyKey} is required!`);
                this[privateKey] = undefined;
            }
            else {
                console.log(`${propertyKey} validation successful`);
                this[privateKey] = value;
            }
        },
        enumerable: true,
        configurable: true
    });
}
