import { Route, Routes } from 'react-router-dom';
import FeedbackTypeIndexPage from './FeedbackTypeIndex';
import ClientOrganizationIndexPage from './ClientOrganization';
import EmailConfiguration from './EmailConfiguration';
import RegistrationRequestPage from './RegistrationRequest';
import ApplicationIndexPage from './ApplicationIndex';
import UsersPage from '../Users';
import Board from './Board';
import NewAdminUserPage from './NewAdminUser';
import AdminFeedbackListPage from './AdminFeedbackList';
import TicketSearchPage from '../Shared/Feedback/TicketSearch';
import AdminLayout from './AdminLayout';
import NewTicketPage from './NewTicket';
import ResponseTargetsPage from './ResponseTargets';
import LandingPage from './LandingPage';
import PerformancePage from './Performance';
import ClientOverviewPage from './ClientOverview';
import ClientOverviewDetailPage from './ClientOverviewDetail';

const AdminDashboard = () => {

  return (
    <AdminLayout>
      <Routes>
        <Route path="board" element={<Board type='board'  key="board"/>} />
        <Route path="backlog" element={<Board type='backlog'  key="backlog" />} />
        <Route path="dashboard" element={<LandingPage />} />
        <Route path="client-overview" element={<ClientOverviewPage />} />
        <Route path="client-overview/:id" element={<ClientOverviewDetailPage />} />
        <Route path="performance" element={<PerformancePage />} />
        <Route path="new-ticket" element={<NewTicketPage />} />
        <Route path="feedbacks" element={<AdminFeedbackListPage key="all" />} />
        <Route path="my-tickets" element={<AdminFeedbackListPage key="mine" assignedToMe />} />
        <Route path="search" element={<TicketSearchPage isAdmin />} />
        <Route path="feedback-type" element={<FeedbackTypeIndexPage />} />
        <Route path="registration-requests" element={<RegistrationRequestPage />} />
        <Route path="clients" element={<ClientOrganizationIndexPage />} />
        <Route path="response-targets" element={<ResponseTargetsPage />} />
        <Route path="email-configuration" element={<EmailConfiguration />} />
        <Route path="applications" element={<ApplicationIndexPage />} />
        <Route path="/admin-users" element={<UsersPage userType="Admin" />} />
        <Route path="/client-users" element={<UsersPage userType="Client" />} />
        <Route path="/users/new" element={<NewAdminUserPage />} />
        <Route path="*" element={<LandingPage />} />
      </Routes>
    </AdminLayout>

  );
};

export default AdminDashboard;
