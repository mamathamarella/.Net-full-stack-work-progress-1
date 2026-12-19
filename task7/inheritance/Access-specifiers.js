var College = /** @class */ (function () {
    function College(name, location) {
        this.name = name;
        this.location = location;
    }
    College.prototype.getLocation = function () {
        return this.location;
    };
    return College;
}());
var c1 = new College("SRGEC", "Gudlavalleru");
console.log(c1.getLocation());
