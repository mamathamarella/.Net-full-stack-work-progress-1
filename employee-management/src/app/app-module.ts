
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';

import { App } from './app';
import { AppRoutingModule } from './app-routing-module';

import { Header } from './components/header/header';
import { Footer } from './components/footer/footer';
import { Login } from './components/login/login';
import { AdminDashboard } from './components/admin-dashboard/admin-dashboard';
import { EmployeeDashboard } from './components/employee-dashboard/employee-dashboard';
import { EmployeeList } from './components/employee-list/employee-list';
import { Unauthorized } from './components/unauthorized/unauthorized';

@NgModule({
  declarations: [
    App,
    Header,
    Footer,
    Login,
    AdminDashboard,
    EmployeeDashboard,
    EmployeeList,
    Unauthorized
  ],
  imports: [
    BrowserModule,
    FormsModule,
    AppRoutingModule
  ],
  providers: [],
  bootstrap: [App]
})
export class AppModule {}
