
abstract class User {
    public userId: number;
    public name: string;
    public email: string;

    protected accountStatus: string;

    constructor(userId: number, name: string, email: string) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.accountStatus = "Active";
    }

    // Abstract method
    public abstract displayRole(): void;

    // Concrete method
    public login(): void {
        console.log(`Login successful: ${this.name}`);
        console.log(`Account Status: ${this.accountStatus}`);
    }
}

// -------------------------------------------------------
// 2. PRODUCT CLASS - ENCAPSULATION
// -------------------------------------------------------

class Product {
    private productId: number;
    private productName: string;
    private price: number = 0;

    constructor(
        productId: number,
        productName: string,
        price: number
    ) {
        this.productId = productId;
        this.productName = productName;
        this.setPrice(price);
    }

    // Getter methods
    public getProductId(): number {
        return this.productId;
    }

    public getProductName(): string {
        return this.productName;
    }

    public getPrice(): number {
        return this.price;
    }

    // Setter methods
    public setProductName(productName: string): void {
        if (productName.trim() === "") {
            throw new Error("Product name cannot be empty.");
        }

        this.productName = productName;
    }

    public setPrice(price: number): void {
        if (!Number.isFinite(price) || price < 0) {
            throw new Error("Product price cannot be negative.");
        }

        this.price = price;
    }

    // Display product details
    public displayProduct(): void {
        console.log("----------------------------------------");
        console.log(`Product ID   : ${this.productId}`);
        console.log(`Product Name : ${this.productName}`);
        console.log(`Price        : Rs. ${this.price.toFixed(2)}`);
        console.log("----------------------------------------");
    }
}

// -------------------------------------------------------
// 3. INTERFACE - PRODUCT OPERATIONS
// -------------------------------------------------------

interface ProductOperations {
    addProduct(product: Product): void;

    updateProduct(
        productId: number,
        newName: string,
        newPrice: number
    ): void;

    deleteProduct(productId: number): void;
}

// -------------------------------------------------------
// 4. CUSTOMER CLASS - INHERITANCE AND OVERLOADING
// -------------------------------------------------------

class Customer extends User {

    constructor(
        userId: number,
        name: string,
        email: string
    ) {
        super(userId, name, email);
    }

    // Implement abstract method
    public displayRole(): void {
        console.log("Role           : Customer");
        console.log(`Account Status : ${this.accountStatus}`);
    }

    // Display available products
    public viewProducts(products: Product[]): void {
        console.log("\n========== AVAILABLE PRODUCTS ==========");

        if (products.length === 0) {
            console.log("No products available.");
            return;
        }

        products.forEach(product => product.displayProduct());
    }

    // Method overloading
    public placeOrder(productName: string): void;

    public placeOrder(
        productName: string,
        quantity: number
    ): void;

    public placeOrder(
        productName: string,
        quantity: number,
        couponCode: string
    ): void;

    // Method implementation
    public placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): void {

        if (
            productName.trim() === "" ||
            !Number.isInteger(quantity) ||
            quantity <= 0
        ) {
            console.log("Invalid order details.");
            return;
        }

        console.log("\n========== ORDER DETAILS ==========");
        console.log(`Customer Name : ${this.name}`);
        console.log(`Product Name  : ${productName}`);
        console.log(`Quantity      : ${quantity}`);

        if (couponCode) {
            console.log(`Coupon Code   : ${couponCode}`);
            console.log("Coupon Status : Applied");
        } else {
            console.log("Coupon Status : Not Applied");
        }

        console.log("Order Status  : Successfully Placed");
        console.log("===================================");
    }
}

// -------------------------------------------------------
// 5. ADMIN CLASS - INHERITANCE AND INTERFACE
// -------------------------------------------------------

class Admin extends User implements ProductOperations {

    private products: Product[] = [];

    constructor(
        userId: number,
        name: string,
        email: string
    ) {
        super(userId, name, email);
    }

    // Implement abstract method
    public displayRole(): void {
        console.log("Role           : Administrator");
        console.log(`Account Status : ${this.accountStatus}`);
    }

