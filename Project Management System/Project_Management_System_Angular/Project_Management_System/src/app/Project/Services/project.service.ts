import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { CreateProjectRequest, Project, UpdateProjectRequest,ProjectMember } from '../Models/Project';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {

  private url=`${environment.apiUrl}/Project`;
  constructor(private http:HttpClient) { }

  getAll():Observable<Project[]>{
    return this.http.get<Project[]>(this.url);
  }

  getById(id:number):Observable<Project>{
    return this.http.get<Project>(`${this.url}/${id}`);
  }

  create(data:CreateProjectRequest):Observable<Project>{
    return this.http.post<Project>(this.url,data);
  }

  update(id:number,data:UpdateProjectRequest):Observable<unknown>{
    return this.http.put(`${this.url}/${id}`,data);
  }

  delete(id:number):Observable<unknown>{
    return this.http.delete(`${this.url}/${id}`);
  }

  getMember(projectId:number):Observable<ProjectMember[]>
  {
    return this.http.get<ProjectMember[]>(`${this.url}/${projectId}/members`)
  }

  addMember(projectId:number,userId:number):Observable<unknown>{
    return this.http.post(`${this.url}/${projectId}/members/${userId}`,{});
  }
}
