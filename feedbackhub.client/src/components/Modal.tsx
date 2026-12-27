import React from 'react';
import { Modal as BootstrapModal } from 'react-bootstrap';

interface ModalProps {
  show: boolean;
  onClose: () => void;
  title: string;
  children: React.ReactNode;
  footer?: React.ReactNode;
}

const Modal: React.FC<ModalProps> = ({ show, onClose, title, children, footer }) => (
  <BootstrapModal show={show} onHide={onClose} size="lg" enforceFocus={false} centered scrollable>
    <BootstrapModal.Header closeButton><BootstrapModal.Title>{title}</BootstrapModal.Title></BootstrapModal.Header>
    <BootstrapModal.Body>{children}</BootstrapModal.Body>
    {footer && <BootstrapModal.Footer>{footer}</BootstrapModal.Footer>}
  </BootstrapModal>
);

export default Modal;
