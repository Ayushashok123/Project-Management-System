import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../Services/auth.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  loginForm=this.fb.group({
    email:['',[Validators.required,Validators.email]],
    password:['',[Validators.required]]
  });

  errorMessage='';
  isLoading=false;

  constructor(private fb:FormBuilder,private service:AuthService,private router:Router){}

  login():void{
    if(this.loginForm.invalid){
      this.loginForm.markAllAsTouched();
      return;
    }

    this.errorMessage='';
    this.isLoading=true;

    this.service.login({
      email:this.loginForm.value.email ?? '',
      password:this.loginForm.value.password ?? ''
    }).subscribe({
      next:()=>{
        this.isLoading=false;

        const role=this.service.getRole();

        console.log('Login Successfull');
        console.log('User Role:',role);
        if(role=='Admin'){
          this.router.navigate(['/dashboard']);
          
        }
        else if(role=='ProjectManager'){
          this.router.navigate(['/dashboard']);
        }
        else{
          this.router.navigate(['/dashboard']);
        }
      },

      error:error=>{
        this.isLoading=false;

        if(error.status==401){
          this.errorMessage='Invalid email or password';
        }
        else{
          this.errorMessage='Unable to connect to the server';
        }
      }
    });
  }
}
