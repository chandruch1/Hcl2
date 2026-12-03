import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CustomerRegisterdto, CustomerResponsedto } from '../../Auth/customer-register/customer-register';


@Injectable({
  providedIn: 'root'
})
export class Register {

  private http = inject(HttpClient);

  private Url = 'http://localhost:5169/api/Auth';

  RegisterCustomer(data: CustomerRegisterdto): Observable<CustomerResponsedto> {
    return this.http.post<CustomerResponsedto>(
      `${this.Url}/customer-Register`,
      data
    );

  }
}