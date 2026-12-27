import React from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faChevronRight } from '@fortawesome/free-solid-svg-icons';
import { DragDropContext, Droppable, Draggable, DropResult } from '@hello-pangea/dnd';
import { BoardFeedbackDetailDto, BoardFeedbackDto } from '../types/feedback/BoardFeedbackDto';
import { TicketStatus, TicketStatusLabels } from '../types/feedback/TicketStatus';
import FeedbackCard from './FeedbackCard';
import { updateStatusAsync } from '../services/FeedbackService';
import { useToast } from '../contexts/ToastContext';

export type GroupingType = 'Client' | 'Application' | 'ClientAndApplication';

type GroupSectionProps = {
  columns: TicketStatus[];
  groupingType: GroupingType;
  feedbacks: BoardFeedbackDto[];
};

const groupName: Record<GroupingType, (group: BoardFeedbackDto) => string> = {
  Client: group => group.Client,
  Application: group => group.Application,
  ClientAndApplication: group => `${group.Client} / ${group.Application}`,
};

const BoardGroupSection: React.FC<GroupSectionProps> = ({ columns, groupingType, feedbacks }) => {
  const [allFeedbacks, setAllFeedbacks] = React.useState(feedbacks);
  const [collapsed, setCollapsed] = React.useState<Set<string>>(new Set());
  const { showToast } = useToast();

  const setStatus = (feedbackId: number, status: TicketStatus) => {
    setAllFeedbacks(groups => groups.map(group => ({
      ...group,
      Feedbacks: group.Feedbacks.map(fb => fb.Id === feedbackId ? { ...fb, Status: status } : fb),
    })));
  };

  const handleDragEnd = async ({ draggableId, source, destination }: DropResult) => {
    if (!destination || source.droppableId === destination.droppableId) return;

    const feedbackId = +draggableId;
    const oldStatus: TicketStatus = +source.droppableId;
    const newStatus: TicketStatus = +destination.droppableId;

    // Move the card straight away, and put it back if the server refuses.
    setStatus(feedbackId, newStatus);
    const response = await updateStatusAsync({ FeedbackId: feedbackId, NewStatus: newStatus, OldStatus: oldStatus });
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
    </>
  );
};

export default BoardGroupSection;
