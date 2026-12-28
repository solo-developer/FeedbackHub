import { faL } from '@fortawesome/free-solid-svg-icons';
import { FeedbackBulkUpdateDto, FeedbackBulkUpdateResultDto } from '../types/feedback/FeedbackBulkUpdateDto';
import { BoardFeedbackDto } from '../types/feedback/BoardFeedbackDto';
import { FilterOption } from '../types/feedback/DateFilterRange';
import { FeedbackAttachmentDto } from '../types/feedback/FeedbackAttachmentDto';
import { FeedbackBasicDetailDto, FeedbackDto, TicketToAnswerDto } from '../types/feedback/FeedbackBasicDetailDto';
import { FeedbackCommentDto } from '../types/feedback/FeedbackCommentDto';
import { FeedbackSummaryDto } from "../types/feedback/FeedbackSummary";
import { AdminFeedbackFilterDto, FeedbackFilterDto, TicketSearchDto } from '../types/feedback/FeedbackFilterDto';
import { FeedbackLinkDto } from '../types/feedback/FeedbackLinkDto';
import { FeedbackRevisionDto } from '../types/feedback/FeedbackRevisionDto';
import { FeedbackStatusUpdateDto } from '../types/feedback/FeedbackStatusUpdateDto';
import { FeedbackUpdateDto } from '../types/feedback/FeedbackUpdateDto';
import { TicketRaiserDto } from '../types/feedback/TicketRaiserDto';
import { LinkFeedbackDto, UnlinkFeedbackDto } from '../types/feedback/UnlinkFeedbackDto';
import { GenericDropdownDto } from '../types/GenericDropdownDto';
import { PaginatedDataResponseDto } from '../types/PaginatedDataResponseDto';
import { ServiceResponseType } from '../types/ServiceResponseType';
import api from '../utils/HttpMiddleware';
import { isSuccess, parseMessage, parseData, parseResponseType } from '../utils/HttpResponseParser';

/** Raises a ticket and returns its id. Admins raise it for a client user. */
export const saveNewFeedbackAsync = async (dto: FormData, isForClient = false): Promise<ServiceResponseType<number>> => {
    try {
        const response = await api.post(isForClient ? '/admin/feedback/new' : '/feedback/new', dto);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<number>(response) } as ServiceResponseType<number>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<number>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to save feedback', ResponseType: 'error' };
    }
};

export const getAsync = async (dto: FeedbackFilterDto, isForExport:boolean =false): Promise<ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>> => {
    try {
        const payload={
            ...dto,
            isForExport
        }
        const response = await api.post('/feedbacks', payload);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<PaginatedDataResponseDto<FeedbackBasicDetailDto>>(response) } as ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get feedbacks', ResponseType: 'error' };
    }
};

export const getForAdminAsync = async (dto: AdminFeedbackFilterDto, isForExport:boolean=false): Promise<ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>> => {
    try {
        const payload={
            ...dto,
            isForExport
        };
        const response = await api.post('/admin/feedbacks', payload);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<PaginatedDataResponseDto<FeedbackBasicDetailDto>>(response) } as ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get feedbacks', ResponseType: 'error' };
    }
};

/** Tickets matching a typed search, such as "status:open priority:high,critical". */
export const searchTicketsAsync = async (dto: TicketSearchDto): Promise<ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>> => {
    try {
        const response = await api.post('/feedbacks/search', dto);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<PaginatedDataResponseDto<FeedbackBasicDetailDto>>(response) } as ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<PaginatedDataResponseDto<FeedbackBasicDetailDto>>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to search tickets', ResponseType: 'error' };
    }
};

/** The client's own tickets, in any application, that wait for their reply or confirmation. */
export const getNeedsAttentionAsync = async (): Promise<ServiceResponseType<PaginatedDataResponseDto<TicketToAnswerDto>>> => {
    try {
        const response = await api.get('/feedbacks/needs-attention');
        return isSuccess(response)
            ? { Success: true, Data: parseData<PaginatedDataResponseDto<TicketToAnswerDto>>(response) } as ServiceResponseType<PaginatedDataResponseDto<TicketToAnswerDto>>
            : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<PaginatedDataResponseDto<TicketToAnswerDto>>;
    } catch {
        return { Success: false, Message: 'Failed to get the tickets that need your attention', ResponseType: 'error' };
    }
};

