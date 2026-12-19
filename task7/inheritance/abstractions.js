var PaymentProcess = /** @class */ (function () {
    function PaymentProcess() {
    }
    PaymentProcess.prototype.UPI = function (totalPrice) {
        console.log(totalPrice, "Payment process using UPI");
    };
    PaymentProcess.prototype.netBanking = function (totalPrice) {
        console.log(totalPrice, "Payment process using Net Banking");
    };
    PaymentProcess.prototype.cardPayment = function (totalPrice) {
        console.log(totalPrice, "Payment process using Card Payment");
    };
    return PaymentProcess;
}());
var p1 = new PaymentProcess();
p1.UPI(4500);
p1.netBanking(20000);
p1.cardPayment(95000);
