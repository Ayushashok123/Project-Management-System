import { inject } from '@angular/core';
import { CanActivateFn,Router } from '@angular/router';
import { AuthService } from '../Auth/Services/auth.service';

export const authGuard: CanActivateFn = () => {


  const authservice=inject(AuthService);
  const router=inject(Router);

  if(authservice.isLoggedIn()){
    return true;
  }

  router.navigate(['/login']);


  return false;
};
