import React, { useEffect, useState } from 'react';
import PagePanel from '../../components/PagePanel';
import TicketForm from '../../components/TicketForm';
import { useToast } from '../../contexts/ToastContext';
import { getTicketRaisersAsync, saveNewFeedbackAsync } from '../../services/FeedbackService';
import { TicketRaiserDto } from '../../types/feedback/TicketRaiserDto';
import { buildFormData } from '../../utils/FormDataHelper';

type Option = { value: number; label: string };

const distinct = (options: Option[]) => [...new Map(options.map(option => [option.value, option])).values()];

const Choice: React.FC<{ id: string; label: string; options: Option[]; value: number; onChange: (value: number) => void; disabled?: boolean }> = ({ id, label, options, value, onChange, disabled }) => (
  <div>
    <label className="form-label" htmlFor={id}>{label}</label>
    <select className="form-select" id={id} required value={value || ''} disabled={disabled} onChange={e => onChange(Number(e.target.value))}>
      <option value="">Select...</option>
      {options.map(option => <option key={option.value} value={option.value}>{option.label}</option>)}
    </select>
  </div>
);

/** Lets an admin raise a ticket for a client user, for instance after a phone call. */
const NewTicketPage: React.FC = () => {
  const { showToast } = useToast();
  const [raisers, setRaisers] = useState<TicketRaiserDto[]>();
  const [clientId, setClientId] = useState(0);
  const [applicationId, setApplicationId] = useState(0);
  const [userId, setUserId] = useState(0);

  useEffect(() => {
    getTicketRaisersAsync().then(response => {
      if (response.Success) setRaisers(response.Data);
      else showToast(response.Message, response.ResponseType);
    });
  }, []);

  const ofClient = (raisers ?? []).filter(raiser => raiser.ClientId === clientId);
  const clients = distinct((raisers ?? []).map(raiser => ({ value: raiser.ClientId, label: raiser.Client })));
  const applicationsOf = (list: TicketRaiserDto[]) => distinct(list.map(raiser => ({ value: raiser.ApplicationId, label: raiser.Application })));
  const usersOf = (list: TicketRaiserDto[], application: number) => list.filter(raiser => raiser.ApplicationId === application).map(raiser => ({ value: raiser.UserId, label: raiser.User }));
  const users = usersOf(ofClient, applicationId);

  // Picks what is left to choose when there is only one.
  const chooseApplication = (list: TicketRaiserDto[], application: number) => {
    const people = usersOf(list, application);
    setApplicationId(application);
    setUserId(people.some(person => person.value === userId) ? userId : people.length === 1 ? people[0].value : 0);
  };
  const chooseClient = (client: number) => {
    const list = (raisers ?? []).filter(raiser => raiser.ClientId === client);
    const applications = applicationsOf(list);
    setClientId(client);
    chooseApplication(list, applications.length === 1 ? applications[0].value : 0);
  };

  return (
    <PagePanel title="New Ticket">
      {raisers?.length === 0
        ? <p className="fh-empty m-0">There are no client users you can raise a ticket for yet.</p>
        : (
          <TicketForm onSave={ticket => saveNewFeedbackAsync(buildFormData({ ...ticket, UserId: userId, ApplicationId: applicationId }), true)}>
            <div className="fh-form-row">
              <Choice id="ticket-client" label="Client" options={clients} value={clientId} onChange={chooseClient} />
              <Choice id="ticket-application" label="Application" options={applicationsOf(ofClient)} value={applicationId} onChange={value => chooseApplication(ofClient, value)} disabled={!clientId} />
              <Choice id="ticket-user" label="Raised by" options={users} value={userId} onChange={setUserId} disabled={!applicationId} />
            </div>
          </TicketForm>
        )}
    </PagePanel>
  );
};

export default NewTicketPage;
