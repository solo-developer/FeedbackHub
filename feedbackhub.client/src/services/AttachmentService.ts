import { ServiceResponseType } from "../types/ServiceResponseType";
import api from "../utils/HttpMiddleware";
import { isSuccess, parseMessage, parseResponseType } from "../utils/HttpResponseParser";



export const getAttachmentFileAsync = async (identifier: string): Promise<ServiceResponseType<Blob>> => {
    try {
        const response = await api.get(`/attachments/${identifier}/download`, { responseType: 'blob' });
        return { Success: true, Data: response.data } as ServiceResponseType<Blob>;
    } catch (err) {
        return { Success: false, Message: 'The file could not be loaded. It may have been removed.', ResponseType: 'error' };
    }
};

export const saveFile = (file: Blob, name: string) => {
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(file);
    link.setAttribute('download', name);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    window.URL.revokeObjectURL(link.href);
};

export const deleteAttachmentAsync = async (identifier: string): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.delete(`/attachments/${identifier}/remove`);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to remove attachment', ResponseType: 'error' };
    }
};
