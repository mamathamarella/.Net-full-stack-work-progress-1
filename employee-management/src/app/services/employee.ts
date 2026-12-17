
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Employee {

  employees = [
    { id: 101, name: 'Ravi Kumar', email: 'ravi@gmail.com', department: 'IT', role: 'Developer' },
    { id: 102, name: 'Priya Sharma', email: 'priya@gmail.com', department: 'HR', role: 'HR Executive' },
    { id: 103, name: 'Arjun Reddy', email: 'arjun@gmail.com', department: 'IT', role: 'Tester' },
    { id: 104, name: 'Sneha Rao', email: 'sneha@gmail.com', department: 'Finance', role: 'Accountant' },
    { id: 105, name: 'Kiran Kumar', email: 'kiran@gmail.com', department: 'IT', role: 'Developer' }
  ];

  tasks = [
    { id: 1, title: 'Complete Angular Project', status: 'In Progress' },
    { id: 2, title: 'Review Employee Records', status: 'Pending' },
    { id: 3, title: 'Submit Weekly Report', status: 'Completed' }
  ];

  getEmployees() {
    return this.employees;
  }

  getTasks() {
    return this.tasks;
  }

  deleteEmployee(id: number): void {
    this.employees = this.employees.filter(e => e.id !== id);
  }

  addEmployee(employee: any): void {
    this.employees.push(employee);
  }

  updateEmployee(employee: any): void {
    const index = this.employees.findIndex(e => e.id === employee.id);

    if (index !== -1) {
      this.employees[index] = employee;
    }
  }
}
