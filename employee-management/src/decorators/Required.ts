export function Required(target: any, propertyKey: string) {

    const privateKey = Symbol(propertyKey);

    Object.defineProperty(target, propertyKey, {
        get: function () {
            return this[privateKey];
        },

        set: function (value: any) {

            if (value === undefined || value === null || value === "") {
                console.log(`${propertyKey} is required!`);
                this[privateKey] = undefined;
            } else {
                console.log(`${propertyKey} validation successful`);
                this[privateKey] = value;
            }
        },

        enumerable: true,
        configurable: true
    });
}