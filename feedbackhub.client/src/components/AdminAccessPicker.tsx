import React from 'react';
import { ClientDto } from '../types/client/ClientDto';
import { AdminUserApplicationAccessDto } from '../types/account/CreateAdminUserDto';

interface AdminAccessPickerProps {
  clients: ClientDto[];
  canViewAllTickets: boolean;
  onCanViewAllTicketsChange: (value: boolean) => void;
  accesses: AdminUserApplicationAccessDto[];
  onAccessesChange: (accesses: AdminUserApplicationAccessDto[]) => void;
}

/** Which tickets an admin can see, and which clients and applications they look after. */
const AdminAccessPicker: React.FC<AdminAccessPickerProps> = ({ clients, canViewAllTickets, onCanViewAllTicketsChange, accesses, onAccessesChange }) => {
  const selectedFor = (clientId: number) => accesses.find(a => a.ClientId === clientId);

  const setApplications = (clientId: number, applicationIds: number[]) =>
    onAccessesChange(accesses.map(a => a.ClientId === clientId ? { ...a, ApplicationIds: applicationIds } : a));

  const toggleClient = (clientId: number) =>
    onAccessesChange(selectedFor(clientId)
      ? accesses.filter(a => a.ClientId !== clientId)
      : [...accesses, { ClientId: clientId, ApplicationIds: [] }]);

  const toggleApplication = (clientId: number, applicationId: number) => {
    const current = selectedFor(clientId)?.ApplicationIds ?? [];
    setApplications(clientId, current.includes(applicationId) ? current.filter(id => id !== applicationId) : [...current, applicationId]);
  };

  return (
    <>
      <div className="form-check form-switch mb-1">
        <input
          className="form-check-input"
          type="checkbox"
          id="can-view-all-tickets"
          checked={canViewAllTickets}
          onChange={e => onCanViewAllTicketsChange(e.target.checked)}
        />
        <label className="form-check-label" htmlFor="can-view-all-tickets">Can view all tickets</label>
      </div>
      <p className="text-muted small">
        {canViewAllTickets
          ? 'Sees every ticket, and gets new ticket alerts for the applications selected below.'
          : 'Sees only tickets for the applications selected below, and gets alerts for them.'}
      </p>

      {clients.map(client => {
        const selected = selectedFor(client.Id);
        return (
          <div key={client.Id} className="mb-3 border-bottom pb-2">
            <div className="form-check form-switch mb-2">
              <input
                className="form-check-input"
                type="checkbox"
                checked={!!selected}
                onChange={() => toggleClient(client.Id)}
                id={`client-${client.Id}`}
              />
              <label className="form-check-label" htmlFor={`client-${client.Id}`}>{client.Name}</label>
            </div>

            {selected && (
              <>
                <div className="d-flex mb-2">
                  <button type="button" className="btn btn-sm btn-outline-primary me-2" onClick={() => setApplications(client.Id, client.SubscribedApplications.map(app => app.Id))}>Select All</button>
                  <button type="button" className="btn btn-sm btn-outline-secondary" onClick={() => setApplications(client.Id, [])}>Deselect All</button>
                </div>
                <div className="row">
                  {client.SubscribedApplications.map(app => (
                    <div className="col-md-4" key={app.Id}>
                      <div className="form-check">
                        <input
                          className="form-check-input"
                          type="checkbox"
                          id={`app-${client.Id}-${app.Id}`}
                          checked={selected.ApplicationIds.includes(app.Id)}
                          onChange={() => toggleApplication(client.Id, app.Id)}
                        />
                        <label className="form-check-label" htmlFor={`app-${client.Id}-${app.Id}`}>{app.Name}</label>
                      </div>
                    </div>
                  ))}
                </div>
              </>
            )}
          </div>
        );
      })}
    </>
  );
};

export default AdminAccessPicker;
