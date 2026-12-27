import { ApplicationDto } from "../application/ApplicationDto";
import { AdminUserApplicationAccessDto } from "./CreateAdminUserDto";

export interface UserDetailDto {
    Id: number;
    Username: string;
    Email: string;
    Fullname: string;
    IsDeleted: boolean;
}

export interface ClientUserDetailDto extends UserDetailDto {
    Client: string;
    ClientId ? : number;
    Applications: ApplicationDto[];
    CanViewAllTickets: boolean;
    Accesses: AdminUserApplicationAccessDto[];
}

export interface UpdateAdminAccessDto {
    UserId: number;
    CanViewAllTickets: boolean;
    Accesses: AdminUserApplicationAccessDto[];
}

export interface UserProfileDto {
    Id: number;
    Username: string;
    Email: string;
    Fullname: string;
    Role : string;
    Client: string;
    AvatarBase64? : string;
    Applications : string[];
}

export interface ApplicationAccessDto{
    UserId : number;
    ApplicationIds : number[];
}