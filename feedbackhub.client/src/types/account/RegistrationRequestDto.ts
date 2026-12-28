import { ClientDto } from "../client/ClientDto";

export interface RegistrationRequestDto {
    Id: number;
    Name: string;
    Email: { Value: string };
    IsUser: boolean;
    RequestedAt : Date;
    /** As typed by the person. Missing on older requests, which have a client instead. */
    CompanyName?: string;
    Client?: ClientDto
  }