    // Add product
    public addProduct(product: Product): void {

        const existingProduct = this.products.find(
            item => item.getProductId() === product.getProductId()
        );

        if (existingProduct) {
            console.log("Error: Product ID already exists.");
            return;
        }

        this.products.push(product);

        console.log(
            `Success: ${product.getProductName()} added successfully.`
        );
    }

    // Update product
    public updateProduct(
        productId: number,
        newName: string,
        newPrice: number
    ): void {

        const product = this.products.find(
            item => item.getProductId() === productId
        );

        if (!product) {
            console.log("Error: Product not found.");
            return;
        }

        try {
            product.setProductName(newName);
            product.setPrice(newPrice);

            console.log(`Success: Product ${productId} updated.`);
        } catch (error) {
            console.log(
                error instanceof Error
                    ? error.message
                    : "Unable to update product."
            );
        }
    }

    // Delete product
    public deleteProduct(productId: number): void {

        const index = this.products.findIndex(
            item => item.getProductId() === productId
        );

        if (index === -1) {
            console.log("Error: Product not found.");
            return;
        }

        const deletedProduct = this.products.splice(index, 1)[0];

        console.log(
            `Success: ${deletedProduct.getProductName()} deleted.`
        );
    }

    // Display all products
    public viewProducts(): void {

        console.log("\n========== PRODUCT INVENTORY ==========");

        if (this.products.length === 0) {
            console.log("No products available.");
            return;
        }

        this.products.forEach(product => product.displayProduct());
    }

    // Return product list for customer viewing
    public getProducts(): Product[] {
        return [...this.products];
    }

    // Find product by ID
    public getProduct(productId: number): Product | undefined {
        return this.products.find(
            product => product.getProductId() === productId
        );
    }
}

// -------------------------------------------------------
// 6. ORDER INTERFACE
// -------------------------------------------------------

interface Order {
    orderId: string;
    customerName: string;
    productName: string;
    quantity: number;
    totalAmount: number;
}

// -------------------------------------------------------
// 7. GENERIC CLASS - STORAGE
// -------------------------------------------------------

class Storage<T> {

    private items: T[] = [];

    // Add item
    public addItem(item: T): void {
        this.items.push(item);
    }

    // Get item by index
    public getItem(index: number): T {

        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid storage index.");
        }

        return this.items[index];
    }

    // Get all items
    public getAllItems(): T[] {
        return [...this.items];
    }

    // Get total count
    public getCount(): number {
        return this.items.length;
    }
}

// -------------------------------------------------------
// 8. NAMESPACE - SHOPPING UTILITIES
// -------------------------------------------------------

namespace ShoppingUtils {

    // Calculate discount
    export function calculateDiscount(
        price: number,
        discountPercentage: number
    ): number {

        if (
            !Number.isFinite(price) ||
            price < 0 ||
            !Number.isFinite(discountPercentage) ||
            discountPercentage < 0 ||
            discountPercentage > 100
        ) {
            throw new Error("Invalid price or discount percentage.");
        }

        return (price * discountPercentage) / 100;
    }

    // Calculate total amount
    export function calculateTotal(
        price: number,
        quantity: number
    ): number {

        if (
            !Number.isFinite(price) ||
            price < 0 ||
            !Number.isInteger(quantity) ||
            quantity <= 0
        ) {
            throw new Error("Invalid price or quantity.");
        }

        return price * quantity;
    }

   
    export function generateOrderId(): string {
        return "ORD-" + Date.now();
    }
}



console.log("\n");
console.log("================================================");
console.log("         ONLINE SHOPPING MANAGEMENT SYSTEM");
console.log("================================================");


const admin = new Admin(
    101,
    "Mamatha",
    "admin@shopping.com"
);


const customer = new Customer(
    102,
    "Rahul",
    "rahul@gmail.com"
);



console.log("\n========== USER AUTHENTICATION ==========");

admin.login();
admin.displayRole();

console.log();

customer.login();
customer.displayRole();



console.log("\n========== PRODUCT MANAGEMENT ==========");

const laptop = new Product(1, "Dell Laptop", 55000);
const mobile = new Product(2, "Samsung Mobile", 25000);
const headphones = new Product(3, "Wireless Headphones", 3000);


