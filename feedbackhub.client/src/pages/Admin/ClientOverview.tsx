import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import PagePanel from '../../components/PagePanel';
import TicketBreakdownTable, { countOf } from '../../components/TicketBreakdownTable';
import { getClientOverviewAsync } from '../../services/ClientService';
import { useToast } from '../../contexts/ToastContext';
import { TicketBreakdownDto } from '../../types/client/TicketBreakdown';
import { TicketStatus } from '../../types/feedback/TicketStatus';

const activeCount = (client: TicketBreakdownDto) => countOf(client, TicketStatus.Open, TicketStatus.InProgress);

/** Clients that need attention come first. */
const byAttention = (a: TicketBreakdownDto, b: TicketBreakdownDto) =>
  b.OverdueCount - a.OverdueCount || activeCount(b) - activeCount(a) || a.Name.localeCompare(b.Name);

/** Every client the admin may see, with the state of their tickets side by side. */
const ClientOverviewPage: React.FC = () => {
  const { showToast } = useToast();
  const [clients, setClients] = useState<TicketBreakdownDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    getClientOverviewAsync().then(response => {
      setIsLoading(false);
      if (response.Success) setClients([...response.Data].sort(byAttention));
      else showToast(response.Message, response.ResponseType);
    });
  }, []);

  const total = (value: (client: TicketBreakdownDto) => number) => isLoading ? '–' : clients.reduce((sum, client) => sum + value(client), 0);

  return (
    <PagePanel
      title="Client Overview"
      intro={(
        <div className="fh-tiles mb-3">
          <div className="fh-tile"><span>Clients with active tickets</span><strong>{total(client => activeCount(client) ? 1 : 0)}</strong></div>
          <div className="fh-tile"><span>Active tickets</span><strong>{total(activeCount)}</strong></div>
          <Link className="fh-tile" to="/admin/feedbacks?overdue=1"><span>Overdue</span><strong>{total(client => client.OverdueCount)}</strong></Link>
          <Link className="fh-tile" to="/admin/feedbacks?status=1&assignee=none"><span>Open, no assignee</span><strong>{total(client => client.UnassignedCount)}</strong></Link>
          <Link className="fh-tile" to={`/admin/feedbacks?status=${TicketStatus.Resolved}`}><span>Awaiting confirmation</span><strong>{total(client => countOf(client, TicketStatus.Resolved))}</strong></Link>
        </div>
      )}
    >
      <TicketBreakdownTable
        rows={clients}
        isLoading={isLoading}
        nameHeader="Client"
        rowLink={client => `/admin/client-overview/${client.Id}`}
        listLink={client => `/admin/feedbacks?client=${client.Id}`}
        exportName="Client Overview.xlsx"
        paginated
      />
    </PagePanel>
  );
};

export default ClientOverviewPage;
