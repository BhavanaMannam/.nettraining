export function LogClass(target: Function) {
    console.log("Class Decorator Executed");
    console.log("Class Name:", target.name);
}