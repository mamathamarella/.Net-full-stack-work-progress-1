
import { Component } from '@angular/core';
import { Auth } from '../../services/auth';
import { Employee } from '../../services/employee';

@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {

  employees: any[] = [];

  constructor(
    public auth: Auth,
    private employeeService: Employee
  ) {
    this.employees = this.employeeService.getEmployees();
  }

  addEmployee(): void {
    const name = prompt('Employee Name:');
    const email = prompt('Employee Email:');
    const department = prompt('Department:');
    const role = prompt('Role:');

    if (name && email && department && role) {
      this.employeeService.addEmployee({
        id: Date.now(),
        name,
        email,
        department,
        role
      });

      this.employees = this.employeeService.getEmployees();
    }
  }

  editEmployee(employee: any): void {
    const name = prompt('Employee Name:', employee.name);

    if (name) {
      this.employeeService.updateEmployee({
        ...employee,
        name
      });
    }
  }

  deleteEmployee(id: number): void {
    if (confirm('Delete Employee?')) {
      this.employeeService.deleteEmployee(id);
      this.employees = this.employeeService.getEmployees();
    }
  }
}
