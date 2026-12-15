export function LogMethod(
    target: any,
    propertyKey: string,
    descriptor: PropertyDescriptor
) {
    const originalMethod = descriptor.value;

    descriptor.value = function (...args: any[]) {
        console.log("Method Executed:", propertyKey);

        return originalMethod.apply(this, args);
    };

    return descriptor;
}