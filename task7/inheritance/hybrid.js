var ProjectLead = /** @class */ (function () {
    function ProjectLead() {
        this.id = 101;
        this.name = "Mamatha";
        this.salary = 70000000;
    }
    ProjectLead.prototype.displayDetails = function () {
        console.log(this.id, this.name, this.salary);
    };
    ProjectLead.prototype.calculateSalary = function () {
        console.log("Salary : ", this.salary);
    };
    ProjectLead.prototype.writeCode = function () {
        console.log("Writing Code...");
    };
    ProjectLead.prototype.debugCode = function () {
        console.log("Debugging Code...");
    };
    ProjectLead.prototype.manualTesting = function () {
        console.log("Manual Testing...");
    };
    ProjectLead.prototype.findBugs = function () {
        console.log("Finding Bugs...");
    };
    ProjectLead.prototype.reviewCode = function () {
        console.log("Reviewing Code...");
    };
    ProjectLead.prototype.designSystem = function () {
        console.log("Designing System...");
    };
    ProjectLead.prototype.writeTestScript = function () {
        console.log("Writing Test Script...");
    };
    ProjectLead.prototype.executeScript = function () {
        console.log("Executing Script...");
    };
    ProjectLead.prototype.assignTasks = function () {
        console.log("Assigning Tasks...");
    };
    ProjectLead.prototype.monitorProject = function () {
        console.log("Monitoring Project...");
    };
    ProjectLead.prototype.generateReport = function () {
        console.log("Generating Report...");
    };
    return ProjectLead;
}());
var lead = new ProjectLead();
lead.displayDetails();
lead.calculateSalary();
lead.writeCode();
lead.debugCode();
lead.manualTesting();
lead.findBugs();
lead.reviewCode();
lead.designSystem();
lead.writeTestScript();
lead.executeScript();
lead.assignTasks();
lead.monitorProject();
lead.generateReport();