/** Tickets in the selected application with a title like the given one. */
export const getSimilarTicketsAsync = async (title: string): Promise<ServiceResponseType<FeedbackBasicDetailDto[]>> => {
    try {
        const response = await api.get('/feedbacks/similar', { params: { title } });
        return isSuccess(response)
            ? { Success: true, Data: parseData<FeedbackBasicDetailDto[]>(response) } as ServiceResponseType<FeedbackBasicDetailDto[]>
            : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackBasicDetailDto[]>;
    } catch {
        return { Success: false, Message: 'Failed to look for similar tickets', ResponseType: 'error' };
    }
};

export const getFeedbackByIdAsync = async (id: number): Promise<ServiceResponseType<FeedbackDto>> => {
    try {
        const response = await api.get(`/feedback/${id}`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackDto>(response) } as ServiceResponseType<FeedbackDto>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackDto>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get feedback detail', ResponseType: 'error' };
    }
};


export const updateFeedbackAsync = async (dto: FeedbackUpdateDto): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.post('/feedback/update', dto);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response), Data: parseData<any>(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to update feedback', ResponseType: 'error' };
    }
};


export const addFeedbackCommentAsync = async (dto: any): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.post('/feedback/comment', dto);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to save comment', ResponseType: 'error' };
    }
};

