import { Routes } from '@angular/router';
import { LoginComponent } from './Auth/Components/login/login.component';
import { DashboardComponent } from './dashboard/Components/dashboard/dashboard.component';
import { authGuard } from './Guards/auth.guard';
import { LayoutComponent } from './Layout/Components/layout/layout.component';
import { UserComponent } from './User/Components/user/user.component';
import { adminGuard } from './User/Guards/admin.guard';
import { ProjectComponent } from './Project/Components/project/project.component';
import { TaskComponent } from './Task/Components/task/task.component';
import { RegisterComponent } from './Auth/Components/register/register.component';

export const routes: Routes = [
    {path:'',redirectTo:'login',pathMatch:'full'},
    {path:'login',component:LoginComponent},
    {path:'register',component:RegisterComponent},
    {path:'',component:LayoutComponent,canActivate:[authGuard],children:[
        {path:'dashboard',component:DashboardComponent},
        {path:'users',component:UserComponent,canActivate:[adminGuard]},
        {path:'projects',component:ProjectComponent},
        {path:'tasks',component:TaskComponent}
    ]},
    { path: '**',redirectTo: 'login'}

];
