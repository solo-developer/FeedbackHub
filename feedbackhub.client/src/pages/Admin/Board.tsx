import React, { useEffect, useState } from 'react';
import { getBoardBacklogsAsync, getBoardFeedbacksAsync } from '../../services/FeedbackService';
import { useToast } from '../../contexts/ToastContext';
import { BoardFeedbackDto } from '../../types/feedback/BoardFeedbackDto';
import BoardGroupSection, { GroupingType } from '../../components/BoardGroupSection';
import { TicketStatus } from '../../types/feedback/TicketStatus';
import FullScreenLoader from '../../components/FullScreenLoader';

const BOARD_COLUMNS = [TicketStatus.Open, TicketStatus.InProgress, TicketStatus.WaitingForClient, TicketStatus.Resolved, TicketStatus.Closed, TicketStatus.Declined];
// Open is included so a ticket can be dragged back into work.
const BACKLOG_COLUMNS = [TicketStatus.OnHold, TicketStatus.Open];

type FeedbackType = 'board' | 'backlog';

interface BoardProps {
  type: FeedbackType;
}

const Board: React.FC<BoardProps> = ({ type }) => {
  const [groupingType, setGroupingType] = useState<GroupingType>('Client');
  const [feedbacks, setFeedbacks] = useState<BoardFeedbackDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const { showToast } = useToast();

  useEffect(() => {
    if (type === 'board') fetchActiveFeedbacks();
    else fetchBacklogs();
  }, [type]);

  const fetchActiveFeedbacks = async () => {
    try {
      setIsLoading(true);
      const response = await getBoardFeedbacksAsync();
      if (response.Success) {
        setFeedbacks(response.Data);
      } else {
        showToast(response.Message, response.ResponseType, {
          autoClose: 3000,
          draggable: true,
        });
      }
    } catch {
      showToast('Failed to load feedbacks', 'error');
    } finally {
      setIsLoading(false);
    }
  };

  const fetchBacklogs = async () => {
    setIsLoading(true);
    try {
      const response = await getBoardBacklogsAsync();
      if (response.Success) {
        setFeedbacks(response.Data);
      } else {
        showToast(response.Message, response.ResponseType, {
          autoClose: 3000,
          draggable: true,
        });
      }
    } catch {
      showToast('Failed to load feedbacks', 'error');
    } finally {
      setIsLoading(false);
    }
  };

  if (isLoading) return <FullScreenLoader />;

  return (
    <>
      <div className="fh-page-head">
        <h1>{type === 'board' ? 'Board' : 'Backlog'}</h1>
        <select className="form-select w-auto" aria-label="Group by" value={groupingType} onChange={e => setGroupingType(e.target.value as GroupingType)}>
          <option value="Client">Group by Client</option>
          <option value="Application">Group by Application</option>
          <option value="ClientAndApplication">Group by Client & Application</option>
        </select>
      </div>
      <BoardGroupSection columns={type === 'board' ? BOARD_COLUMNS : BACKLOG_COLUMNS} groupingType={groupingType} feedbacks={feedbacks} />
    </>
  );
};

export default Board;
