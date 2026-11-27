import { Component, OnInit } from '@angular/core';
import { TaskService } from '../../Services/task.service';
import { ProjectService } from '../../../Project/Services/project.service';
import { AuthService } from '../../../Auth/Services/auth.service';
import { CreateTaskRequest, Task, TaskItemStatus, TaskPriority ,UpdateTaskRequest} from '../../Models/task';
import { Project, ProjectMember } from '../../../Project/Models/Project';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-task',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './task.component.html',
  styleUrl: './task.component.css'
})
export class TaskComponent implements OnInit {

  tasks:Task[]=[];
  projects:Project[]=[];
  projectMembers:ProjectMember[]=[];

  loading=false;
  saving=false;
  showform=false;
  errorMessage='';
  successMessage='';

  formData:CreateTaskRequest=this.emptyform();

  priorities: TaskPriority[]=['Low','Medium','High'];
  status:TaskItemStatus[]=['Pending','InProgress','Completed'];

  editingtaskid:number | null=null;
  selectedProjectId: number | null = null;

  constructor(private taskservice:TaskService,private projectservice:ProjectService,private authservice:AuthService){}

  ngOnInit(): void {
    this.loadTasks();
    this.loadProjects();
  }

  get role():string | null{
    return this.authservice.getRole();
  }

  get isteammember():boolean{
    return this.role==='TeamMember';
  }

  get CancreateTask():boolean{
    return this.role==='Admin' || this.role==='ProjectManager';
  }

  loadTasks():void{
    this.loading=true;
    this.errorMessage='';

    this.taskservice.getAll().subscribe({
      next:(task)=>{
        this.tasks=task;
        this.loading=false;
      },
      error:(error)=>{
        this.errorMessage=error.error?.message || 'could not load tasks';
        this.loading=false;
      }
    });
  }

  loadProjects():void{
    this.errorMessage="";
    this.loading=true;

    this.projectservice.getAll().subscribe({
      next:(project)=>{
        this.projects=project;
        this.loading=false;
      },
      error:()=>{
        this.errorMessage='could not load projects';

      }
    });
  }

  saveTask():void{
    this.errorMessage='';
    this.successMessage='';

    if(!this.formData.projectId || !this.formData.assignedTo || !this.formData.title.trim() || !this.formData.dueDate){
      this.errorMessage='please fill in all fields';
      return;
    }

    this.saving=true;

    if(this.editingtaskid!==null){
      const updateRequest:UpdateTaskRequest={
        assignedTo:this.formData.assignedTo,
        title:this.formData.title.trim(),
        description:this.formData.description.trim(),
        priority:this.formData.priority,
        status:this.formData.status,
        dueDate:`${this.formData.dueDate}T00:00:00`
      };
      this.taskservice.update(this.editingtaskid,updateRequest).subscribe({
        next:()=>{
          this.saving=false;
          this.showform=false;
          this.editingtaskid=null;
          this.successMessage='task updated successfully';
          this.filterByProject();
        },
        error:(error)=>{
          this.saving=false;
          this.errorMessage=error.error?.message || 'could not update task';
        }
      });
      return;
    }
    const request:CreateTaskRequest={
      ...this.formData,
      title:this.formData.title.trim(),
      description:this.formData.description.trim(),
      dueDate:`${this.formData.dueDate}T00:00:00`
    };

    this.taskservice.create(request).subscribe({
      next:()=>{
        this.saving=false;
        this.showform=false;
        this.successMessage='Task created successfully';
        this.filterByProject();

      },
      error:(error)=>{
        this.saving=false;
        this.errorMessage=error.error?.message || 'could not create task';
      }
    });
  }

    cancelform():void{
      this.showform=false;
      this.editingtaskid=null;
      this.errorMessage='';
    }

    getprojectname(projectid:number):string{
      const project=this.projects.find(p=>p.projectId===projectid);
      return project?.projectName || `Project #${projectid}`;
    }



  openCreateForm():void{
    this.editingtaskid=null;
    this.formData=this.emptyform();
    this.projectMembers=[];
    this.errorMessage='';
    this.successMessage='';
    this.showform=true;
  }

  onprojectchange():void{
    this.projectMembers=[];
    if(!this.formData.projectId){
      return;
    }
    this.projectservice.getMember(this.formData.projectId).subscribe({
      next:(members)=>{
        this.projectMembers=members;
      },
      error:()=>{
        this.errorMessage='could not load members';
      }
    });
    
  }



  private emptyform():CreateTaskRequest{
    return{
      projectId:0,assignedTo:0,title:'',description:'',priority:'Medium',status:'Pending',dueDate:''
    };
  }

  editTask(task:Task):void{
    this.errorMessage='';
    this.successMessage='';
    this.showform=true;
    this.editingtaskid=task.taskId;

    this.formData={
      projectId:task.projectId,
      assignedTo:task.assignedTo,
      title:task.title,
      description:task.description || '',
      priority:task.priority,
      status:task.status,
      dueDate:task.dueDate.substring(0,10)
    };

    this.projectMembers=[];

    this.projectservice.getMember(task.projectId).subscribe({
      next:(members)=>{
        this.projectMembers=members;
      },
      error:()=>{
        this.errorMessage='could not load members!';
      }
    });

  }

  filterByProject():void{
    this.errorMessage='';
    this.loading=true;
    if(this.selectedProjectId===null){
      this.loadTasks();
      return;
    }

    this.taskservice.getByProject(this.selectedProjectId).subscribe({
      next:(tasks)=>{
        this.tasks=tasks;
        this.loading=false;
      },
      error:(error)=>{
        this.errorMessage=error.error?.message || 'could not load projects';
        this.loading=false;
      }
    });
  }

  resetprojectfilter():void{
    this.selectedProjectId=null;
    this.loadTasks();
  }

  deleteTask(task:Task):void{
    const confirmed=confirm(`Are you sure you want to delete "${task.title}"?`);

    if(!confirmed){
      return;
    }

    this.errorMessage='';
    this.successMessage='';

    this.taskservice.delete(task.taskId).subscribe({
      next:()=>{
        this.successMessage='task deleted successfully';
        this.filterByProject();
      },
      error:error=>{
        this.errorMessage=error.error?.message || 'could not delete task';
      }
    });
  }

  updatetaskstatus(task:Task,status:TaskItemStatus):void{
    this.errorMessage='';
    this.successMessage='';

    this.taskservice.updatestatus(task.taskId,status).subscribe({
      next:()=>{
        this.successMessage='Task status updated successfully';
        this.loadTasks();
      },
      error:error=>{
        this.errorMessage=error.error?.message || 'could not update task status';
      }
    });
  }
}
