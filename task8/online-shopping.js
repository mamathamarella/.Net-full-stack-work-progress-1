var __extends = (this && this.__extends) || (function () {
    var extendStatics = function (d, b) {
        extendStatics = Object.setPrototypeOf ||
            ({ __proto__: [] } instanceof Array && function (d, b) { d.__proto__ = b; }) ||
            function (d, b) { for (var p in b) if (Object.prototype.hasOwnProperty.call(b, p)) d[p] = b[p]; };
        return extendStatics(d, b);
    };
    return function (d, b) {
        if (typeof b !== "function" && b !== null)
            throw new TypeError("Class extends value " + String(b) + " is not a constructor or null");
        extendStatics(d, b);
        function __() { this.constructor = d; }
        d.prototype = b === null ? Object.create(b) : (__.prototype = b.prototype, new __());
    };
})();
var __spreadArray = (this && this.__spreadArray) || function (to, from, pack) {
    if (pack || arguments.length === 2) for (var i = 0, l = from.length, ar; i < l; i++) {
        if (ar || !(i in from)) {
            if (!ar) ar = Array.prototype.slice.call(from, 0, i);
            ar[i] = from[i];
        }
    }
    return to.concat(ar || Array.prototype.slice.call(from));
};
var User = /** @class */ (function () {
    function User(userId, name, email) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.accountStatus = "Active";
    }
    // Concrete method
    User.prototype.login = function () {
        console.log("Login successful: ".concat(this.name));
        console.log("Account Status: ".concat(this.accountStatus));
    };
    return User;
}());
// -------------------------------------------------------
// 2. PRODUCT CLASS - ENCAPSULATION
// -------------------------------------------------------
var Product = /** @class */ (function () {
    function Product(productId, productName, price) {
        this.price = 0;
        this.productId = productId;
        this.productName = productName;
        this.setPrice(price);
    }
    // Getter methods
    Product.prototype.getProductId = function () {
        return this.productId;
    };
    Product.prototype.getProductName = function () {
        return this.productName;
    };
    Product.prototype.getPrice = function () {
        return this.price;
    };
    // Setter methods
    Product.prototype.setProductName = function (productName) {
        if (productName.trim() === "") {
            throw new Error("Product name cannot be empty.");
        }
        this.productName = productName;
    };
    Product.prototype.setPrice = function (price) {
        if (!Number.isFinite(price) || price < 0) {
            throw new Error("Product price cannot be negative.");
        }
        this.price = price;
    };
    // Display product details
    Product.prototype.displayProduct = function () {
        console.log("----------------------------------------");
        console.log("Product ID   : ".concat(this.productId));
        console.log("Product Name : ".concat(this.productName));
        console.log("Price        : Rs. ".concat(this.price.toFixed(2)));
        console.log("----------------------------------------");
    };
    return Product;
}());
// -------------------------------------------------------
// 4. CUSTOMER CLASS - INHERITANCE AND OVERLOADING
// -------------------------------------------------------
var Customer = /** @class */ (function (_super) {
    __extends(Customer, _super);
    function Customer(userId, name, email) {
        return _super.call(this, userId, name, email) || this;
    }
    // Implement abstract method
    Customer.prototype.displayRole = function () {
        console.log("Role           : Customer");
        console.log("Account Status : ".concat(this.accountStatus));
    };
    // Display available products
    Customer.prototype.viewProducts = function (products) {
        console.log("\n========== AVAILABLE PRODUCTS ==========");
        if (products.length === 0) {
            console.log("No products available.");
            return;
        }
        products.forEach(function (product) { return product.displayProduct(); });
    };
    // Method implementation
    Customer.prototype.placeOrder = function (productName, quantity, couponCode) {
        if (quantity === void 0) { quantity = 1; }
        if (productName.trim() === "" ||
            !Number.isInteger(quantity) ||
            quantity <= 0) {
            console.log("Invalid order details.");
            return;
        }
        console.log("\n========== ORDER DETAILS ==========");
        console.log("Customer Name : ".concat(this.name));
        console.log("Product Name  : ".concat(productName));
        console.log("Quantity      : ".concat(quantity));
        if (couponCode) {
            console.log("Coupon Code   : ".concat(couponCode));
            console.log("Coupon Status : Applied");
        }
        else {
            console.log("Coupon Status : Not Applied");
        }
        console.log("Order Status  : Successfully Placed");
        console.log("===================================");
    };
    return Customer;
}(User));
// -------------------------------------------------------
// 5. ADMIN CLASS - INHERITANCE AND INTERFACE
// -------------------------------------------------------
var Admin = /** @class */ (function (_super) {
    __extends(Admin, _super);
    function Admin(userId, name, email) {
        var _this = _super.call(this, userId, name, email) || this;
        _this.products = [];
        return _this;
    }
    // Implement abstract method
    Admin.prototype.displayRole = function () {
        console.log("Role           : Administrator");
        console.log("Account Status : ".concat(this.accountStatus));
    };
    // Add product
    Admin.prototype.addProduct = function (product) {
        var existingProduct = this.products.find(function (item) { return item.getProductId() === product.getProductId(); });
        if (existingProduct) {
            console.log("Error: Product ID already exists.");
            return;
        }
        this.products.push(product);
        console.log("Success: ".concat(product.getProductName(), " added successfully."));
    };
    // Update product
    Admin.prototype.updateProduct = function (productId, newName, newPrice) {
        var product = this.products.find(function (item) { return item.getProductId() === productId; });
        if (!product) {
            console.log("Error: Product not found.");
            return;
        }
        try {
            product.setProductName(newName);
            product.setPrice(newPrice);
            console.log("Success: Product ".concat(productId, " updated."));
        }
        catch (error) {
            console.log(error instanceof Error
                ? error.message
                : "Unable to update product.");
        }
    };
    // Delete product
    Admin.prototype.deleteProduct = function (productId) {
        var index = this.products.findIndex(function (item) { return item.getProductId() === productId; });
        if (index === -1) {
            console.log("Error: Product not found.");
            return;
        }
        var deletedProduct = this.products.splice(index, 1)[0];
        console.log("Success: ".concat(deletedProduct.getProductName(), " deleted."));
    };
    // Display all products
    Admin.prototype.viewProducts = function () {
        console.log("\n========== PRODUCT INVENTORY ==========");
        if (this.products.length === 0) {
            console.log("No products available.");
            return;
        }
        this.products.forEach(function (product) { return product.displayProduct(); });
    };
    // Return product list for customer viewing
    Admin.prototype.getProducts = function () {
        return __spreadArray([], this.products, true);
    };
    // Find product by ID
    Admin.prototype.getProduct = function (productId) {
        return this.products.find(function (product) { return product.getProductId() === productId; });
    };
    return Admin;
}(User));
// -------------------------------------------------------
// 7. GENERIC CLASS - STORAGE
// -------------------------------------------------------
var Storage = /** @class */ (function () {
    function Storage() {
        this.items = [];
    }
    // Add item
    Storage.prototype.addItem = function (item) {
        this.items.push(item);
    };
    // Get item by index
    Storage.prototype.getItem = function (index) {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid storage index.");
        }
        return this.items[index];
    };
    // Get all items
    Storage.prototype.getAllItems = function () {
        return __spreadArray([], this.items, true);
    };
    // Get total count
    Storage.prototype.getCount = function () {
        return this.items.length;
    };
    return Storage;
}());
// -------------------------------------------------------
// 8. NAMESPACE - SHOPPING UTILITIES
// -------------------------------------------------------
var ShoppingUtils;
(function (ShoppingUtils) {
    // Calculate discount
    function calculateDiscount(price, discountPercentage) {
        if (!Number.isFinite(price) ||
            price < 0 ||
            !Number.isFinite(discountPercentage) ||
            discountPercentage < 0 ||
            discountPercentage > 100) {
            throw new Error("Invalid price or discount percentage.");
        }
        return (price * discountPercentage) / 100;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    // Calculate total amount
    function calculateTotal(price, quantity) {
        if (!Number.isFinite(price) ||
            price < 0 ||
            !Number.isInteger(quantity) ||
            quantity <= 0) {
            throw new Error("Invalid price or quantity.");
        }
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    function generateOrderId() {
        return "ORD-" + Date.now();
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (ShoppingUtils = {}));
console.log("\n");
console.log("================================================");
console.log("         ONLINE SHOPPING MANAGEMENT SYSTEM");
console.log("================================================");
var admin = new Admin(101, "Mamatha", "admin@shopping.com");
var customer = new Customer(102, "Rahul", "rahul@gmail.com");
console.log("\n========== USER AUTHENTICATION ==========");
admin.login();
admin.displayRole();
console.log();
customer.login();
customer.displayRole();
console.log("\n========== PRODUCT MANAGEMENT ==========");
var laptop = new Product(1, "Dell Laptop", 55000);
var mobile = new Product(2, "Samsung Mobile", 25000);
var headphones = new Product(3, "Wireless Headphones", 3000);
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
var productStorage = new Storage();
productStorage.addItem(laptop);
productStorage.addItem(mobile);
console.log("Total Products: ".concat(productStorage.getCount()));
productStorage.getAllItems().forEach(function (product) {
    product.displayProduct();
});
console.log("\n========== CUSTOMER STORAGE ==========");
var customerStorage = new Storage();
customerStorage.addItem(customer);
console.log("Total Customers: ".concat(customerStorage.getCount()));
customerStorage.getAllItems().forEach(function (item) {
    console.log("Customer ID    : ".concat(item.userId));
    console.log("Customer Name  : ".concat(item.name));
    console.log("Customer Email : ".concat(item.email));
});
console.log("\n========== ORDER PROCESSING AND BILLING ==========");
var orderStorage = new Storage();
var productPrice = laptop.getPrice();
var quantity = 2;
var discountPercentage = 10;
var totalAmount = ShoppingUtils.calculateTotal(productPrice, quantity);
var discountAmount = ShoppingUtils.calculateDiscount(totalAmount, discountPercentage);
var finalAmount = totalAmount - discountAmount;
var orderId = ShoppingUtils.generateOrderId();
var order = {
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
console.log("Order ID        : ".concat(order.orderId));
console.log("Customer Name   : ".concat(order.customerName));
console.log("Product Name    : ".concat(order.productName));
console.log("Quantity        : ".concat(order.quantity));
console.log("Unit Price      : Rs. ".concat(productPrice.toFixed(2)));
console.log("Total Amount    : Rs. ".concat(totalAmount.toFixed(2)));
console.log("Discount        : Rs. ".concat(discountAmount.toFixed(2)));
console.log("Final Amount    : Rs. ".concat(finalAmount.toFixed(2)));
console.log("----------------------------------------");
console.log("Order Status    : Confirmed");
console.log("Payment Status  : Pending");
console.log("----------------------------------------");
console.log("\n========== ORDER STORAGE ==========");
console.log("Total Orders: ".concat(orderStorage.getCount()));
orderStorage.getAllItems().forEach(function (item) {
    console.log("----------------------------------------");
    console.log("Order ID       : ".concat(item.orderId));
    console.log("Customer       : ".concat(item.customerName));
    console.log("Product        : ".concat(item.productName));
    console.log("Quantity       : ".concat(item.quantity));
    console.log("Final Amount   : Rs. ".concat(item.totalAmount.toFixed(2)));
    console.log("----------------------------------------");
});
console.log("\n========== APPLICATION SUMMARY ==========");
console.log("Products Stored  : ".concat(productStorage.getCount()));
console.log("Customers Stored : ".concat(customerStorage.getCount()));
console.log("Orders Stored    : ".concat(orderStorage.getCount()));
console.log("\n================================================");
console.log("       APPLICATION EXECUTED SUCCESSFULLY");
console.log("================================================");
