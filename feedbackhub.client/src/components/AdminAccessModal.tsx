import React, { useEffect, useState } from 'react';
import Modal from './Modal';
import AdminAccessPicker from './AdminAccessPicker';
import { ClientDto } from '../types/client/ClientDto';
import { ClientUserDetailDto } from '../types/account/UserDetailDto';
import { fetchClients } from '../services/ClientService';
import { updateAdminAccessAsync } from '../services/UserService';
import { useToast } from '../contexts/ToastContext';
import { handleApiResponse } from '../utils/ResponseHandler';

interface AdminAccessModalProps {
  user: ClientUserDetailDto;
  onClose: () => void;
  onSaved: () => void;
}

const AdminAccessModal: React.FC<AdminAccessModalProps> = ({ user, onClose, onSaved }) => {
  const { showToast } = useToast();
  const [clients, setClients] = useState<ClientDto[]>([]);
  const [canViewAllTickets, setCanViewAllTickets] = useState(user.CanViewAllTickets);
  const [accesses, setAccesses] = useState(user.Accesses);
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    fetchClients().then(response => handleApiResponse(response, showToast, undefined, () => setClients(response.Data)));
  }, []);

  const save = async () => {
    setIsSaving(true);
    const response = await updateAdminAccessAsync({
      UserId: user.Id,
      CanViewAllTickets: canViewAllTickets,
      Accesses: accesses.filter(a => a.ApplicationIds.length > 0),
    });
    setIsSaving(false);
    handleApiResponse(response, showToast, 'Access updated successfully', onSaved);
  };

  const footer = (
    <>
      <button type="button" className="btn btn-outline-secondary" onClick={onClose}>Cancel</button>
      <button type="button" className="btn btn-primary" onClick={save} disabled={isSaving}>Save</button>
    </>
  );

  return (
    <Modal show onClose={onClose} title={`Access for ${user.Fullname}`} footer={footer}>
      <AdminAccessPicker
        clients={clients}
        canViewAllTickets={canViewAllTickets}
        onCanViewAllTicketsChange={setCanViewAllTickets}
        accesses={accesses}
        onAccessesChange={setAccesses}
      />
    </Modal>
  );
};

export default AdminAccessModal;
