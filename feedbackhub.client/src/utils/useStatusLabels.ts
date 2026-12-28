import { useAuth } from '../contexts/AuthContext';
import { ClientStatusLabels, TicketStatusLabels } from '../types/feedback/TicketStatus';
import { ADMIN_ROLE } from './Constants';

/** Status names in the words of whoever is signed in. */
export const useStatusLabels = () => (useAuth().role === ADMIN_ROLE ? TicketStatusLabels : ClientStatusLabels);
