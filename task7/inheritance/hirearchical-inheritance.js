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
var Employee = /** @class */ (function () {
    function Employee(id, name, salary) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }
    Employee.prototype.displayDetails = function () {
        console.log("Employee ID : ", this.id);
        console.log("Employee Name : ", this.name);
        console.log("Salary : ", this.salary);
    };
    Employee.prototype.calculateSalary = function () {
        return this.salary;
    };
    return Employee;
}());
var Developer = /** @class */ (function (_super) {
    __extends(Developer, _super);
    function Developer() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    Developer.prototype.writeCode = function () {
        console.log("".concat(this.name, " is Writing Code..."));
    };
    Developer.prototype.debugCode = function () {
        console.log("".concat(this.name, " is Debugging Code..."));
    };
    return Developer;
}(Employee));
var Test = /** @class */ (function (_super) {
    __extends(Test, _super);
    function Test() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    Test.prototype.manualTesting = function () {
        console.log("".concat(this.name, " is Performing Manual Testing..."));
    };
    Test.prototype.findBugs = function () {
        console.log("".concat(this.name, " is Finding Bugs..."));
    };
    return Test;
}(Employee));
var SeniorDeveloper = /** @class */ (function (_super) {
    __extends(SeniorDeveloper, _super);
    function SeniorDeveloper() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    SeniorDeveloper.prototype.reviewCode = function () {
        console.log("".concat(this.name, " is Reviewing Code..."));
    };
    SeniorDeveloper.prototype.designSystem = function () {
        console.log("".concat(this.name, " is Designing System..."));
    };
    return SeniorDeveloper;
}(Developer));
var AutomationTester = /** @class */ (function (_super) {
    __extends(AutomationTester, _super);
    function AutomationTester() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    AutomationTester.prototype.writeTestScript = function () {
        console.log("".concat(this.name, " is Writing Test Scripts..."));
    };
    AutomationTester.prototype.executeScript = function () {
        console.log("".concat(this.name, " is Executing Test Scripts..."));
    };
    return AutomationTester;
}(Test));
var ProjectLead = /** @class */ (function (_super) {
    __extends(ProjectLead, _super);
    function ProjectLead() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    ProjectLead.prototype.reviewCode = function () {
        console.log("".concat(this.name, " is Reviewing Code..."));
    };
    ProjectLead.prototype.designSystem = function () {
        console.log("".concat(this.name, " is Designing System..."));
    };
    ProjectLead.prototype.writeTestScript = function () {
        console.log("".concat(this.name, " is Writing Test Scripts..."));
    };
    ProjectLead.prototype.executeScript = function () {
        console.log("".concat(this.name, " is Executing Test Scripts..."));
    };
    ProjectLead.prototype.assignTasks = function () {
        console.log("".concat(this.name, " is Assigning Tasks..."));
    };
    ProjectLead.prototype.monitorProject = function () {
        console.log("".concat(this.name, " is Monitoring Project..."));
    };
    ProjectLead.prototype.generateReport = function () {
        console.log("".concat(this.name, " is Generating Report..."));
    };
    return ProjectLead;
}(Employee));
var dev = new Developer(101, "Ravi", 40000);
dev.displayDetails();
console.log("Calculated Salary : ", dev.calculateSalary());
dev.writeCode();
dev.debugCode();
console.log("----------------------");
var tester = new Test(102, "Sita", 35000);
tester.displayDetails();
console.log("Calculated Salary : ", tester.calculateSalary());
tester.manualTesting();
tester.findBugs();
console.log("----------------------");
var senior = new SeniorDeveloper(103, "Kiran", 60000);
senior.displayDetails();
senior.writeCode();
senior.debugCode();
senior.reviewCode();
senior.designSystem();
console.log("----------------------");
var autoTester = new AutomationTester(104, "Rani", 45000);
autoTester.displayDetails();
autoTester.manualTesting();
autoTester.findBugs();
autoTester.writeTestScript();
autoTester.executeScript();
console.log("----------------------");
var lead = new ProjectLead(105, "Arjun", 80000);
lead.displayDetails();
console.log("Calculated Salary : ", lead.calculateSalary());
lead.reviewCode();
lead.designSystem();
lead.writeTestScript();
lead.executeScript();
lead.assignTasks();
lead.monitorProject();
lead.generateReport();
