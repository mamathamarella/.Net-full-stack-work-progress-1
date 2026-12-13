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
var Product = /** @class */ (function () {
    function Product(name, brand, price) {
        this.name = name;
        this.brand = brand;
        this.price = price;
    }
    Product.prototype.applyDiscount = function (percentage) {
        return this.price - this.price / percentage;
    };
    return Product;
}());
var Ecommerce = /** @class */ (function (_super) {
    __extends(Ecommerce, _super);
    function Ecommerce() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    Ecommerce.prototype.getProductDetails = function () {
        return [this.name, this.price, this.brand];
    };
    return Ecommerce;
}(Product));
var e1 = new Ecommerce("laptop", "dell", 85000);
console.log(e1.getProductDetails());
console.log("20% discount applied : ", e1.applyDiscount(20));
