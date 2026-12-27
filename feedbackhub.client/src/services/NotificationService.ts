import { NotificationListDto } from '../types/notification/NotificationDto';
import { ServiceResponseType } from '../types/ServiceResponseType';
import api from '../utils/HttpMiddleware';
import { isSuccess, parseData, parseMessage, parseResponseType } from '../utils/HttpResponseParser';

/** Sent on the window when notifications were read, so the bell can update. */
export const NOTIFICATIONS_READ = 'fh:notifications-read';

export const getNotificationsAsync = async (): Promise<ServiceResponseType<NotificationListDto>> => {
  try {
    const response = await api.get('/notifications');
    return isSuccess(response)
      ? { Success: true, Data: parseData<NotificationListDto>(response) } as ServiceResponseType<NotificationListDto>
      : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<NotificationListDto>;
  } catch {
    return { Success: false, Message: 'Failed to get notifications', ResponseType: 'error' };
  }
};

/** Marks the notifications of one ticket as read, or all of them. Failing is harmless, so it is not reported. */
export const markNotificationsReadAsync = async (feedbackId?: number) => {
  try {
    await api.post('/notifications/read', { FeedbackId: feedbackId });
    window.dispatchEvent(new Event(NOTIFICATIONS_READ));
  } catch (err) {
    console.error('Failed to mark notifications as read', err);
  }
};
