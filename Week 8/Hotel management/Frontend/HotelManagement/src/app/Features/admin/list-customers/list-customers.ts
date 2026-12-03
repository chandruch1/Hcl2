import { Component, inject, signal } from '@angular/core';
import { SafeResourceUrl } from '@angular/platform-browser';
import { CustomerService } from '../../../services/admin/customer-service';

export interface ListCustomersDto{
  email : string ,
  id : number,
  isActive : boolean,
  role : string,
  userName : string
}

@Component({
  imports: [],
  selector: 'app-list-customers',
  styleUrl: './list-customers.css',
  templateUrl: './list-customers.html',
})
export class ListCustomers {
  Customers = signal<ListCustomersDto[]>([]);

  private CustomerService = inject(CustomerService);

  ngOnInit() : void {
    this.ListCustomer();
  }

  ListCustomer() : void {
    this.CustomerService.ListCustomers().subscribe({
      next : (Response : ListCustomersDto[])=>{
        this.Customers.set(Response);
        console.log(Response)
      },
      error : (err)=>{
        console.log('Error :',err);
      }
    })
  }
}
