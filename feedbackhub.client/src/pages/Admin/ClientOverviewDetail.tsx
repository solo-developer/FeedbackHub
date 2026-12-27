import React, { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import DashboardSummary from '../Shared/DashboardSummary';
import InlineLoader from '../../components/InlineLoader';
import TicketBreakdownTable from '../../components/TicketBreakdownTable';
import { getClientApplicationsOverviewAsync, getClientOverviewAsync } from '../../services/ClientService';
import { useToast } from '../../contexts/ToastContext';
import { TicketBreakdownDto } from '../../types/client/TicketBreakdown';

/** The dashboard for a single client, with their applications compared. */
const ClientOverviewDetail: React.FC<{ clientId: number }> = ({ clientId }) => {
  const { showToast } = useToast();
  const [client, setClient] = useState<TicketBreakdownDto | null>();
  const [applications, setApplications] = useState<TicketBreakdownDto[]>();

  useEffect(() => {
    getClientOverviewAsync().then(response => {
      if (!response.Success) showToast(response.Message, response.ResponseType);
      setClient((response.Success && response.Data.find(c => c.Id === clientId)) || null);
    });
    getClientApplicationsOverviewAsync(clientId).then(response => {
      if (response.Success) setApplications(response.Data);
      else showToast(response.Message, response.ResponseType);
    });
  }, []);

  if (client === undefined) return <InlineLoader />;
  if (client === null) return (
    <div className="fh-empty">
      <h1 className="h4 text-body">This client isn't available</h1>
      <p>It may have been disabled, or you may not have access to it.</p>
      <Link className="btn btn-primary" to="/admin/client-overview">Back to Client Overview</Link>
    </div>
  );

  const list = `/admin/feedbacks?client=${clientId}`;
  return (
    <>
      <Link className="fh-back" to="/admin/client-overview">&larr; Client Overview</Link>
      <DashboardSummary
        title={client.Name}
        clientId={clientId}
        action={<Link className="btn btn-outline-secondary" to={list}>View all tickets</Link>}
        statusLink={status => `${list}&status=${status}`}
        typeLink={type => `${list}&type=${type}`}
      >
        <section className="card">
          <div className="card-body">
            <TicketBreakdownTable
              title="By application"
              rows={applications ?? []}
              isLoading={!applications}
              nameHeader="Application"
              listLink={application => `${list}&application=${application.Id}`}
              exportName={`${client.Name} Applications.xlsx`}
            />
          </div>
        </section>
      </DashboardSummary>
    </>
  );
};

const ClientOverviewDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  return <ClientOverviewDetail key={id} clientId={Number(id)} />;
};

export default ClientOverviewDetailPage;
