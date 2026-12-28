import { ClientDto } from '../types/client/ClientDto';

/** The client with this code or name. None when several clients share the name, so that nobody is put with the wrong one. */
export const findClient = (clients: ClientDto[], nameOrCode?: string): ClientDto | undefined => {
  const wanted = nameOrCode?.trim().toLowerCase();
  if (!wanted) return undefined;
  const byCode = clients.find(client => client.Code?.trim().toLowerCase() === wanted);
  const byName = clients.filter(client => client.Name.trim().toLowerCase() === wanted);
  return byCode ?? (byName.length === 1 ? byName[0] : undefined);
};
