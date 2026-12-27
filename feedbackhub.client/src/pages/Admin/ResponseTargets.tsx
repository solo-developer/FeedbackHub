import React, { useEffect, useState } from 'react';
import InlineLoader from '../../components/InlineLoader';
import PagePanel from '../../components/PagePanel';
import { PriorityBadge } from '../../components/TicketBadges';
import { useToast } from '../../contexts/ToastContext';
import { getResponseTargetsAsync, ResponseTargets, saveResponseTargetsAsync } from '../../services/ResponseTargetService';
import { handleApiResponse } from '../../utils/ResponseHandler';
import { TicketPriority } from '../../types/feedback/TicketPriority';

const PRIORITIES = ['Critical', 'High', 'Medium', 'Low'] as const;

/** Sets within how many days tickets of each priority should be resolved. */
const ResponseTargetsPage: React.FC = () => {
  const { showToast } = useToast();
  const [targets, setTargets] = useState<ResponseTargets>();
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    getResponseTargetsAsync().then(response => {
      if (response.Success) setTargets(response.Data);
      else showToast(response.Message, response.ResponseType);
    });
  }, []);

  const save = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSaving(true);
    const response = await saveResponseTargetsAsync(targets!);
    setIsSaving(false);
    handleApiResponse(response, showToast, 'Response targets saved');
  };

  return (
    <PagePanel title="Response Targets">
      {!targets ? <InlineLoader /> : (
        <form onSubmit={save} className="fh-targets">
          <p>Within how many days should a ticket be resolved? New tickets get their due date from this. Leave a priority empty to give it no due date.</p>
          {PRIORITIES.map(priority => (
            <div key={priority} className="fh-target">
              <label htmlFor={`target-${priority}`}><PriorityBadge priority={TicketPriority[priority]} /></label>
              <input
                type="number"
                className="form-control"
                id={`target-${priority}`}
                min={0}
                max={365}
                step={1}
                placeholder="None"
                value={targets[priority] ?? ''}
                onChange={e => setTargets({ ...targets, [priority]: e.target.value === '' ? undefined : Number(e.target.value) })}
              />
              <span>days</span>
            </div>
          ))}
          <ul className="fh-sub">
            <li>Weekends count. 0 days means the same day.</li>
            <li>The due date follows the priority when that changes, and starts again when a finished ticket is reopened. A due date set by hand is left alone.</li>
            <li>The assignee, or the team if there is none, is reminded the day before.</li>
            <li>Existing tickets keep the due date they have.</li>
          </ul>
          <button type="submit" className="btn btn-primary" disabled={isSaving}>{isSaving ? 'Saving...' : 'Save'}</button>
        </form>
      )}
    </PagePanel>
  );
};

export default ResponseTargetsPage;
