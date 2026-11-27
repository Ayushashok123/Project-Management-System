import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../Services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {

  errormessage='';
  successmessage='';
  loading=false;

  registerForm=this.fb.nonNullable.group({
    name:['',[Validators.required,Validators.maxLength(100)]],
    email:['',[Validators.required,Validators.email]],
    password:['',[Validators.required,Validators.minLength(5)]]
  });

  constructor(private fb:FormBuilder,private authservice:AuthService,private router:Router){}

  onsubmit():void{
    this.errormessage='';
    this.successmessage='';

    if(this.registerForm.invalid){
      this.registerForm.markAllAsTouched();
      return;
    }

    this.loading=true;
    const data=this.registerForm.getRawValue();

    this.authservice.register({
      name:data.name.trim(),
      email:data.email.trim(),
      password:data.password
    }).subscribe({
      next:(response)=>{
        this.loading=false;
        this.successmessage=typeof response==='string' ? response : 'Registration successful';
        this.registerForm.reset();
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 1200);
      },
      error:(error)=>{
        this.loading=false;
        const message=error.error;
        if(typeof message==='string' && message.toLowerCase().includes('email already exist')){
          this.errormessage='This email is already registered';
        }
        else{
          this.errormessage=typeof message==='string'? message:'Registration failed! please try again'
        }
      }
    });
  }

}
