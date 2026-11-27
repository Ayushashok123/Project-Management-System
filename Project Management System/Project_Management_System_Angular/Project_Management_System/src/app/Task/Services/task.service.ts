import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateTaskRequest, Task, TaskItemStatus, UpdateTaskRequest } from '../Models/task';

@Injectable({
  providedIn: 'root'
})
export class TaskService {

  private Url=`${environment.apiUrl}/Task`

  constructor(private http:HttpClient) { }

  getAll():Observable<Task[]>{
    return this.http.get<Task[]>(this.Url);
  }

  getByProject(projectid:number):Observable<Task[]>{
    return this.http.get<Task[]>(`${this.Url}/project/${projectid}`);
  }

  create(data:CreateTaskRequest):Observable<Task>{
    return this.http.post<Task>(this.Url,data);
  }

  getById(id:number):Observable<Task>{
    return this.http.get<Task>(`${this.Url}/${id}`);
  }

  update(id:number,data:UpdateTaskRequest):Observable<unknown>{
    return this.http.put(`${this.Url}/${id}`,data);
  }

  delete(id:number):Observable<unknown>{
    return this.http.delete(`${this.Url}/${id}`);
  }

  updatestatus(id:number,status:TaskItemStatus):Observable<unknown>{
    return this.http.put(`${this.Url}/${id}/status`,{status:status});
  }
}