export const getCommentsAsync = async (feedbackId: number): Promise<ServiceResponseType<FeedbackCommentDto[]>> => {
    try {
        const response = await api.get(`/feedbacks/${feedbackId}/comments`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackCommentDto[]>(response) } as ServiceResponseType<FeedbackCommentDto[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackCommentDto[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get comments', ResponseType: 'error' };
    }
};


export const getAttachmentsAsync = async (feedbackId: number): Promise<ServiceResponseType<FeedbackAttachmentDto[]>> => {
    try {
        const response = await api.get(`/feedbacks/${feedbackId}/attachments`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackAttachmentDto[]>(response) } as ServiceResponseType<FeedbackAttachmentDto[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackAttachmentDto[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get attachments', ResponseType: 'error' };
    }
};


export const saveFeedbackAttachments = async (dto: FormData): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.post('/feedback/attachments', dto);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to upload attachments', ResponseType: 'error' };
    }
};

export const getSummaryAsync = async (dateRange: FilterOption, clientId?: number): Promise<ServiceResponseType<FeedbackSummaryDto>> => {
    try {
        const response = await api.get('/feedbacks/summary', { params: { DateRange: dateRange, ClientId: clientId } });

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackSummaryDto>(response) } as ServiceResponseType<FeedbackSummaryDto>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackSummaryDto>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to load the dashboard', ResponseType: 'error' };
    }
};

export const getBoardFeedbacksAsync = async (): Promise<ServiceResponseType<BoardFeedbackDto[]>> => {
    try {
        const response = await api.get(`/feedback/board`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<BoardFeedbackDto[]>(response) } as ServiceResponseType<BoardFeedbackDto[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<BoardFeedbackDto[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get feedbacks', ResponseType: 'error' };
    }
};

export const getBoardBacklogsAsync = async (): Promise<ServiceResponseType<BoardFeedbackDto[]>> => {
    try {
        const response = await api.get(`/feedback/backlogs`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<BoardFeedbackDto[]>(response) } as ServiceResponseType<BoardFeedbackDto[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<BoardFeedbackDto[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get feedbacks', ResponseType: 'error' };
    }
};


export const getRevisionsByFeedbackIdAsync = async (feedbackId : number): Promise<ServiceResponseType<FeedbackRevisionDto[]>> => {
    try {
        const response = await api.get(`/feedback/${feedbackId}/revisions`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackRevisionDto[]>(response) } as ServiceResponseType<FeedbackRevisionDto[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackRevisionDto[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get revisions', ResponseType: 'error' };
    }
};


/** Whom an admin can raise tickets for. */
export const getTicketRaisersAsync = async (): Promise<ServiceResponseType<TicketRaiserDto[]>> => {
    try {
        const response = await api.get('/admin/feedback/raisers');
        return isSuccess(response)
            ? { Success: true, Data: parseData<TicketRaiserDto[]>(response) } as ServiceResponseType<TicketRaiserDto[]>
            : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<TicketRaiserDto[]>;
    } catch {
        return { Success: false, Message: 'Failed to get clients', ResponseType: 'error' };
    }
};

/** Makes the same changes to several tickets. */
export const bulkUpdateAsync = async (dto: FeedbackBulkUpdateDto): Promise<ServiceResponseType<FeedbackBulkUpdateResultDto>> => {
    try {
        const response = await api.post('/feedbacks/bulk-update', dto);
        return isSuccess(response)
            ? { Success: true, Data: parseData<FeedbackBulkUpdateResultDto>(response) } as ServiceResponseType<FeedbackBulkUpdateResultDto>
            : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackBulkUpdateResultDto>;
    } catch {
        return { Success: false, Message: 'Failed to update the tickets', ResponseType: 'error' };
    }
};

export const updateStatusAsync = async (dto: FeedbackStatusUpdateDto): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.patch('/feedback/status', dto);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response), Data: parseData<any>(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to update status', ResponseType: 'error' };
    }
};

export const getLinkTypeOptions= async (): Promise<ServiceResponseType<GenericDropdownDto<number,string>[]>> => {
    try {
        const response = await api.get(`/feedback/link-type-options`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<GenericDropdownDto<number,string>[]>(response) } as ServiceResponseType<GenericDropdownDto<number,string>[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<GenericDropdownDto<number,string>[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get link types', ResponseType: 'error' };
    }
};

export const getLinkedFeedbacksAsync = async (feedbackId:number): Promise<ServiceResponseType<FeedbackLinkDto[]>> => {
    try {
        const response = await api.get(`/feedback/${feedbackId}/linked-feedbacks`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackLinkDto[]>(response) } as ServiceResponseType<FeedbackLinkDto[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackLinkDto[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get linked feedbacks', ResponseType: 'error' };
    }
};


export const linkFeedbackAsync = async (dto: LinkFeedbackDto): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.post('/feedback/link', dto);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to link feedback', ResponseType: 'error' };
    }
};

export const unlinkFeedbackAsync = async (linkId : number): Promise<ServiceResponseType<any>> => {
    try {
        const response = await api.delete(`/feedback/unlink?id=${linkId}`);

        if (isSuccess(response)) {
            return { Success: true } as ServiceResponseType<any>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<any>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to unlink feedback', ResponseType: 'error' };
    }
};


export const getFeedbackByTicketIdAsync = async (ticketId:number): Promise<ServiceResponseType<FeedbackBasicDetailDto>> => {
    try {
        const response = await api.get(`/feedback/ticket-detail/${ticketId}`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<FeedbackBasicDetailDto>(response) } as ServiceResponseType<FeedbackBasicDetailDto>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<FeedbackBasicDetailDto>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get ticket detail', ResponseType: 'error' };
    }
};

export const getTicketStatusOptionsAsync = async (): Promise<ServiceResponseType<GenericDropdownDto<number, string>[]>> => {
    try {
        const response = await api.get(`/ticket-status-options`);

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<GenericDropdownDto<number, string>[]>(response) } as ServiceResponseType<GenericDropdownDto<number, string>[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<GenericDropdownDto<number, string>[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get ticket status options', ResponseType: 'error' };
    }
};

/** Admins who can be assigned: to the given ticket, or to any ticket when none is given. */
export const getAssigneeOptionsAsync = async (feedbackId?: number): Promise<ServiceResponseType<GenericDropdownDto<number, string>[]>> => {
    try {
        const response = await api.get('/feedback/assignee-options', { params: { feedbackId } });

        if (isSuccess(response)) {
            return { Success: true, Data: parseData<GenericDropdownDto<number, string>[]>(response) } as ServiceResponseType<GenericDropdownDto<number, string>[]>;
        }
        else {
            return { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<GenericDropdownDto<number, string>[]>;
        }
    } catch (err) {
        return { Success: false, Message: 'Failed to get assignees', ResponseType: 'error' };
    }
};
