export type TaskPriority='Low' | 'Medium' | 'High';

export type TaskItemStatus='Pending' | 'InProgress' | 'Completed';

export interface Task{
    taskId:number;
    projectId:number;
    assignedTo:number;
    assignedUserName:string;
    title:string;
    description:string;
    priority:TaskPriority;
    status:TaskItemStatus;
    dueDate:string;
    createdDate:string;
}

export interface CreateTaskRequest{
    projectId:number;
    assignedTo:number;
    title:string;
    description:string;
    priority:TaskPriority;
    status:TaskItemStatus;
    dueDate:string;
}

export interface UpdateTaskRequest{
    assignedTo:number;
    title:string;
    description:string;
    priority:TaskPriority;
    status:TaskItemStatus;
    dueDate:string;
}