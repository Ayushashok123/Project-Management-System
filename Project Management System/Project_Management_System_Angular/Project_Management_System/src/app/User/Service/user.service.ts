import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UpdateUserRoleRequest, User } from '../Models/user';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private apiUrl=`${environment.apiUrl}/Users`;

  constructor(private http:HttpClient) { }

  getAll():Observable<User[]>{
    return this.http.get<User[]>(this.apiUrl);
  }

  updateRole(userId:number,data:UpdateUserRoleRequest):Observable<unknown>{
    return this.http.put(`${this.apiUrl}/${userId}/role`,data);
  }


}
