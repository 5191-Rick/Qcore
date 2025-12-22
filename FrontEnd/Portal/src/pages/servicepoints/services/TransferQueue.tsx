// src/components/services/TransferQueue.tsx
import React, { useEffect, useState } from 'react';
import { fetchServicesTypeApi } from '../../../api/queueApi';
import { TypeofServices } from '../../../types/Queue';
import { transferQueueApi } from '../../../api/queueApi';
import { toast } from 'react-toastify';

interface TransferQueueProps {
  onClose: () => void;
}

const TransferQueue: React.FC<TransferQueueProps> = ({onClose }) => {
  const [services, setServices] = useState<TypeofServices[]>([]);
  const [selectedServiceGuid, setSelectedServiceGuid] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const servicePointGuid = localStorage.getItem('selectedModuleGuid');

  useEffect(() => {
    fetchServicesTypeApi()
      .then(setServices)
      .catch(() => setError('Failed to fetch services'));
  }, []);

  const handleTransfer = async () => {
    if (!selectedServiceGuid || !servicePointGuid) {
      setError('Please select a service');
      return;
    }

    setLoading(true);
    setError(null);
try {
  const result = await transferQueueApi(servicePointGuid, selectedServiceGuid);
 

  const transferredService = services.find(s => s.guid === selectedServiceGuid);
  const serviceName = transferredService ? transferredService.name : 'Unknown Service';

  toast.success(`Queue number: ${result.queueNumber} transferred to ${serviceName}`);

  onClose();
} catch (error) {
  setError('Transfer failed');
  }
};

  return (
    <div className="p-4 bg-white rounded shadow w-80">
      <h2 className="text-lg font-semibold mb-4">Transfer Queue</h2>

      {error && <div className="text-red-500 mb-2 text-sm">{error}</div>}

      <select
        value={selectedServiceGuid}
        onChange={(e) => setSelectedServiceGuid(e.target.value)}
        className="w-full border rounded px-2 py-1 mb-4"
      >
        <option value="">--Select Service to Transfer--</option>
        {services.map((service) => (
          <option key={service.guid} value={service.guid}>
            {service.name}
          </option>
        ))}
      </select>

      <div className="flex justify-end space-x-2">
        <button
          onClick={onClose}
          className="bg-gray-300 hover:bg-gray-400 text-black px-4 py-2 rounded"
        >
          Cancel
        </button>
        <button
          onClick={handleTransfer}
          disabled={loading || !selectedServiceGuid}
          className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded disabled:opacity-50"
        >
          {loading ? 'Transferring...' : 'Transfer'}
        </button>
      </div>
    </div>
  );
};

export default TransferQueue;