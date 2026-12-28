import React from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faChevronRight } from '@fortawesome/free-solid-svg-icons';
import { DragDropContext, Droppable, Draggable, DropResult } from '@hello-pangea/dnd';
import { BoardFeedbackDetailDto, BoardFeedbackDto } from '../types/feedback/BoardFeedbackDto';
import { adminNeedsReason, TicketStatus, TicketStatusLabels } from '../types/feedback/TicketStatus';
import FeedbackCard from './FeedbackCard';
import ReasonDialog from './ReasonDialog';
import { updateStatusAsync } from '../services/FeedbackService';
import { useToast } from '../contexts/ToastContext';

export type GroupingType = 'Client' | 'Application' | 'ClientAndApplication';

type GroupSectionProps = {
  columns: TicketStatus[];
  groupingType: GroupingType;
  feedbacks: BoardFeedbackDto[];
};

type Move = { feedbackId: number; oldStatus: TicketStatus; newStatus: TicketStatus };

const groupName: Record<GroupingType, (group: BoardFeedbackDto) => string> = {
  Client: group => group.Client,
  Application: group => group.Application,
  ClientAndApplication: group => `${group.Client} / ${group.Application}`,
};

const BoardGroupSection: React.FC<GroupSectionProps> = ({ columns, groupingType, feedbacks }) => {
  const [allFeedbacks, setAllFeedbacks] = React.useState(feedbacks);
  const [collapsed, setCollapsed] = React.useState<Set<string>>(new Set());
  /** A move that waits for its reason. */
  const [unexplained, setUnexplained] = React.useState<Move>();
  const { showToast } = useToast();

  const setStatus = (feedbackId: number, status: TicketStatus) => {
    setAllFeedbacks(groups => groups.map(group => ({
      ...group,
      Feedbacks: group.Feedbacks.map(fb => fb.Id === feedbackId ? { ...fb, Status: status } : fb),
    })));
  };

  const handleDragEnd = ({ draggableId, source, destination }: DropResult) => {
    if (!destination || source.droppableId === destination.droppableId) return;

    const move: Move = { feedbackId: +draggableId, oldStatus: +source.droppableId, newStatus: +destination.droppableId };

    // Move the card straight away, and put it back if no reason is given or the server refuses.
    setStatus(move.feedbackId, move.newStatus);
    if (adminNeedsReason(move.oldStatus, move.newStatus)) setUnexplained(move);
    else save(move);
  };

  const save = async ({ feedbackId, oldStatus, newStatus }: Move, reason?: string) => {
    setUnexplained(undefined);
    const response = await updateStatusAsync({ FeedbackId: feedbackId, NewStatus: newStatus, OldStatus: oldStatus, StatusReason: reason });
    if (response.Success) {
      showToast('Status updated successfully.', 'success', { autoClose: 3000, draggable: true });
    } else {
      setStatus(feedbackId, oldStatus);
      showToast(response.Message, response.ResponseType, { autoClose: 3000, draggable: true });
    }
  };

  const toggle = (name: string) => setCollapsed(current => {
    const next = new Set(current);
    if (!next.delete(name)) next.add(name);
    return next;
  });

  const groups = new Map<string, BoardFeedbackDetailDto[]>();
  allFeedbacks.forEach(group => {
    const name = groupName[groupingType](group);
    groups.set(name, [...(groups.get(name) ?? []), ...group.Feedbacks]);
  });

  if (![...groups.values()].some(tickets => tickets.length > 0)) return <div className="card fh-empty">There are no tickets here.</div>;

  return (
    <>
      {[...groups].map(([name, tickets]) => {
        const isOpen = !collapsed.has(name);
        return (
          <section className="card fh-group" key={name}>
            <button type="button" aria-expanded={isOpen} onClick={() => toggle(name)}>
              <FontAwesomeIcon icon={faChevronRight} />{name}<span className="fh-sub fw-normal">{tickets.length} {tickets.length === 1 ? 'ticket' : 'tickets'}</span>
            </button>
            {isOpen && (
              <DragDropContext onDragEnd={handleDragEnd}>
                <div className="fh-columns">
                  {columns.map(status => {
                    const inColumn = tickets.filter(ticket => ticket.Status === status);
                    return (
                      <Droppable droppableId={String(status)} key={status}>
                        {(provided, snapshot) => (
                          <div className={`fh-column ${snapshot.isDraggingOver ? 'over' : ''}`} ref={provided.innerRef} {...provided.droppableProps}>
                            <h3><span className={`fh-dot fh-dot-${status}`} />{TicketStatusLabels[status]}<small>{inColumn.length}</small></h3>
                            {inColumn.map((feedback, index) => (
                              <Draggable draggableId={String(feedback.Id)} index={index} key={feedback.Id}>
                                {provided => (
                                  <div ref={provided.innerRef} {...provided.draggableProps} {...provided.dragHandleProps}><FeedbackCard feedback={feedback} /></div>
                                )}
                              </Draggable>
                            ))}
                            {provided.placeholder}
                          </div>
                        )}
                      </Droppable>
                    );
                  })}
                </div>
              </DragDropContext>
            )}
          </section>
        );
      })}
      <ReasonDialog
        status={unexplained?.newStatus}
        onCancel={() => { setStatus(unexplained!.feedbackId, unexplained!.oldStatus); setUnexplained(undefined); }}
        onConfirm={reason => save(unexplained!, reason)}
      />
    </>
  );
};

export default BoardGroupSection;
