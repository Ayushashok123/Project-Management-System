import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../../Auth/Services/auth.service';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../../Services/dashboard.service';
import { DashboardSummary } from '../../Models/dashboard';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {

  summary:DashboardSummary | null=null;
  loading=true;
  errormessage='';


  constructor(private authservice:AuthService,private dashservice:DashboardService){}

  ngOnInit(): void {
   this.loadsummary();
  }


  loadsummary():void{
    this.loading=true;
    this.errormessage='';

    this.dashservice.getSummary().subscribe({
      next:(data)=>{
        this.summary=data;
        this.loading=false;
      },
      error:()=>{
        this.errormessage='could not load dashbaord statitics.please try again';
        this.loading=false;
      }
    });
  }
  getUserRole():string | null {
    return this.authservice.getRole();
  }
}
