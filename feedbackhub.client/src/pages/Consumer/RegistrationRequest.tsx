import React, { useState } from 'react';
import { AuthLayout } from '../../components/Brand';
import { RegistrationSaveRequestDto } from '../../types/account/RegistrationSaveRequestDto';
import { useToast } from '../../contexts/ToastContext';
import { requestRegistration } from '../../services/RegistrationService';
import { Link, useNavigate } from 'react-router-dom';

const RegistrationPage: React.FC = () => {
    const { showToast } = useToast();
    const navigate = useNavigate();
    const [formData, setFormData] = useState<RegistrationSaveRequestDto>({
        CompanyName: '',
        FullName: '',
        Email: '',
    });

    const [errors, setErrors] = useState<{ [key: string]: string }>({});

    const handleChange = (
        e: React.ChangeEvent<HTMLInputElement>
    ) => {
        const { name, value } = e.target;
        setFormData((prev) => ({
            ...prev,
            [name]: value,
        }));
    };

    const validate = () => {
        const newErrors: { [key: string]: string } = {};

        if (!formData.CompanyName.trim()) newErrors.companyName = 'Company name or code is required';
        if (!formData.FullName.trim()) newErrors.fullName = 'Full Name is required';
        if (!formData.Email.trim()) {
            newErrors.email = 'Email is required';
        } else if (!/\S+@\S+\.\S+/.test(formData.Email)) {
            newErrors.email = 'Email is invalid';
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleSubmit =async (e: React.FormEvent) => {
        e.preventDefault();
        if (!validate()) return;

        var response= await requestRegistration(formData);
        if(response.Success){
            showToast('Registration request submitted successfully. You will be notified via email for login credentials.','success', {
                autoClose: 5000,
                draggable: true                
            });
            navigate('/login');
        }
        else{
             showToast(response.Message, response.ResponseType, {
                            autoClose: 3000,
                            draggable: true
                        });
        }
    };

    return (
        <AuthLayout>
            <h2>Request registration</h2>
            <form onSubmit={handleSubmit}>
                {/* Company */}
                <div className="mb-3">
                    <label htmlFor="companyName" className="form-label">Company Name or Code</label>
                    <input
                        type="text"
                        id="companyName"
                        name="CompanyName"
                        className="form-control"
                        placeholder="Enter your company name or code"
                        value={formData.CompanyName}
                        onChange={handleChange}
                        maxLength={255}
                        required
                    />
                    {errors.companyName && (
                        <div className="text-danger small">{errors.companyName}</div>
                    )}
                </div>

                {/* Full Name */}
                <div className="mb-3">
                    <label htmlFor="fullName" className="form-label">Full Name</label>
                    <input
                        type="text"
                        id="fullName"
                        name="FullName"
                        className="form-control"
                        placeholder="Enter your full name"
                        value={formData.FullName}
                        onChange={handleChange}
                        required
                    />
                    {errors.fullName && (
                        <div className="text-danger small">{errors.fullName}</div>
                    )}
                </div>

                {/* Email */}
                <div className="mb-3">
                    <label htmlFor="email" className="form-label">Email</label>
                    <input
                        type="email"
                        id="email"
                        name="Email"
                        className="form-control"
                        placeholder="Enter your email"
                        value={formData.Email}
                        onChange={handleChange}
                        required
                    />
                    {errors.email && (
                        <div className="text-danger small">{errors.email}</div>
                    )}
                </div>

                {/* Submit */}
                <div className="d-grid">
                    <button type="submit" className="btn btn-primary">
                        Register
                    </button>
                </div>
            </form>
            <p className="mt-4 mb-0 text-secondary">Already registered? <Link to="/login">Log in</Link></p>
        </AuthLayout>
    );
};

export default RegistrationPage;
