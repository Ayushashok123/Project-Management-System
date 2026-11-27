export type ProjectStatus=| 'Pending' | 'InProgress' | 'Completed';

export interface Project {
  projectId: number;
  projectName: string;
  description: string;
  startDate: string;
  endDate: string;
  status: ProjectStatus;
  createdBy: number;
  createdDate: string;
}

export interface CreateProjectRequest {
  projectName: string;
  description: string;
  startDate: string;
  endDate: string;
  status: ProjectStatus;
}

export type UpdateProjectRequest=CreateProjectRequest;

export interface ProjectMember{
  projectId:number;
  userId:number;
  name:string;
  user?:{
    userId:number;
    name:string;
    email:string;
    role:string;
  }
}
