import { ClientDto } from "../client/ClientDto";

export interface RegistrationRequestDto {
    Id: number;
    Name: string;
    Email: { Value: string };
    IsUser: boolean;
    RequestedAt : Date;
    Client : ClientDto
  }