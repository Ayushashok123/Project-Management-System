import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../Auth/Services/auth.service';

export const adminGuard: CanActivateFn = () => {

  const authservice=inject(AuthService);
  const router=inject(Router);

  if(!authservice.isLoggedIn()){
    return router.createUrlTree(['/login']);
  }

  if(authservice.getRole()=='Admin'){
    return true;
  }

  return router.createUrlTree(['/dashboard']);
};
