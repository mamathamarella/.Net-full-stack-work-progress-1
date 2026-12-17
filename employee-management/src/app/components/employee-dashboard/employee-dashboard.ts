
import { Component } from '@angular/core';
import { Auth } from '../../services/auth';
import { Employee } from '../../services/employee';

@Component({
  selector: 'app-employee-dashboard',
  standalone: false,
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  user: any;
  tasks: any[] = [];

  constructor(
    private auth: Auth,
    private employeeService: Employee
  ) {
    this.user = this.auth.getUser();
    this.tasks = this.employeeService.getTasks();
  }
}
