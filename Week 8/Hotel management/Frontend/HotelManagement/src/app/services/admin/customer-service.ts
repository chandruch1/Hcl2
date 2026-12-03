import { HttpClient } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { ListCustomersDto } from '../../Features/admin/list-customers/list-customers';
import { Observable } from 'rxjs';

@Injectable({
    providedIn : 'root'
})
export class CustomerService {

    private ApiUrl = `${environment.apiUrl}/User`

    private http = inject(HttpClient);

    ListCustomers() : Observable<ListCustomersDto[]> {
        return this.http.get<ListCustomersDto[]>(`${this.ApiUrl}`);
    }
}
