import { TicketBreakdownDto } from '../types/client/TicketBreakdown';
import { ClientDto } from '../types/client/ClientDto';
import { SaveClientDto } from '../types/client/SaveClientDto';
import { ServiceResponseType } from '../types/ServiceResponseType';
import api  from '../utils/HttpMiddleware';
import { isSuccess, parseMessage, parseData, parseResponseType } from '../utils/HttpResponseParser';

export const fetchClients = async (): Promise<ServiceResponseType<ClientDto[]>> => {
    try {
      const response = await api.get('/client');
  
      if (isSuccess(response)) {
        return  {Success:true, Data: parseData<ClientDto[]>(response) } as ServiceResponseType<ClientDto[]>;
      } 
      else {
        return { Success: false,  ResponseType : parseResponseType(response), Message : parseMessage(response)} as ServiceResponseType<ClientDto[]>;
      }
    } catch (err) {
      return { Success: false, Message: 'Failed to load client organizations', ResponseType:'error' };
    }
  };

  export const deleteClientAsync = async (clientId : number): Promise<ServiceResponseType<any>> => {
    try {
      const response = await api.delete(`/client/${clientId}`);
  
      if (isSuccess(response)) {
        return  {Success:true, Data: parseData<any>(response) } as ServiceResponseType<any>;
      } 
      else {
        return { Success: false,  ResponseType : parseResponseType(response), Message : parseMessage(response)} as ServiceResponseType<any>;
      }
    } catch (err) {
      return { Success: false, Message: 'Failed to delete client', ResponseType:'error' };
    }
  };

  export const saveClientAsync = async (dto : SaveClientDto): Promise<ServiceResponseType<any>> => {
    try {
      const response = await api.post(`/client`, dto);
  
      if (isSuccess(response)) {
        return  {Success:true, Data: parseData<any>(response) } as ServiceResponseType<any>;
      } 
      else {
        return { Success: false,  ResponseType : parseResponseType(response), Message : parseMessage(response)} as ServiceResponseType<any>;
      }
    } catch (err) {
      return { Success: false, Message: 'Failed to save client', ResponseType:'error' };
    }
  };

  export const editClientAsync = async (dto : SaveClientDto): Promise<ServiceResponseType<any>> => {
    try {
      const response = await api.put(`/client`,dto);
  
      if (isSuccess(response)) {
        return  {Success:true, Data: parseData<any>(response) } as ServiceResponseType<any>;
      } 
      else {
        return { Success: false,  ResponseType : parseResponseType(response), Message : parseMessage(response)} as ServiceResponseType<any>;
      }
    } catch (err) {
      return { Success: false, Message: 'Failed to update client', ResponseType:'error' };
    }
  };

const getBreakdownAsync = async (address: string): Promise<ServiceResponseType<TicketBreakdownDto[]>> => {
  try {
    const response = await api.get(address);
    return isSuccess(response)
      ? { Success: true, Data: parseData<TicketBreakdownDto[]>(response) } as ServiceResponseType<TicketBreakdownDto[]>
      : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<TicketBreakdownDto[]>;
  } catch {
    return { Success: false, Message: 'Failed to load the client overview', ResponseType: 'error' };
  }
};

/** Ticket figures for each client. */
export const getClientOverviewAsync = () => getBreakdownAsync('/clients/overview');

/** Ticket figures for each application of a client. */
export const getClientApplicationsOverviewAsync = (clientId: number) => getBreakdownAsync(`/clients/${clientId}/overview`);
