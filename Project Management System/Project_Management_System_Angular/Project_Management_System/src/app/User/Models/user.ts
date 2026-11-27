import { UserRole } from "../../Auth/Models/auth";


export interface User {
  userId: number;
  name: string;
  email: string;
  role: UserRole;
}

export type AssignableUserRole = Exclude<UserRole, 'Admin'>;

export interface UpdateUserRoleRequest {
  role: AssignableUserRole;
}