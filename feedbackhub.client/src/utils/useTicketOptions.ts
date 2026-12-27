import { useEffect, useState } from 'react';
import { useToast } from '../contexts/ToastContext';
import { getAssigneeOptionsAsync } from '../services/FeedbackService';
import { fetchApplications } from '../services/ApplicationService';
import { getAllFeedbackTypesAsync } from '../services/FeedbackTypeService';
import { fetchClients } from '../services/ClientService';
import { getUserOptions } from '../services/UserService';
import { ServiceResponseType } from '../types/ServiceResponseType';

type Option = { value: number; label: string };
type OptionName = 'types' | 'clients' | 'applications' | 'users' | 'assignees';

/** Loads the choices offered when filtering tickets. Clients may only load the types. */
export const useTicketOptions = (names: OptionName[]) => {
  const { showToast } = useToast();
  const [options, setOptions] = useState<Record<OptionName, Option[]>>({ types: [], clients: [], applications: [], users: [], assignees: [] });

  useEffect(() => {
    const load = async <T,>(name: OptionName, request: () => Promise<ServiceResponseType<T[]>>, toOption: (item: T) => Option) => {
      if (!names.includes(name)) return;
      const response = await request();
      if (response.Success) setOptions(current => ({ ...current, [name]: response.Data.map(toOption) }));
      else showToast(response.Message, response.ResponseType);
    };

    load('types', getAllFeedbackTypesAsync, t => ({ value: t.Id, label: t.Type }));
    load('clients', fetchClients, c => ({ value: c.Id, label: c.Name }));
    load('applications', fetchApplications, a => ({ value: a.Id, label: a.Name }));
    load('users', () => getUserOptions(true), u => ({ value: u.Value, label: u.Label }));
    load('assignees', () => getAssigneeOptionsAsync(), u => ({ value: u.Value, label: u.Label }));
  }, []);

  return options;
};
