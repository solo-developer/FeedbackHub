export interface NotificationDto {
  Id: number;
  FeedbackId: number;
  TicketId: number;
  Title: string;
  Message: string;
  CreatedAt: string;
  IsRead: boolean;
}

export interface NotificationListDto {
  UnreadCount: number;
  Items: NotificationDto[];
}
