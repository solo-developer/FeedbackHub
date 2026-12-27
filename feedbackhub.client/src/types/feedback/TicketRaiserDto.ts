/** A client user and an application they can raise tickets for. */
export interface TicketRaiserDto {
  UserId: number;
  User: string;
  ClientId: number;
  Client: string;
  ApplicationId: number;
  Application: string;
}
