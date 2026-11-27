import { Component } from '@angular/core';
import { AuthService } from '../../../Auth/Services/auth.service';
import { Router, RouterLink, RouterOutlet, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.css'
})
export class LayoutComponent {

  constructor(private service:AuthService,private router:Router){}

  get role():string | null{
    return this.service.getRole();
  }

  logout():void{
     this.service.logout();
     this.router.navigate(['/login']);
  }

}
