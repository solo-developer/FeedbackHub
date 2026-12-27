import { TicketPriority } from '../types/feedback/TicketPriority';
import { ServiceResponseType } from '../types/ServiceResponseType';
import api from '../utils/HttpMiddleware';
import { isSuccess, parseData, parseMessage, parseResponseType } from '../utils/HttpResponseParser';

/** Calendar days by priority. A missing priority has no target. */
export type ResponseTargets = Partial<Record<keyof typeof TicketPriority, number>>;

export const getResponseTargetsAsync = async (): Promise<ServiceResponseType<ResponseTargets>> => {
  try {
    const response = await api.get('/response-targets');
    return isSuccess(response)
      ? { Success: true, Data: parseData<ResponseTargets>(response) } as ServiceResponseType<ResponseTargets>
      : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<ResponseTargets>;
  } catch {
    return { Success: false, Message: 'Failed to get response targets', ResponseType: 'error' };
  }
};

export const saveResponseTargetsAsync = async (targets: ResponseTargets): Promise<ServiceResponseType<any>> => {
  try {
    const response = await api.post('/response-targets', targets);
    return isSuccess(response)
      ? { Success: true } as ServiceResponseType<any>
      : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<any>;
  } catch {
    return { Success: false, Message: 'Failed to save response targets', ResponseType: 'error' };
  }
};
