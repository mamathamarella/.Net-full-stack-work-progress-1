
import { Component } from '@angular/core';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-header',
  standalone: false,
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {

  constructor(public auth: Auth) {}

  logout(): void {
    this.auth.logout();
  }
}
