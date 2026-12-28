import React, { useEffect, useState } from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faPen, faPlus, faTrash } from '@fortawesome/free-solid-svg-icons';
import RowAction from '../../components/RowAction';
import GenericTable, { TableColumn } from '../../components/GenericTable';
import PagePanel from '../../components/PagePanel';
import api from '../../utils/HttpMiddleware';
import { useToast } from '../../contexts/ToastContext';
import { isSuccess, parseMessage, parseResponseType } from '../../utils/HttpResponseParser';
import { FeedbackTypeDto } from '../../types/feedbacktype/FeedbackTypeDto';
import Modal from '../../components/Modal';
import ConfirmDialog from "../../components/ConfirmDialog";
import { getAllFeedbackTypesAsync } from '../../services/FeedbackTypeService';
import RichTextEditor from '../../components/RichTextEditor';

const DEFAULT_COLOR = '#2370cd';
const NEW_TYPE: FeedbackTypeDto = { Id: 0, Type: '', Color: DEFAULT_COLOR, DescriptionTemplate: '' };

const FeedbackTypeIndexPage: React.FC = () => {

    const [isLoading, setIsLoading] = useState(false);
    const [data, setData] = useState<FeedbackTypeDto[]>([]);
    const { showToast } = useToast();
    const [showModal, setShowModal] = useState(false);
    const [edited, setEdited] = useState<FeedbackTypeDto>(NEW_TYPE);
    const [isSaving, setIsSaving] = useState(false);

    const openModal = (type: FeedbackTypeDto) => {
        setEdited({ ...type, Color: type.Color || DEFAULT_COLOR });
        setShowModal(true);
    };
    const closeModal = () => setShowModal(false);
    const change = (values: Partial<FeedbackTypeDto>) => setEdited(current => ({ ...current, ...values }));

    const [showDialog, setShowDialog] = useState(false);
    const [selectedId, setSelectedId] = useState(0);
    const handleDeleteConfirm = async () => {
        setShowDialog(false);
        try {
            const response = await api.delete(`/feedback-type/${selectedId}`);

            showToast(parseMessage(response), parseResponseType(response), {
                autoClose: 3000,
                draggable: true
            });

            if (isSuccess(response)) {
                await fetchData();
            }

        } catch (err) {
            showToast('Failed to delete feedback type', 'error');
        }
    };

    useEffect(() => {
        fetchData();
    }, []);

    const fetchData = async () => {
        try {
            setIsLoading(true);
            const response = await getAllFeedbackTypesAsync();

            if (response.Success) {
                setData(response.Data);
            }
            else {
                showToast(response.Message, response.ResponseType, {
                    autoClose: 3000,
                    draggable: true
                });
            }

        } catch (err) {
            showToast('Failed to load feedback types', 'error');
        } finally {
            setIsLoading(false);
        }
    };

    const deleteFeedbackType = (id: number) => {
        setSelectedId(id);
        setShowDialog(true);
    };

    const saveFeedbackType = async (e: React.FormEvent) => {
        e.preventDefault();
        if (isSaving) return;
        try {
            setIsSaving(true);
            const response = await (edited.Id ? api.put('/feedback-type', edited) : api.post('/feedback-type', edited));

            showToast(parseMessage(response), parseResponseType(response), {
                autoClose: 3000,
                draggable: true
            });

            if (isSuccess(response)) {
                closeModal();
                await fetchData();
            }

        } catch (err) {
            showToast('Failed to save feedback types', 'error');
        } finally {
            setIsSaving(false);
        }
    };

    const columns = React.useMemo(
        (): TableColumn<FeedbackTypeDto>[] => [
            {
                id: 'Type',
                header: 'Type',
                accessorKey: 'Type',
                exportable:true,
            },
            {
                id: 'Color',
                header: 'Color',
                accessorKey: 'Color',
                cell: ({ row }: any) => (
                    <div
                        style={{
                            width: '50px',
                            height: '20px',
                            backgroundColor: row.original.Color,
                            border: '1px solid #ccc',
                            borderRadius: '4px'
                        }}
                        title={row.original.Color}
                    />
                ),
                exportable : true,
            },
            {
                id: 'Action',
                header: 'Action',
                cell: ({ row }) => (
                    <div>
                        <RowAction icon={faPen} label="Edit Feedback Type" onClick={() => openModal(row.original)} />
                        <RowAction icon={faTrash} label="Delete Feedback Type" onClick={() => deleteFeedbackType(row.original.Id)} danger />
                    </div>
                ),
                exportable :false
            }
        ],
        []
    );

    const headerContent = (
        <div>
            <button onClick={() => openModal(NEW_TYPE)} className="btn btn-primary btn-sm"><FontAwesomeIcon icon={faPlus} className="me-2" />Add</button>
        </div>
    );

    const modalFooter = (
        <div>
            <button type='button' onClick={closeModal} className='btn btn-outline-secondary'>
                Cancel
            </button>
            <button type='submit' form='feedback-type-form' disabled={isSaving} className='btn btn-primary'>{isSaving ? 'Saving...' : 'Save Changes'}</button>
        </div>
    );
    return (
        <>
            <PagePanel title='Feedback Types' headerContent={headerContent}>
                <GenericTable columns={columns} data={data} isLoading={isLoading} enablePagination={true} exportProps={
                    {
                        enableExporting :true,
                        fileName : 'Feedback Types.xlsx'
                    }
                }/>
            </PagePanel>
            <Modal show={showModal} onClose={closeModal} title={edited.Id ? 'Edit Feedback Type' : 'Add Feedback Type'} footer={modalFooter}>
                <form id="feedback-type-form" onSubmit={saveFeedbackType}>
                    <div className="form-group">
                        <label className="text-start w-100" htmlFor="feedback-type-name">Feedback Type</label>
                        <input
                            type="text"
                            id="feedback-type-name"
                            placeholder="Type"
                            required
                            maxLength={100}
                            value={edited.Type}
                            onChange={(e) => change({ Type: e.target.value })}
                            className="form-control"
                        />
                    </div>

                    <div className="form-group mb-2">
                        <label className="text-start w-100" htmlFor="feedback-type-color">Color</label>
                        <input
                            type="color"
                            id="feedback-type-color"
                            placeholder="Color"
                            value={edited.Color}
                            onChange={(e) => change({ Color: e.target.value })}
                            className="form-control"
                        />
                    </div>

                    <div>
                        <label className="text-start w-100">Description template (optional)</label>
                        <p className="fh-sub mb-2">New tickets of this type start with this text. Use it to ask for what the team needs, such as the steps to repeat a problem.</p>
                        <RichTextEditor value={edited.DescriptionTemplate ?? ''} onChange={DescriptionTemplate => change({ DescriptionTemplate })} height={240} />
                    </div>
                </form>
            </Modal>

            <ConfirmDialog
                show={showDialog}
                onHide={() => setShowDialog(false)}
                onConfirm={() => handleDeleteConfirm()}
                title="Confirm Delete"
                message="Are you sure you want to delete this item? This action cannot be undone."
                confirmText="Delete"
                cancelText="Cancel"
                variant="danger"
            />
        </>
    );
};

export default FeedbackTypeIndexPage;
