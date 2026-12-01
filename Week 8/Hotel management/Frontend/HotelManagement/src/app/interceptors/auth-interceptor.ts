import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Token } from '../services/token';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
   const TokenService = inject(Token);
   const token = TokenService.getToken();
   if(token){
    const cloneReq = req.clone({
      setHeaders : {
        Authorization : `Bearer ${token}`
      }
    });
    return next(cloneReq);
   }
   return next(req);
};
