import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AssignableUserRole, User } from '../../Models/user';
import { UserService } from '../../Service/user.service';
import { HttpErrorResponse, HttpResponse } from '@angular/common/http';

@Component({
  selector: 'app-user',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './user.component.html',
  styleUrl: './user.component.css'
})
export class UserComponent implements OnInit {

  users:User[]=[];
  selectedRoles: Record<number, AssignableUserRole> = {};
  loading=false;
  errorMessage='';
  successMessage='';
  savingUserId: number | null = null;


  constructor(private service:UserService){}

  ngOnInit(): void {
    this.loadUsers();
  }


  loadUsers():void{
    this.loading=true;
    this.errorMessage='';
    this.successMessage='';

    this.service.getAll().subscribe({
      next:users=>{
        this.users=users;
        this.selectedRoles={};

        for(const user of users){
          if(user.role=='ProjectManager'){
            this.selectedRoles[user.userId]='ProjectManager';
          }
          else{
            this.selectedRoles[user.userId]='TeamMember';
          }
        }

        this.loading=false;
      },

      error:(error:HttpErrorResponse)=>{
        this.loading=false;
        this.errorMessage=this.getErrorMessage(error,'Unable to load users');
      }
    });

  }


  onRoleChange(userId:number,role:string):void{
    if(role==='TeamMember' || role==='ProjectManager'){
      this.selectedRoles[userId]=role;
    }
  }

  saveRole(user:User):void{
    if(user.role=='Admin'){
      return;
    }

    const newRole=this.selectedRoles[user.userId];

    if(!newRole || newRole==user.role){
      return 
    }

    this.errorMessage='';
    this.successMessage='';
    this.savingUserId=user.userId;
    
    this.service.updateRole(user.userId,{role:newRole}).subscribe({
      next:()=>{
        this.users=this.users.map(currentUser=>currentUser.userId === user.userId ? 
          {...currentUser,role:newRole} : currentUser
        );

        this.successMessage=`Role updated successfully for ${user.name}`;

        this.savingUserId=null;
      },

      error:(error:HttpErrorResponse)=>{
        this.savingUserId=null;
        this.errorMessage=this.getErrorMessage(error,'unable to update user role');
      }
    });


  }

  private getErrorMessage(error:HttpErrorResponse,fallback:string):string{
    if(error.status==0){
      return 'Cannot connect to the API, Check your backend is running';
    }

    if(error.status==401){
      return 'Your session has expired.please log in again';
    }

    if(error.status==403){
      return 'You do not have the permission to manage users';
    }

    const message=error.error?.message;
    if(typeof message=='string' && message.length>0){
      return message;
    }
    return fallback;
  }

}
