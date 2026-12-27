import React, { useEffect, useState } from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faPlus } from '@fortawesome/free-solid-svg-icons';
import { useToast } from '../../contexts/ToastContext';
import PagePanel from '../../components/PagePanel';
import AdminAccessPicker from '../../components/AdminAccessPicker';
import { useNavigate } from 'react-router-dom';
import { CreateAdminUserDto } from '../../types/account/CreateAdminUserDto';
import { ClientDto } from '../../types/client/ClientDto';
import { fetchClients } from '../../services/ClientService';
import { createAdminUserAsync } from '../../services/UserService';

const NewAdminUserPage: React.FC = () => {
  const { showToast } = useToast();
  const navigate = useNavigate();

  useEffect(() => {
    getClients();
  }, []);

  const getClients = async () => {
    try {
      const response = await fetchClients();
      if (response.Success) {
        setClients(response.Data);
      } else {
        showToast(response.Message, response.ResponseType, {
          autoClose: 3000,
          draggable: true
        });
      }
    } catch {
      showToast('Failed to load client organizations', 'error');
    }
  };


  const [formData, setFormData] = useState<CreateAdminUserDto>({
    FullName: '',
    Email: '',
    Password: '',
    ConfirmPassword: '',
    CanViewAllTickets: true,
    Accesses: []
  });

  const [passwordMismatch, setPasswordMismatch] = useState(false);
  const [clients, setClients] = useState<ClientDto[]>([]);


  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => {
      const updated = { ...prev, [name]: value };
      if (name === 'Password' || name === 'ConfirmPassword') {
        setPasswordMismatch(updated.Password !== updated.ConfirmPassword);
      }
      return updated;
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.FullName || !formData.Email || !formData.Password || !formData.ConfirmPassword) {
      showToast('All fields are required', 'info');
      return;
    }

    if (formData.Password !== formData.ConfirmPassword) {
      setPasswordMismatch(true);
      showToast('Passwords do not match', 'warning');
      return;
    }

    const finalPayload: CreateAdminUserDto = {
      ...formData,
      Accesses: formData.Accesses.filter(a => a.ApplicationIds.length > 0)
    };

    try {
      const response = await createAdminUserAsync(finalPayload);

      if (response.Success) {
        showToast("User Created successfully. An email will be sent to registered email for login credentials", 'success');
        navigate("/admin/admin-users");
      } else {
        showToast(response.Message, response.ResponseType, {
          autoClose: 3000,
          draggable: true
        });
      }
    }
    catch {
      showToast("Failed to create user", 'error');
    }
  };

  return (
    <PagePanel title="New Admin User">
      <div className="container-fluid">
        <form onSubmit={handleSubmit}>
          <div className="mb-3">
            <label className="form-label">Full Name</label>
            <input type="text" name="FullName" className="form-control" value={formData.FullName} onChange={handleChange} />
          </div>
          <div className="mb-3">
            <label className="form-label">Email</label>
            <input type="email" name="Email" className="form-control" value={formData.Email} onChange={handleChange} />
          </div>
          <div className="mb-3">
            <label className="form-label">Password</label>
            <input type="password" name="Password" className="form-control" value={formData.Password} onChange={handleChange} />
          </div>
          <div className="mb-3">
            <label className="form-label">Confirm Password</label>
            <input
              type="password"
              name="ConfirmPassword"
              className={`form-control ${passwordMismatch ? 'is-invalid' : ''}`}
              value={formData.ConfirmPassword}
              onChange={handleChange}
            />
            {passwordMismatch && <div className="invalid-feedback">Passwords do not match</div>}
          </div>

          {/* Access Panel */}
          <div className="card border mb-4">
            <div className="card-header bg-light"><strong>Application Access</strong></div>
            <div className="card-body">
              <AdminAccessPicker
                clients={clients}
                canViewAllTickets={formData.CanViewAllTickets}
                onCanViewAllTicketsChange={value => setFormData(prev => ({ ...prev, CanViewAllTickets: value }))}
                accesses={formData.Accesses}
                onAccessesChange={accesses => setFormData(prev => ({ ...prev, Accesses: accesses }))}
              />
            </div>
          </div>

          <button type="submit" className="btn btn-primary"><FontAwesomeIcon icon={faPlus} className="me-2" />Submit</button>
        </form>
      </div>
    </PagePanel>
  );
};

export default NewAdminUserPage;
