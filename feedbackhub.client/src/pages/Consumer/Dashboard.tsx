import React, { useState } from 'react';
import { Navigate, Route, Routes, useParams } from 'react-router-dom';
import LandingPage from './LandingPage';
import AddFeedbackPage from './Feedback/AddFeedback';
import FeedbacksPage from '../Shared/Feedback/Feedbacks';
import ClientTicketSearchPage from './Feedback/ClientTicketSearch';
import ConsumerLayout from './ConsumerLayout';
import NotificationSetting from './NotificationSetting';
import ConsumerProfilePage from './ConsumerProfile';
import { TicketStatus } from '../../types/feedback/TicketStatus';

/** There used to be a page for each status, which people may have bookmarked. */
const StatusPageRedirect: React.FC = () => {
    const status = TicketStatus[useParams().ticketstatus as keyof typeof TicketStatus];
    return <Navigate to={`/consumer/feedbacks${typeof status === 'number' ? `?status=${status}` : ''}`} replace />;
};


const ConsumerDashboardPage: React.FC = () => {
    return (
        <>
            <ConsumerLayout>
                <Routes>
                    <Route path="/feedback/new" element={<AddFeedbackPage />} />
                    <Route path="/feedbacks" element={<FeedbacksPage />} />
                    <Route path="/feedbacks/:ticketstatus" element={<StatusPageRedirect />} />
                    <Route path="/search" element={<ClientTicketSearchPage />} />
                    <Route path="/notification-settings" element={<NotificationSetting />} />
                    <Route path="/profile" element={<ConsumerProfilePage />} />
                    <Route path="*" element={<LandingPage />} />
                </Routes>
            </ConsumerLayout>

        </>
    );
};

export default ConsumerDashboardPage;
