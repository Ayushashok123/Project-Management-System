import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DashboardSummary } from '../Models/dashboard';



@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private url=`${environment.apiUrl}/Dashboard/Summary`;
  constructor(private http:HttpClient) { }

  getSummary():Observable<DashboardSummary>{
    return this.http.get<DashboardSummary>(this.url);
  }
}
