export class Storage {
    items = [];
    addItem(item) { this.items.push(item); }
    getItem(index) {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Item index is out of range.");
        }
        return this.items[index];
    }
    getAllItems() { return [...this.items]; }
}
