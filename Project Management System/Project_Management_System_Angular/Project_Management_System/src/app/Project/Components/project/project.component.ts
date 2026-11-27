import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateProjectRequest, Project, ProjectMember } from '../../Models/Project';
import { AuthService } from '../../../Auth/Services/auth.service';
import { ProjectService } from '../../Services/project.service';
import { HttpErrorResponse } from '@angular/common/http';
import { UserService } from '../../../User/Service/user.service';
import { User } from '../../../User/Models/user';

@Component({
  selector: 'app-project',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './project.component.html',
  styleUrl: './project.component.css'
})
export class ProjectComponent implements OnInit {

  projects:Project[]=[];
  loading=false;
  saving=false;

  errorMessage='';
  successMessage='';
  showForm=false;
  editingProjectid:number | null=null;
  role:string | null=null;
  formData:CreateProjectRequest=this.emptyform();


  //members

  selectedprojectformembers:Project | null=null;
  projectmembers:ProjectMember[]=[];
  allusers:User[]=[];
  selectuserid:number | null=null;
  membersLoading=false;
  membererrormessage='';
  membersuccessmessage='';

  constructor(private authservice:AuthService,private projectservice:ProjectService,private userservice:UserService){}

  ngOnInit(): void {
    this.role=this.authservice.getRole();
    this.loadprojects();
  }

  loadprojects():void{
    this.loading=true;
    this.errorMessage='';

    this.projectservice.getAll().subscribe({
      next:projects=>{
        this.projects=projects;
        this.loading=false;
      },
      error:error=>{
        this.errorMessage=this.getErrorMessage(error,'unable to load projects');
        this.loading=false;
      }
    });
  }

  get canManageProjects():boolean{
    return this.role=='Admin' || this.role=='ProjectManager';
  }

  get candeleteproject():boolean{
    return this.role=='Admin';
  }
  
  emptyform():CreateProjectRequest{
    return{
      projectName:'',description:'',startDate:'',endDate:'',status:'Pending'
    };
  }


  opencreateform():void{
    this.editingProjectid=null;
    this.formData=this.emptyform();
    this.errorMessage='';
    this.successMessage='';
    this.showForm=true;
  }


  editproject(project:Project):void{
    this.editingProjectid=project.projectId;
    this.formData={
      projectName:project.projectName,
      description:project.description,
      startDate:project.startDate.substring(0,10),
      endDate:project.endDate.substring(0,10),
      status:project.status
    };
    this.errorMessage='';
    this.successMessage='';
    this.showForm=true;
  }


  cancelform():void{
    this.showForm=false;
    this.editingProjectid=null;
    this.formData=this.emptyform();
  }

  saveproject():void{
    this.errorMessage='';
    this.successMessage='';

    if(!this.formData.projectName.trim() || !this.formData.description.trim()
       || !this.formData.startDate || !this.formData.endDate){
      this.errorMessage='please fill all the required fields';
    return;
  }

  if(this.formData.endDate < this.formData.startDate){
    this.errorMessage='End date cannot be before start date';
    return;
  }

  this.saving=true;

  const request:CreateProjectRequest={
    ...this.formData,
    projectName:this.formData.projectName.trim(),
    description:this.formData.description.trim(),
    startDate:`${this.formData.startDate}T00:00:00`,
    endDate:`${this.formData.endDate}T00:00:00`
  };
  if(this.editingProjectid===null){
    this.projectservice.create(request).subscribe({
      next:()=>{
        this.saving=false;
        this.showForm=false;
        this.successMessage='Project created successfully';
        this.loadprojects();
      },
      error:error=>{
        this.saving=false;
        this.errorMessage=this.getErrorMessage(error,'unable to create project');
      }
    });
  }else{
    const id=this.editingProjectid;
    this.projectservice.update(id,request).subscribe({
      next: ()=>{
        this.saving=false;
        this.showForm=false;
        this.successMessage='Project Updated Successfully';
        this.loadprojects();
      },
      error:error=>{
        this.saving=false;
        this.errorMessage=this.getErrorMessage(error,'unable to update projects');
      }
    });
  }
  }


  deleteproject(project:Project):void{
    const confirmed=confirm(`Are you sure you want to delete "${project.projectName}"?`);

    if(!confirmed){
      return;
    }

    this.errorMessage='';
    this.successMessage='';

    this.projectservice.delete(project.projectId).subscribe({
      next:()=>{
        this.successMessage='Project deleted successfully';
        this.loadprojects();
      },
      error:error=>{
        this.errorMessage=this.getErrorMessage(error,'unable to delete project');
      }
    });
  }

  //members
  openMembers(project:Project):void{
    this.selectedprojectformembers=project;
    this.projectmembers=[];
    this.allusers=[];
    this.selectuserid=null;
    this.membererrormessage='';
    this.membersuccessmessage='';
    this.membersLoading=true;

    this.projectservice.getMember(project.projectId).subscribe({
      next:(member)=>{
        this.projectmembers=member;
        this.membersLoading=false;
      },
      error:()=>{
        this.membererrormessage='could not load project members';
        this.membersLoading=false;
      }
    });
    
    this.userservice.getAll().subscribe({
      next:(users)=>{
        this.allusers=users;
      },
      error:()=>{
        this.membererrormessage='could not load users';
      }
  
    });
  }

  getavailableusers():User[] {
    const assigneduserid=this.projectmembers.map(member=>member.userId);
    return this.allusers.filter(user=>user.role==='TeamMember' && !assigneduserid.includes(user.userId));
  }

  addselectedmember():void{
    if(!this.selectedprojectformembers ||this.selectuserid==null){
      this.membererrormessage='please select a user';
      return;
    }

    const projectId=this.selectedprojectformembers.projectId;
    const userid=Number(this.selectuserid);

    this.membererrormessage='';
    this.membersuccessmessage='';

    this.projectservice.addMember(projectId,userid).subscribe({
      next:()=>{
        this.membersuccessmessage='member added successfully';
        this.selectuserid=null;
        this.openMembers(this.selectedprojectformembers!);
      },
      error:(error)=>{
        this.membererrormessage=error.error?.message || 'could not add members';
      }
    });
  }

  closeMembers():void{
    this.selectedprojectformembers=null;
    this.projectmembers=[];
    this.allusers=[];
    this.membererrormessage='';
    this.membersuccessmessage='';
  }

  private getErrorMessage(
    error: HttpErrorResponse,fallback: string ): string {
    if (error.status === 0) {
      return 'Cannot connect to the API. Check that your backend is running.';
    }

    if (error.status === 401) {
      return 'Your session has expired. Please log in again.';
    }

    if (error.status === 403) {
      return 'You do not have permission to perform this action.';
    }

    const message = error.error?.message;

    return typeof message === 'string' && message.length > 0
      ? message
      : fallback;
  }
}