admin.addProduct(laptop);
admin.addProduct(mobile);
admin.addProduct(headphones);


admin.viewProducts();

console.log("\n========== UPDATE PRODUCT ==========");

admin.updateProduct(2, "Samsung Galaxy Mobile", 28000);

admin.viewProducts();


console.log("\n========== DELETE PRODUCT ==========");

admin.deleteProduct(3);

admin.viewProducts();

console.log("\n========== CUSTOMER PRODUCT VIEWING ==========");

customer.viewProducts(admin.getProducts());



console.log("\n========== CUSTOMER ORDER MANAGEMENT ==========");


customer.placeOrder("Dell Laptop");


customer.placeOrder("Samsung Galaxy Mobile", 2);


customer.placeOrder("Dell Laptop", 1, "SAVE10");


console.log("\n========== PRODUCT STORAGE ==========");

const productStorage = new Storage<Product>();

productStorage.addItem(laptop);
productStorage.addItem(mobile);

console.log(`Total Products: ${productStorage.getCount()}`);

productStorage.getAllItems().forEach(product => {
    product.displayProduct();
});


console.log("\n========== CUSTOMER STORAGE ==========");

const customerStorage = new Storage<Customer>();

customerStorage.addItem(customer);

console.log(`Total Customers: ${customerStorage.getCount()}`);

customerStorage.getAllItems().forEach(item => {
    console.log(`Customer ID    : ${item.userId}`);
    console.log(`Customer Name  : ${item.name}`);
    console.log(`Customer Email : ${item.email}`);
});



console.log("\n========== ORDER PROCESSING AND BILLING ==========");

const orderStorage = new Storage<Order>();

const productPrice = laptop.getPrice();
const quantity = 2;
const discountPercentage = 10;


const totalAmount = ShoppingUtils.calculateTotal(
    productPrice,
    quantity
);


const discountAmount = ShoppingUtils.calculateDiscount(
    totalAmount,
    discountPercentage
);


const finalAmount = totalAmount - discountAmount;


const orderId = ShoppingUtils.generateOrderId();

const order: Order = {
    orderId: orderId,
    customerName: customer.name,
    productName: laptop.getProductName(),
    quantity: quantity,
    totalAmount: finalAmount
};


orderStorage.addItem(order);


console.log("\n----------------------------------------");
console.log("                INVOICE");
console.log("----------------------------------------");

console.log(`Order ID        : ${order.orderId}`);
console.log(`Customer Name   : ${order.customerName}`);
console.log(`Product Name    : ${order.productName}`);
console.log(`Quantity        : ${order.quantity}`);
console.log(`Unit Price      : Rs. ${productPrice.toFixed(2)}`);
console.log(`Total Amount    : Rs. ${totalAmount.toFixed(2)}`);
console.log(`Discount        : Rs. ${discountAmount.toFixed(2)}`);
console.log(`Final Amount    : Rs. ${finalAmount.toFixed(2)}`);

console.log("----------------------------------------");
console.log("Order Status    : Confirmed");
console.log("Payment Status  : Pending");
console.log("----------------------------------------");

console.log("\n========== ORDER STORAGE ==========");

console.log(`Total Orders: ${orderStorage.getCount()}`);

orderStorage.getAllItems().forEach(item => {
    console.log("----------------------------------------");
    console.log(`Order ID       : ${item.orderId}`);
    console.log(`Customer       : ${item.customerName}`);
    console.log(`Product        : ${item.productName}`);
    console.log(`Quantity       : ${item.quantity}`);
    console.log(`Final Amount   : Rs. ${item.totalAmount.toFixed(2)}`);
    console.log("----------------------------------------");
});


console.log("\n========== APPLICATION SUMMARY ==========");

console.log(`Products Stored  : ${productStorage.getCount()}`);
console.log(`Customers Stored : ${customerStorage.getCount()}`);
console.log(`Orders Stored    : ${orderStorage.getCount()}`);

console.log("\n================================================");
console.log("       APPLICATION EXECUTED SUCCESSFULLY");
console.log("================================================");
