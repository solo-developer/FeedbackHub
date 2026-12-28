import { PerformanceReportDto } from '../types/report/Performance';
import { ServiceResponseType } from '../types/ServiceResponseType';
import api from '../utils/HttpMiddleware';
import { isSuccess, parseData, parseMessage, parseResponseType } from '../utils/HttpResponseParser';

/** Without dates, the server takes the last 90 days. */
export const getPerformanceAsync = async (filter: { FromDate?: string; ToDate?: string; ClientId?: number }): Promise<ServiceResponseType<PerformanceReportDto>> => {
  try {
    const response = await api.get('/reports/performance', { params: filter });
    return isSuccess(response)
      ? { Success: true, Data: parseData<PerformanceReportDto>(response) } as ServiceResponseType<PerformanceReportDto>
      : { Success: false, ResponseType: parseResponseType(response), Message: parseMessage(response) } as ServiceResponseType<PerformanceReportDto>;
  } catch {
    return { Success: false, Message: 'Failed to load the performance report', ResponseType: 'error' };
  }
};
