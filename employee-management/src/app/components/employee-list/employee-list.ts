import { Component } from '@angular/core';
import { Employee } from '../../services/employee';

@Component({
  selector: 'app-employee-list',
  standalone: false,
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {

  employees: any[] = [];

  constructor(private employeeService: Employee) {
    this.employees = this.employeeService.getEmployees();
  }
}
