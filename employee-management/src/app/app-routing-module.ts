
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { Login } from './components/login/login';
import { AdminDashboard } from './components/admin-dashboard/admin-dashboard';
import { EmployeeDashboard } from './components/employee-dashboard/employee-dashboard';
import { EmployeeList } from './components/employee-list/employee-list';
import { Unauthorized } from './components/unauthorized/unauthorized';

import { AuthGuard } from './guards/auth-guard';

const routes: Routes = [
  { path: 'login', component: Login },

  {
    path: 'admin/dashboard',
    component: AdminDashboard,
    canActivate: [AuthGuard],
    data: { role: 'ADMIN' }
  },

  {
    path: 'admin/employees',
    component: EmployeeList,
    canActivate: [AuthGuard],
    data: { role: 'ADMIN' }
  },

  {
    path: 'employee/dashboard',
    component: EmployeeDashboard,
    canActivate: [AuthGuard],
    data: { role: 'EMPLOYEE' }
  },

  { path: 'unauthorized', component: Unauthorized },

  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: '**', redirectTo: 'login' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
